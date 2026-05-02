using System.IO;
using System.Data;
using System.Dynamic;
using DuckDB.NET.Data;
using MyQuantDemo.Models;
using MyQuantDemo.Interfaces;

namespace MyQuantDemo.Services
{
    public class DatabaseService : IDatabaseService, IDisposable
    {
        private DuckDBConnection _connection;
        private bool _isInitialized;
        private string _databasePath;
        private readonly object _lockObject = new object();
        private bool _disposed = false;

        public bool IsInitialized => _isInitialized;

        public async Task<bool> InitializeAsync(string databasePath)
        {
            return await Task.Run(() =>
            {
                lock (_lockObject)
                {
                    try
                    {
                        _databasePath = databasePath;
                        // 确保目录存在
                        var directory = Path.GetDirectoryName(_databasePath);
                        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }
                        // 使用完整的连接字符串，包含性能优化参数
                        string connectionString = $"Data Source={_databasePath};";
                        System.Diagnostics.Debug.WriteLine($"尝试连接: {connectionString}");
                        _connection = new DuckDBConnection(connectionString);
                        _connection.Open();
                        // 检查连接状态
                        if (_connection.State != ConnectionState.Open)
                        {
                            System.Diagnostics.Debug.WriteLine("连接未能成功打开");
                            return false;
                        }
                        System.Diagnostics.Debug.WriteLine("连接成功打开");
                        // 配置数据库
                        ConfigureDatabase();
                        CreateTables();
                        _isInitialized = true;
                        System.Diagnostics.Debug.WriteLine($"数据库初始化成功: {_databasePath}");
                        // 初始化后执行一次checkpoint
                        ForceCheckpoint();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"数据库初始化失败: {ex.GetType().Name} - {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"堆栈: {ex.StackTrace}");
                        _isInitialized = false;
                        return false;
                    }
                }
            });
        }
        private void ConfigureDatabase()
        {
            try
            {
                using (var cmd = _connection.CreateCommand())
                {
                    // 先检查当前模式
                    cmd.CommandText = "PRAGMA journal_mode";
                    var currentMode = cmd.ExecuteScalar()?.ToString();
                    System.Diagnostics.Debug.WriteLine($"当前日志模式: {currentMode}");
                    // 设置WAL模式
                    cmd.CommandText = "PRAGMA journal_mode=WAL";
                    var newMode = cmd.ExecuteScalar()?.ToString();
                    System.Diagnostics.Debug.WriteLine($"新日志模式: {newMode}");
                    // 设置自动checkpoint阈值（每1024页执行一次checkpoint）
                    try
                    {
                        cmd.CommandText = "PRAGMA wal_autocheckpoint=1024";
                        cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine("设置自动checkpoint阈值成功");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"设置自动checkpoint失败（可忽略）: {ex.Message}");
                    }
                    // 设置checkpoint阈值（16MB）
                    try
                    {
                        cmd.CommandText = "PRAGMA checkpoint_threshold=16384";
                        cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine("设置checkpoint阈值成功");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"设置checkpoint阈值失败（可忽略）: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置数据库失败: {ex.Message}");
                // 配置失败不抛出异常，继续执行
            }
        }
        private void CreateTables()
        {
            string createHistoryTable = @"
                CREATE TABLE IF NOT EXISTS history_data (
                    trade_date TIMESTAMP NOT NULL,
                    symbol VARCHAR(50) NOT NULL,
                    frequency VARCHAR(20) NOT NULL,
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
                System.Diagnostics.Debug.WriteLine("创建历史数据表...");
                cmd.CommandText = createHistoryTable;
                cmd.ExecuteNonQuery();
                System.Diagnostics.Debug.WriteLine("创建主力合约表...");
                cmd.CommandText = createMainContractTable;
                cmd.ExecuteNonQuery();
                System.Diagnostics.Debug.WriteLine("创建索引...");
                cmd.CommandText = createIndexes;
                cmd.ExecuteNonQuery();
            }
            System.Diagnostics.Debug.WriteLine("所有表创建完成");
            // 建表后尝试checkpoint
            try
            {
                ForceCheckpoint();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"初始化Checkpoint失败（可忽略）: {ex.Message}");
            }
        }
        /// <summary>
        /// 强制Checkpoint - 将WAL数据合并到主数据库
        /// </summary>
        private void ForceCheckpoint()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
                return;
            try
            {
                using (var cmd = _connection.CreateCommand())
                {
                    // 方法1: 尝试完整checkpoint并截断WAL
                    try
                    {
                        cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE)";
                        var result = cmd.ExecuteScalar();
                        System.Diagnostics.Debug.WriteLine($"Checkpoint完成(TRUNCATE): {result}");
                    }
                    catch
                    {
                        // 方法2: 如果TRUNCATE不支持，尝试FULL checkpoint
                        try
                        {
                            cmd.CommandText = "PRAGMA wal_checkpoint(FULL)";
                            var result = cmd.ExecuteScalar();
                            System.Diagnostics.Debug.WriteLine($"Checkpoint完成(FULL): {result}");
                        }
                        catch
                        {
                            // 方法3: 使用普通checkpoint
                            cmd.CommandText = "PRAGMA wal_checkpoint";
                            var result = cmd.ExecuteScalar();
                            System.Diagnostics.Debug.WriteLine($"Checkpoint完成: {result}");
                        }
                    }
                }
                // 等待一下确保磁盘写入完成
                Thread.Sleep(50);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Checkpoint失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 手动触发checkpoint，强制将WAL合并到主数据库
        /// </summary>
        public async Task<bool> ManualCheckpointAsync()
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return false;
            return await Task.Run(() =>
            {
                try
                {
                    ForceCheckpoint();
                    // 验证checkpoint是否成功
                    var walFile = _databasePath + ".wal";
                    if (File.Exists(walFile))
                    {
                        var walSize = new FileInfo(walFile).Length;
                        System.Diagnostics.Debug.WriteLine($"WAL文件大小: {walSize} bytes");
                        return walSize == 0;
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"手动checkpoint失败: {ex.Message}");
                    return false;
                }
            });
        }
        /// <summary>
        /// 获取数据库状态信息
        /// </summary>
        public async Task<Dictionary<string, object>> GetDatabaseStatusAsync()
        {
            var status = new Dictionary<string, object>();

            if (_connection?.State == ConnectionState.Open)
            {
                await Task.Run(() =>
                {
                    using (var cmd = _connection.CreateCommand())
                    {
                        try
                        {
                            cmd.CommandText = "PRAGMA journal_mode";
                            status["journal_mode"] = cmd.ExecuteScalar()?.ToString();

                            cmd.CommandText = "PRAGMA wal_checkpoint";
                            var result = cmd.ExecuteScalar();
                            status["checkpoint_status"] = result;
                        }
                        catch (Exception ex)
                        {
                            status["error"] = ex.Message;
                        }
                    }
                    var walFile = _databasePath + ".wal";
                    status["wal_exists"] = File.Exists(walFile);
                    if (File.Exists(walFile))
                    {
                        status["wal_size"] = new FileInfo(walFile).Length;
                    }
                    var dbFile = _databasePath;
                    status["db_exists"] = File.Exists(dbFile);
                    if (File.Exists(dbFile))
                    {
                        status["db_size"] = new FileInfo(dbFile).Length;
                    }

                    status["connection_state"] = _connection.State.ToString();
                });
            }
            else
            {
                status["connection_state"] = "Closed";
                status["error"] = "数据库未连接";
            }

            return status;
        }

        /// <summary>
        /// 批量保存历史数据
        /// </summary>
        public async Task<int> SaveHistoryDataAsync(List<BarDisplayModel> data)
        {
            if (data == null || data.Count == 0)
                return 0;

            if (!_isInitialized || _connection == null || _connection.State != ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("数据库未初始化或连接已关闭");
                return 0;
            }

            return await Task.Run(() =>
            {
                int savedCount = 0;
                int updatedCount = 0;

                using (var transaction = _connection.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = _connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;

                            foreach (var bar in data)
                            {
                                string frequency = bar.Frequency ?? "900s";

                                // 使用 INSERT OR REPLACE 避免复杂的冲突处理
                                cmd.CommandText = @"
                                    INSERT OR REPLACE INTO history_data 
                                    (symbol, trade_date, frequency, open, high, low, close, volume, position, updated_at)
                                    VALUES ($symbol, $trade_date, $frequency, $open, $high, $low, $close, $volume, $position, CURRENT_TIMESTAMP)";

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

                                int result = cmd.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    savedCount++;
                                }
                            }
                        }
                        transaction.Commit();

                        // 每隔一定数量的记录才执行checkpoint，避免性能问题
                        if (savedCount % 1000 == 0 || savedCount == data.Count)
                        {
                            ForceCheckpoint();
                        }

                        System.Diagnostics.Debug.WriteLine($"批量保存完成 - 共 {savedCount} 条新增/更新");
                        return savedCount + updatedCount;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        System.Diagnostics.Debug.WriteLine($"批量保存失败: {ex.Message}");
                        throw;
                    }
                }
            });
        }

        /// <summary>
        /// 加载所有历史数据
        /// </summary>
        public async Task<List<BarDisplayModel>> LoadHistoryDataAsync(string symbol, string frequency = null)
        {
            if (!_isInitialized || _connection == null || _connection.State != ConnectionState.Open)
            {
                System.Diagnostics.Debug.WriteLine("数据库未初始化或连接已关闭");
                return new List<BarDisplayModel>();
            }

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
                    cmd.Parameters.Clear();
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

        /// <summary>
        /// 分页加载历史数据
        /// </summary>
        public async Task<PagedResult<BarDisplayModel>> LoadHistoryDataPagedAsync(string symbol, int pageNumber, int pageSize, string frequency = null)
        {
            if (!_isInitialized || _connection == null || _connection.State != ConnectionState.Open)
            {
                return new PagedResult<BarDisplayModel> { Data = new List<BarDisplayModel>() };
            }

            return await Task.Run(() =>
            {
                var result = new PagedResult<BarDisplayModel>
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = new List<BarDisplayModel>()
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

                    if (result.TotalCount == 0) return result;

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
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return 0;

            return await Task.Run(() =>
            {
                int result;
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "DELETE FROM history_data WHERE symbol = $symbol";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = sql;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    result = cmd.ExecuteNonQuery();
                }

                // 删除后执行checkpoint
                ForceCheckpoint();
                return result;
            });
        }

        public async Task<int> DeleteHistoryDataByDateRangeAsync(string symbol, DateTime startDate, DateTime endDate, string frequency = null)
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return 0;

            return await Task.Run(() =>
            {
                int result;
                using (var cmd = _connection.CreateCommand())
                {
                    string sql = "DELETE FROM history_data WHERE symbol = $symbol AND trade_date BETWEEN $startDate AND $endDate";
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        sql += " AND frequency = $frequency";
                    }
                    cmd.CommandText = sql;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("symbol", symbol));
                    cmd.Parameters.Add(new DuckDBParameter("startDate", startDate));
                    cmd.Parameters.Add(new DuckDBParameter("endDate", endDate));
                    if (!string.IsNullOrEmpty(frequency))
                    {
                        cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    }
                    result = cmd.ExecuteNonQuery();
                }

                // 删除后执行checkpoint
                ForceCheckpoint();
                return result;
            });
        }

        public async Task<int> UpdateHistoryDataAsync(BarDisplayModel data)
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return 0;

            return await Task.Run(() =>
            {
                int result;
                using (var cmd = _connection.CreateCommand())
                {
                    string frequency = data.Frequency ?? "900s";
                    cmd.CommandText = @"
                        UPDATE history_data 
                        SET open = $open, high = $high, low = $low, close = $close, 
                            volume = $volume, position = $position, updated_at = CURRENT_TIMESTAMP
                        WHERE symbol = $symbol AND trade_date = $trade_date AND frequency = $frequency";
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("symbol", data.Symbol));
                    cmd.Parameters.Add(new DuckDBParameter("trade_date", data.TradeDate));
                    cmd.Parameters.Add(new DuckDBParameter("frequency", frequency));
                    cmd.Parameters.Add(new DuckDBParameter("open", data.Open));
                    cmd.Parameters.Add(new DuckDBParameter("high", data.High));
                    cmd.Parameters.Add(new DuckDBParameter("low", data.Low));
                    cmd.Parameters.Add(new DuckDBParameter("close", data.Close));
                    cmd.Parameters.Add(new DuckDBParameter("volume", data.Volume));
                    cmd.Parameters.Add(new DuckDBParameter("position", data.Position));
                    result = cmd.ExecuteNonQuery();
                }

                // 更新后执行checkpoint
                ForceCheckpoint();
                return result;
            });
        }

        public async Task<bool> HistoryDataExistsAsync(string symbol, DateTime tradeDate, string frequency = null)
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return false;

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
                    cmd.Parameters.Clear();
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
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return new List<string>();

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
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return new List<string>();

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
                    cmd.Parameters.Clear();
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

        public async Task<int> SaveMainContractsAsync(List<MainContractInfo> contracts)
        {
            if (contracts == null || contracts.Count == 0)
                return 0;

            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return 0;

            return await Task.Run(() =>
            {
                int savedCount = 0;

                using (var transaction = _connection.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = _connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            cmd.CommandText = @"
                                INSERT OR REPLACE INTO main_contracts 
                                (product_id, product_name, main_symbol, exchange, contract_month, last_trade_date, delivery_month, updated_at)
                                VALUES ($product_id, $product_name, $main_symbol, $exchange, $contract_month, CURRENT_TIMESTAMP)";

                            foreach (var contract in contracts)
                            {
                                cmd.Parameters.Clear();
                                cmd.Parameters.Add(new DuckDBParameter("product_id", contract.ProductId));
                                cmd.Parameters.Add(new DuckDBParameter("product_name", contract.ProductName ?? ""));
                                cmd.Parameters.Add(new DuckDBParameter("main_symbol", contract.MainSymbol ?? ""));
                                cmd.Parameters.Add(new DuckDBParameter("exchange", contract.Exchange ?? ""));
                                cmd.Parameters.Add(new DuckDBParameter("contract_month", contract.ContractMonth ?? ""));
                                savedCount += cmd.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        ForceCheckpoint();
                        return savedCount;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        System.Diagnostics.Debug.WriteLine($"保存主力合约失败: {ex.Message}");
                        throw;
                    }
                }
            });
        }

        public async Task<List<MainContractInfo>> LoadMainContractsAsync()
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return new List<MainContractInfo>();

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
                            });
                        }
                    }
                }
                return loadedContracts;
            });
        }

        public async Task<int> DeleteMainContractAsync(string productId)
        {
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return 0;

            return await Task.Run(() =>
            {
                int result;
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM main_contracts WHERE product_id = $product_id";
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(new DuckDBParameter("product_id", productId));
                    result = cmd.ExecuteNonQuery();
                }

                ForceCheckpoint();
                return result;
            });
        }

        public async Task<DatabaseStats> GetStatisticsAsync()
        {
            var stats = new DatabaseStats();

            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return stats;

            return await Task.Run(() =>
            {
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
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"获取统计信息失败: {ex.Message}");
                    }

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
            if (!_isInitialized || _connection?.State != ConnectionState.Open)
                return new List<dynamic>();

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
                            var expando = new ExpandoObject();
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

        public void Dispose()
        {
            if (!_disposed)
            {
                if (_connection != null)
                {
                    if (_connection.State == ConnectionState.Open)
                    {
                        try
                        {
                            System.Diagnostics.Debug.WriteLine("开始清理数据库连接...");

                            // 1. 先执行多次checkpoint确保数据写入
                            for (int i = 0; i < 3; i++)
                            {
                                ForceCheckpoint();
                                System.Threading.Thread.Sleep(50);
                            }

                            // 2. 执行一个简单的查询强制刷新
                            using (var cmd = _connection.CreateCommand())
                            {
                                cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master";
                                cmd.ExecuteScalar();
                            }

                            // 3. 再次checkpoint
                            ForceCheckpoint();

                            // 4. 最后关闭连接
                            _connection.Close();
                            System.Diagnostics.Debug.WriteLine("数据库连接已关闭");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"关闭连接时出错: {ex.Message}");
                        }
                    }
                    _connection.Dispose();
                    _connection = null;
                }
                // 5. 额外确保WAL文件被合并（通过重新打开一个临时连接）
                if (!string.IsNullOrEmpty(_databasePath) && File.Exists(_databasePath))
                {
                    try
                    {
                        using (var tempConnection = new DuckDBConnection($"Data Source={_databasePath}"))
                        {
                            tempConnection.Open();
                            using (var cmd = tempConnection.CreateCommand())
                            {
                                cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE)";
                                cmd.ExecuteScalar();

                                // 再次执行确保完全合并
                                cmd.CommandText = "PRAGMA wal_checkpoint";
                                cmd.ExecuteScalar();
                            }
                            tempConnection.Close();
                        }

                        // 验证WAL文件是否被删除或清空
                        var walFile = _databasePath + ".wal";
                        if (File.Exists(walFile))
                        {
                            var walSize = new FileInfo(walFile).Length;
                            System.Diagnostics.Debug.WriteLine($"二次checkpoint后WAL文件大小: {walSize} bytes");
                            if (walSize == 0)
                            {
                                File.Delete(walFile);
                                System.Diagnostics.Debug.WriteLine("WAL文件已删除");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"二次checkpoint失败: {ex.Message}");
                    }
                }
                _disposed = true;
                _isInitialized = false;
            }
        }
    }
}