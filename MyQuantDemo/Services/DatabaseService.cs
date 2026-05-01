// Services/DatabaseService.cs (重构)
using DuckDB.NET.Data;
using MyQuantDemo.Models;
using MyQuantDemo.Interfaces;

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
            // 修改历史数据表：添加 frequency 字段
            string createHistoryTable = @"
                CREATE TABLE IF NOT EXISTS history_data (
                    trade_date DATE NOT NULL,
                    symbol VARCHAR(50) NOT NULL,
                    frequency VARCHAR(20) NOT NULL DEFAULT '900s',
                    open DOUBLE,
                    high DOUBLE,
                    low DOUBLE,
                    close DOUBLE,
                    volume DOUBLE,
                    position DOUBLE,
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    PRIMARY KEY (symbol, trade_date, frequency)
                )";

            string createMainContractTable = @"
                CREATE TABLE IF NOT EXISTS main_contracts (
                    product_id VARCHAR(50) PRIMARY KEY,
                    product_name VARCHAR(100),
                    main_symbol VARCHAR(50),
                    exchange VARCHAR(20),
                    contract_month VARCHAR(20),
                    last_trade_date DATE,
                    delivery_month VARCHAR(20),
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )";

            string createIndexes = @"
                CREATE INDEX IF NOT EXISTS idx_history_symbol ON history_data(symbol);
                CREATE INDEX IF NOT EXISTS idx_history_trade_date ON history_data(trade_date);
                CREATE INDEX IF NOT EXISTS idx_history_frequency ON history_data(frequency);
                CREATE INDEX IF NOT EXISTS idx_history_symbol_freq ON history_data(symbol, frequency);
                CREATE INDEX IF NOT EXISTS idx_contract_main_symbol ON main_contracts(main_symbol)";

            using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = createHistoryTable;
                cmd.ExecuteNonQuery();
                cmd.CommandText = createMainContractTable;
                cmd.ExecuteNonQuery();
                cmd.CommandText = createIndexes;
                cmd.ExecuteNonQuery();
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
                        string frequency = bar.Frequency ?? "900s";

                        // 检查数据是否已存在
                        cmd.CommandText = "SELECT COUNT(*) FROM history_data WHERE symbol = $symbol AND trade_date = $trade_date AND frequency = $frequency";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(new DuckDBParameter("symbol", bar.Symbol));
                        cmd.Parameters.Add(new DuckDBParameter("trade_date", bar.TradeDate));
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));

                        long exists = Convert.ToInt64(cmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            // 更新已存在的数据
                            cmd.CommandText = @"
                                UPDATE history_data 
                                SET open = $open, high = $high, low = $low, close = $close, 
                                    volume = $volume, position = $position, updated_at = CURRENT_TIMESTAMP
                                WHERE symbol = $symbol AND trade_date = $trade_date AND frequency = $frequency";
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(new DuckDBParameter("symbol", bar.Symbol));
                            cmd.Parameters.Add(new DuckDBParameter("trade_date", bar.TradeDate));
                            cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                            cmd.Parameters.Add(new DuckDBParameter("open", bar.Open));
                            cmd.Parameters.Add(new DuckDBParameter("high", bar.High));
                            cmd.Parameters.Add(new DuckDBParameter("low", bar.Low));
                            cmd.Parameters.Add(new DuckDBParameter("close", bar.Close));
                            cmd.Parameters.Add(new DuckDBParameter("volume", bar.Volume));
                            cmd.Parameters.Add(new DuckDBParameter("position", bar.Position));
                            cmd.ExecuteNonQuery();
                            updatedCount++;
                        }
                        else
                        {
                            // 插入新数据
                            cmd.CommandText = @"
                                INSERT INTO history_data 
                                (symbol, trade_date, frequency, open, high, low, close, volume, position)
                                VALUES ($symbol, $trade_date, $frequency, $open, $high, $low, $close, $volume, $position)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.Add(new DuckDBParameter("symbol", bar.Symbol));
                            cmd.Parameters.Add(new DuckDBParameter("trade_date", bar.TradeDate));
                            cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                            cmd.Parameters.Add(new DuckDBParameter("open", bar.Open));
                            cmd.Parameters.Add(new DuckDBParameter("high", bar.High));
                            cmd.Parameters.Add(new DuckDBParameter("low", bar.Low));
                            cmd.Parameters.Add(new DuckDBParameter("close", bar.Close));
                            cmd.Parameters.Add(new DuckDBParameter("volume", bar.Volume));
                            cmd.Parameters.Add(new DuckDBParameter("position", bar.Position));
                            cmd.ExecuteNonQuery();
                            savedCount++;
                        }
                    }
                }

                return savedCount + updatedCount;
            });
        }

        public async Task<List<BarDisplayModel>> LoadHistoryDataAsync(string symbol, string frequency = null)
        {
            return await Task.Run(() =>
            {
                var loadedData = new List<BarDisplayModel>();

                using (var cmd = _connection.CreateCommand())
                {
                    string sql = @"
                        SELECT trade_date, symbol, frequency, open, high, low, close, volume, position
                        FROM history_data WHERE symbol = $symbol";

                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    sql += " ORDER BY trade_date";

                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loadedData.Add(new BarDisplayModel
                            {
                                TradeDate = reader.GetDateTime(0),
                                Symbol = reader.GetString(1),
                                Frequency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Open = reader.GetDouble(3),
                                High = reader.GetDouble(4),
                                Low = reader.GetDouble(5),
                                Close = reader.GetDouble(6),
                                Volume = reader.GetDouble(7),
                                Position = reader.GetDouble(8)
                            });
                        }
                    }
                }
                return loadedData;
            });
        }

        public async Task<PagedResult<BarDisplayModel>> LoadHistoryDataPagedAsync(string symbol, int pageNumber, int pageSize, string frequency = null)
        {
            return await Task.Run(() =>
            {
                var result = new PagedResult<BarDisplayModel>
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                using (var cmd = _connection.CreateCommand())
                {
                    // 获取总数
                    string countSql = "SELECT COUNT(*) FROM history_data WHERE symbol = $symbol";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        countSql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = countSql;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    result.TotalCount = Convert.ToInt32(cmd.ExecuteScalar());

                    // 获取分页数据
                    string dataSql = @"
                        SELECT trade_date, symbol, frequency, open, high, low, close, volume, position
                        FROM history_data WHERE symbol = $symbol";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        dataSql += " AND frequency = $frequency";
                    }
                    dataSql += " ORDER BY trade_date LIMIT $limit OFFSET $offset";

                    cmd.CommandText = dataSql;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    cmd.Parameters.Add(new DuckDBParameter("limit", pageSize));
                    cmd.Parameters.Add(new DuckDBParameter("offset", (pageNumber - 1) * pageSize));

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Data.Add(new BarDisplayModel
                            {
                                TradeDate = reader.GetDateTime(0),
                                Symbol = reader.GetString(1),
                                Frequency = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Open = reader.GetDouble(3),
                                High = reader.GetDouble(4),
                                Low = reader.GetDouble(5),
                                Close = reader.GetDouble(6),
                                Volume = reader.GetDouble(7),
                                Position = reader.GetDouble(8)
                            });
                        }
                    }
                }
                return result;
            });
        }

        public async Task<int> DeleteHistoryDataAsync(string symbol, string frequency = null)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "DELETE FROM history_data WHERE symbol = $symbol";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    return cmd.ExecuteNonQuery();
                }
            });
        }

        public async Task<int> DeleteHistoryDataByDateRangeAsync(string symbol, DateTime startDate, DateTime endDate, string frequency = null)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "DELETE FROM history_data WHERE symbol = $symbol AND trade_date BETWEEN $startDate AND $endDate";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    cmd.Parameters.Add(new DuckDBParameter("startDate", startDate));
                    cmd.Parameters.Add(new DuckDBParameter("endDate", endDate));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    return cmd.ExecuteNonQuery();
                }
            });
        }

        public async Task<int> UpdateHistoryDataAsync(BarDisplayModel data)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    string frequency = data.Frequency ?? "900s";
                    cmd.CommandText = @"
                        UPDATE history_data 
                        SET open = $open, high = $high, low = $low, close = $close, 
                            volume = $volume, position = $position, updated_at = CURRENT_TIMESTAMP
                        WHERE symbol = $symbol AND trade_date = $trade_date AND frequency = $frequency";
                    cmd.Parameters.Add(new DuckDBParameter("symbol", data.Symbol));
                    cmd.Parameters.Add(new DuckDBParameter("trade_date", data.TradeDate));
                    cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    cmd.Parameters.Add(new DuckDBParameter("open", data.Open));
                    cmd.Parameters.Add(new DuckDBParameter("high", data.High));
                    cmd.Parameters.Add(new DuckDBParameter("low", data.Low));
                    cmd.Parameters.Add(new DuckDBParameter("close", data.Close));
                    cmd.Parameters.Add(new DuckDBParameter("volume", data.Volume));
                    cmd.Parameters.Add(new DuckDBParameter("position", data.Position));
                    return cmd.ExecuteNonQuery();
                }
            });
        }

        public async Task<bool> HistoryDataExistsAsync(string symbol, DateTime tradeDate, string frequency = null)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "SELECT COUNT(*) FROM history_data WHERE symbol = $symbol AND trade_date = $trade_date";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    cmd.Parameters.Add(new DuckDBParameter("trade_date", tradeDate));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    long count = Convert.ToInt64(cmd.ExecuteScalar());
                    return count > 0;
                }
            });
        }

        public async Task<List<string>> GetAvailableSymbolsAsync()
        {
            return await Task.Run(() =>
            {
                var symbols = new List<string>();
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT DISTINCT symbol FROM history_data ORDER BY symbol";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            symbols.Add(reader.GetString(0));
                        }
                    }
                }
                return symbols;
            });
        }

        public async Task<List<string>> GetAvailableFrequenciesAsync(string symbol = null)
        {
            return await Task.Run(() =>
            {
                var frequencies = new List<string>();
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "SELECT DISTINCT frequency FROM history_data WHERE frequency IS NOT NULL";
                    if (!string.IsNullOrEmpty(symbol))
                    {
                        sql += " AND symbol = $symbol";
                    }
                    sql += " ORDER BY frequency";

                    cmd.CommandText = sql;
                    if (!string.IsNullOrEmpty(symbol))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            frequencies.Add(reader.GetString(0));
                        }
                    }
                }
                return frequencies;
            });
        }

        // 主力合约相关方法保持不变
        public async Task<int> SaveMainContractsAsync(List<MainContractInfo> contracts)
        {
            return await Task.Run(() =>
            {
                int savedCount = 0;

                using (var cmd = _connection.CreateCommand())
                {
                    foreach (var contract in contracts)
                    {
                        cmd.CommandText = @"
                            INSERT OR REPLACE INTO main_contracts 
                            (product_id, product_name, main_symbol, exchange, contract_month, last_trade_date, delivery_month)
                            VALUES ($product_id, $product_name, $main_symbol, $exchange, $contract_month, $last_trade_date, $delivery_month)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(new DuckDBParameter("product_id", contract.ProductId));
                        cmd.Parameters.Add(new DuckDBParameter("product_name", contract.ProductName ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("main_symbol", contract.MainSymbol ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("exchange", contract.Exchange ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("contract_month", contract.ContractMonth ?? ""));
                        cmd.Parameters.Add(new DuckDBParameter("last_trade_date", contract.LastTradeDate == DateTime.MinValue ? (object)DBNull.Value : contract.LastTradeDate));
                        cmd.Parameters.Add(new DuckDBParameter("delivery_month", contract.DeliveryMonth ?? ""));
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

        public async Task<int> DeleteMainContractAsync(string productId)
        {
            return await Task.Run(() =>
            {
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM main_contracts WHERE product_id = $product_id";
                    cmd.Parameters.Add(new DuckDBParameter("product_id", productId));
                    return cmd.ExecuteNonQuery();
                }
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
                        cmd.CommandText = "SELECT COUNT(*) as total_records, COUNT(DISTINCT symbol) as total_symbols, COUNT(DISTINCT frequency) as total_frequencies FROM history_data";
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                stats.TotalRecords = reader.GetInt64(0);
                                stats.TotalSymbols = reader.GetInt64(1);
                                stats.TotalFrequencies = reader.GetInt64(2);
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
    }
}