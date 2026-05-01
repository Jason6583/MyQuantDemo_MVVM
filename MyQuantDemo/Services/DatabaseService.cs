using DuckDB.NET.Data;
using MyQuantDemo.Interfaces;
using MyQuantDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyQuantDemo.Services
{
    public class DatabaseService : IDatabaseService
    {
        private DuckDBConnection _connection;
        private bool _isInitialized;
        private string _databasePath;

        public bool IsInitialized => _isInitialized;

        public async Task<bool> InitializeAsync(string databasePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _databasePath = databasePath;
                    string connectionString = $"Data Source={databasePath}";
                    _connection = new DuckDBConnection(connectionString);
                    _connection.Open();

                    CreateTables();
                    _isInitialized = true;
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"数据库初始化失败: {ex.Message}");
                    _isInitialized = false;
                    return false;
                }
            });
        }

        private void CreateTables()
        {
            // DuckDB 使用不同的语法：不需要显式创建序列，使用 AUTO_INCREMENT 或默认值
            string createHistoryTable = @"
                CREATE TABLE IF NOT EXISTS history_data (
                    id BIGINT PRIMARY KEY,
                    trade_date DATE NOT NULL,
                    symbol VARCHAR(50) NOT NULL,
                    open DOUBLE,
                    high DOUBLE,
                    low DOUBLE,
                    close DOUBLE,
                    volume DOUBLE,
                    position DOUBLE,
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )";

            // 创建序列用于自增ID（DuckDB语法）
            string createSequence = "CREATE SEQUENCE IF NOT EXISTS seq_history_id START 1 INCREMENT 1";

            // 创建触发器自动设置ID
            string createTrigger = @"
                CREATE OR REPLACE TRIGGER insert_history_data_trigger
                BEFORE INSERT ON history_data
                FOR EACH ROW
                BEGIN
                    IF NEW.id IS NULL THEN
                        SET NEW.id = NEXTVAL('seq_history_id');
                    END IF;
                END";

            string createIndexes = @"
                CREATE INDEX IF NOT EXISTS idx_history_symbol ON history_data(symbol);
                CREATE INDEX IF NOT EXISTS idx_history_trade_date ON history_data(trade_date)";

            // 创建主力合约信息表（使用相同的模式）
            string createMainContractTable = @"
                CREATE TABLE IF NOT EXISTS main_contracts (
                    id BIGINT PRIMARY KEY,
                    product_id VARCHAR(50) NOT NULL,
                    product_name VARCHAR(100),
                    main_symbol VARCHAR(50),
                    exchange VARCHAR(20),
                    contract_month VARCHAR(20),
                    last_trade_date DATE,
                    delivery_month VARCHAR(20),
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE(product_id)
                )";

            string createContractSequence = "CREATE SEQUENCE IF NOT EXISTS seq_contract_id START 1 INCREMENT 1";

            string createContractTrigger = @"
                CREATE OR REPLACE TRIGGER insert_contract_trigger
                BEFORE INSERT ON main_contracts
                FOR EACH ROW
                BEGIN
                    IF NEW.id IS NULL THEN
                        SET NEW.id = NEXTVAL('seq_contract_id');
                    END IF;
                END";

            string createContractIndexes = @"
                CREATE INDEX IF NOT EXISTS idx_contract_product ON main_contracts(product_id);
                CREATE INDEX IF NOT EXISTS idx_contract_main_symbol ON main_contracts(main_symbol)";

            using (var cmd = _connection.CreateCommand())
            {
                // 创建历史数据表
                cmd.CommandText = createSequence;
                try { cmd.ExecuteNonQuery(); } catch { }

                cmd.CommandText = createHistoryTable;
                cmd.ExecuteNonQuery();

                cmd.CommandText = createTrigger;
                try { cmd.ExecuteNonQuery(); } catch { }

                cmd.CommandText = createIndexes;
                try { cmd.ExecuteNonQuery(); } catch { }

                // 创建主力合约表
                cmd.CommandText = createContractSequence;
                try { cmd.ExecuteNonQuery(); } catch { }

                cmd.CommandText = createMainContractTable;
                cmd.ExecuteNonQuery();

                cmd.CommandText = createContractTrigger;
                try { cmd.ExecuteNonQuery(); } catch { }

                cmd.CommandText = createContractIndexes;
                try { cmd.ExecuteNonQuery(); } catch { }
            }
        }

        public async Task<int> SaveHistoryDataAsync(List<BarDisplayModel> data)
        {
            return await Task.Run(() =>
            {
                int savedCount = 0;
                int updatedCount = 0;

                using (var cmd = _connection.CreateCommand())
                {
                    foreach (var bar in data)
                    {
                        // 检查数据是否已存在
                        cmd.CommandText = "SELECT COUNT(*) FROM history_data WHERE symbol = @symbol AND trade_date = @trade_date";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(new DuckDBParameter("@symbol", bar.Symbol));
                        cmd.Parameters.Add(new DuckDBParameter("@trade_date", bar.TradeDate));

                        long exists = Convert.ToInt64(cmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            // 更新已存在的数据
                            cmd.CommandText = @"
                                UPDATE history_data 
                                SET open = @open, high = @high, low = @low, close = @close, 
                                    volume = @volume, position = @position, updated_at = CURRENT_TIMESTAMP
                                WHERE symbol = @symbol AND trade_date = @trade_date";
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(new DuckDBParameter("@symbol", bar.Symbol));
                            cmd.Parameters.Add(new DuckDBParameter("@trade_date", bar.TradeDate));
                            cmd.Parameters.Add(new DuckDBParameter("@open", bar.Open));
                            cmd.Parameters.Add(new DuckDBParameter("@high", bar.High));
                            cmd.Parameters.Add(new DuckDBParameter("@low", bar.Low));
                            cmd.Parameters.Add(new DuckDBParameter("@close", bar.Close));
                            cmd.Parameters.Add(new DuckDBParameter("@volume", bar.Volume));
                            cmd.Parameters.Add(new DuckDBParameter("@position", bar.Position));
                            cmd.ExecuteNonQuery();
                            updatedCount++;
                        }
                        else
                        {
                            // 插入新数据（id 为 NULL，触发器会自动设置）
                            cmd.CommandText = @"
                                INSERT INTO history_data 
                                (id, symbol, trade_date, open, high, low, close, volume, position)
                                VALUES (NULL, @symbol, @trade_date, @open, @high, @low, @close, @volume, @position)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(new DuckDBParameter("@symbol", bar.Symbol));
                            cmd.Parameters.Add(new DuckDBParameter("@trade_date", bar.TradeDate));
                            cmd.Parameters.Add(new DuckDBParameter("@open", bar.Open));
                            cmd.Parameters.Add(new DuckDBParameter("@high", bar.High));
                            cmd.Parameters.Add(new DuckDBParameter("@low", bar.Low));
                            cmd.Parameters.Add(new DuckDBParameter("@close", bar.Close));
                            cmd.Parameters.Add(new DuckDBParameter("@volume", bar.Volume));
                            cmd.Parameters.Add(new DuckDBParameter("@position", bar.Position));
                            cmd.ExecuteNonQuery();
                            savedCount++;
                        }
                    }
                }

                return savedCount + updatedCount;
            });
        }

        public async Task<List<BarDisplayModel>> LoadHistoryDataAsync(string symbol)
        {
            return await Task.Run(() =>
            {
                var loadedData = new List<BarDisplayModel>();

                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT trade_date, symbol, open, high, low, close, volume, position
                        FROM history_data WHERE symbol = @symbol ORDER BY trade_date";
                    cmd.Parameters.Add(new DuckDBParameter("@symbol", symbol));

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loadedData.Add(new BarDisplayModel
                            {
                                TradeDate = reader.GetDateTime(0),
                                Symbol = reader.GetString(1),
                                Open = reader.GetDouble(2),
                                High = reader.GetDouble(3),
                                Low = reader.GetDouble(4),
                                Close = reader.GetDouble(5),
                                Volume = reader.GetDouble(6),
                                Position = reader.GetDouble(7)
                            });
                        }
                    }
                }

                return loadedData;
            });
        }

        public async Task<int> DeleteHistoryDataAsync(string symbol)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM history_data WHERE symbol = @symbol";
                    cmd.Parameters.Add(new DuckDBParameter("@symbol", symbol));
                    return cmd.ExecuteNonQuery();
                }
            });
        }

        public async Task<int> SaveMainContractsAsync(List<MainContractInfo> contracts)
        {
            return await Task.Run(() =>
            {
                int savedCount = 0;

                using (var cmd = _connection.CreateCommand())
                {
                    foreach (var contract in contracts)
                    {
                        // 使用 INSERT OR REPLACE 语法（DuckDB支持）
                        cmd.CommandText = @"
                            INSERT OR REPLACE INTO main_contracts 
                            (id, product_id, product_name, main_symbol, exchange, contract_month, last_trade_date, delivery_month)
                            VALUES (NULL, @product_id, @product_name, @main_symbol, @exchange, @contract_month, @last_trade_date, @delivery_month)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(new DuckDBParameter("@product_id", contract.ProductId));
                        cmd.Parameters.Add(new DuckDBParameter("@product_name", contract.ProductName ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("@main_symbol", contract.MainSymbol ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("@exchange", contract.Exchange ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("@contract_month", contract.ContractMonth ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("@last_trade_date", contract.LastTradeDate == DateTime.MinValue ? (object)DBNull.Value : contract.LastTradeDate));
                        cmd.Parameters.Add(new DuckDBParameter("@delivery_month", contract.DeliveryMonth ?? ""));
                        cmd.ExecuteNonQuery();
                        savedCount++;
                    }
                }

                return savedCount;
            });
        }

        public async Task<List<MainContractInfo>> LoadMainContractsAsync()
        {
            return await Task.Run(() =>
            {
                var loadedContracts = new List<MainContractInfo>();

                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT product_id, product_name, main_symbol, exchange, contract_month, last_trade_date, delivery_month
                        FROM main_contracts ORDER BY product_id";

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loadedContracts.Add(new MainContractInfo
                            {
                                ProductId = reader.GetString(0),
                                ProductName = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                MainSymbol = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Exchange = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                ContractMonth = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                LastTradeDate = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5),
                                DeliveryMonth = reader.IsDBNull(6) ? "" : reader.GetString(6)
                            });
                        }
                    }
                }

                return loadedContracts;
            });
        }

        public async Task<dynamic> ExecuteQueryAsync(string sql)
        {
            return await Task.Run(() =>
            {
                var results = new List<dynamic>();

                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = cmd.ExecuteReader())
                    {
                        var columnCount = reader.FieldCount;

                        while (reader.Read())
                        {
                            var expando = new System.Dynamic.ExpandoObject();
                            var dict = expando as IDictionary<string, object>;

                            for (int i = 0; i < columnCount; i++)
                            {
                                var columnName = reader.GetName(i);
                                var value = reader.GetValue(i);
                                dict[columnName] = value == DBNull.Value ? null : value;
                            }
                            results.Add(expando);
                        }
                    }
                }

                return results;
            });
        }

        public async Task<DatabaseStats> GetStatisticsAsync()
        {
            return await Task.Run(() =>
            {
                var stats = new DatabaseStats();

                using (var cmd = _connection.CreateCommand())
                {
                    try
                    {
                        cmd.CommandText = "SELECT COUNT(*) as total_records, COUNT(DISTINCT symbol) as total_symbols FROM history_data";
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                stats.TotalRecords = reader.GetInt64(0);
                                stats.TotalSymbols = reader.GetInt64(1);
                            }
                        }
                    }
                    catch { }

                    try
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM main_contracts";
                        stats.TotalContracts = Convert.ToInt64(cmd.ExecuteScalar());
                    }
                    catch { }
                }

                return stats;
            });
        }
    }
}