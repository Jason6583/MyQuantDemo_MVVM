using GMSDK;
using System.Diagnostics;
using MyQuantDemo.Models;
using MyQuantDemo.Interfaces;

namespace MyQuantDemo.Services
{
    public class GMSDKService : IGMSDKService
    {
        private bool _isInitialized;
        private string _lastError;
        private string _token;

        public bool IsInitialized => _isInitialized;
        public string LastError => _lastError;

        public async Task<bool> InitializeAsync(string token)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _token = token;
                    int initResult = GMApi.SetToken(token);
                    if (initResult != 0)
                    {
                        _lastError = $"Token设置失败，错误码：{initResult}";
                        _isInitialized = false;
                        return false;
                    }
                    _isInitialized = true;
                    _lastError = null;
                    return true;
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    _isInitialized = false;
                    return false;
                }
            });
        }

        public async Task<List<BarDisplayModel>> QueryHistoryDataAsync(string symbol, string frequency, string startDate, string endDate)
        {
            return await Task.Run(() =>
            {
                try
                {
                    GMDataList<Bar> result = GMApi.HistoryBars(
                        symbols: symbol,
                        frequency: frequency,
                        startTime: startDate,
                        endTime: endDate,
                        adjust: Adjust.ADJUST_NONE,
                        adjustEndTime: null,
                        skipSuspended: true,
                        fillMissing: null
                    );

                    if (result == null || result.data == null || result.data.Count == 0)
                    {
                        return new List<BarDisplayModel>();
                    }

                    var displayData = result.data.Select(bar => new BarDisplayModel
                    {
                        TradeDate = bar.eob,
                        Symbol = bar.symbol,
                        Frequency = frequency,
                        Open = bar.open,
                        High = bar.high,
                        Low = bar.low,
                        Close = bar.close,
                        Volume = bar.volume,
                        Position = bar.position
                    }).ToList();

                    return displayData;
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    return null;
                }
            });
        }
        public async Task<Dictionary<string, List<BarDisplayModel>>> QueryMultipleHistoryDataAsync(
            List<string> symbols, string frequency, string startDate, string endDate)
        {
            return await Task.Run(() =>
            {
                var resultDict = new Dictionary<string, List<BarDisplayModel>>();
                string combinedSymbols = string.Join(",", symbols);

                try
                {
                    GMDataList<Bar> result = GMApi.HistoryBars(
                        symbols: combinedSymbols,
                        frequency: frequency,
                        startTime: startDate,
                        endTime: endDate,
                        adjust: Adjust.ADJUST_NONE,
                        adjustEndTime: null,
                        skipSuspended: true,
                        fillMissing: null
                    );

                    if (result != null && result.data != null)
                    {
                        var grouped = result.data.GroupBy(bar => bar.symbol);
                        foreach (var group in grouped)
                        {
                            resultDict[group.Key] = group.Select(bar => new BarDisplayModel
                            {
                                TradeDate = bar.eob,
                                Symbol = bar.symbol,
                                Frequency = frequency,
                                Open = bar.open,
                                High = bar.high,
                                Low = bar.low,
                                Close = bar.close,
                                Volume = bar.volume,
                                Position = bar.position
                            }).ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                }

                return resultDict;
            });
        }

        /// <summary>
        /// 获取主力合约列表（使用 FutGetContinuousContracts API）
        /// 根据官方文档：每个品种只选出唯一一个主力合约
        /// 规则：金融期货（中金所）按成交量最大，商品期货按持仓量最大
        /// </summary>
        public async Task<List<MainContractInfo>> GetMainContractsAsync()
        {
            return await Task.Run(() =>
            {
                var mainContracts = new List<MainContractInfo>();
                var productList = GetProductList();

                foreach (var csymbol in productList)
                {
                    try
                    {
                        // 调用 FutGetContinuousContracts 查询主力连续合约对应的真实合约
                        var continuousContracts = GMApi.FutGetContinuousContracts(csymbol, null, null);

                        string actualContractSymbol = null;
                        DateTime? lastTradeDate = null;
                        string tradeDate = null;

                        if (continuousContracts != null && continuousContracts.data != null && continuousContracts.data.Count > 0)
                        {
                            // 获取最新的映射关系（按交易日期降序）
                            var latestMapping = continuousContracts.data
                                .OrderByDescending(x => x.tradeDate)
                                .FirstOrDefault();
                            if (!string.IsNullOrEmpty(latestMapping.symbol))
                            {
                                actualContractSymbol = latestMapping.symbol;
                                tradeDate = latestMapping.tradeDate.ToString();
                                lastTradeDate = latestMapping.tradeDate;
                            }
                        }

                        //// 获取合约详细信息
                        //string productCode = csymbol.Split('.').Last();
                        //var contractInfoList = GMApi.FutGetContractInfo(productCode);
                        //var contractInfo = contractInfoList?.data.FirstOrDefault();

                        //if (string.IsNullOrEmpty(actualContractSymbol))
                        //{
                        //    actualContractSymbol = $"{csymbol} (无映射数据)";
                        //}

                        var mainContractInfo = new MainContractInfo
                        {
                            ProductId = csymbol,
                            ProductName = GetProductName(csymbol),
                            MainSymbol = actualContractSymbol,
                            Exchange = csymbol.Split('.')[0],
                            ContractMonth = ExtractContractMonth(actualContractSymbol),
                            ContinuousType = "Main"
                        };

                        mainContracts.Add(mainContractInfo);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"获取 {csymbol} 主力合约失败: {ex.Message}");
                        mainContracts.Add(new MainContractInfo
                        {
                            ProductId = csymbol,
                            ProductName = GetProductName(csymbol),
                            MainSymbol = $"获取失败: {ex.Message}",
                            Exchange = csymbol.Split('.')[0],
                            ContractMonth = "",
                            ContinuousType = "Main"
                        });
                    }
                }

                return mainContracts;
            });
        }

        /// <summary>
        /// 获取主力合约及完整的连续合约映射历史
        /// </summary>
        /// <param name="csymbol">连续合约代码，如 SHFE.rb</param>
        /// <param name="startDate">开始日期，格式 yyyy-MM-dd</param>
        /// <param name="endDate">结束日期，格式 yyyy-MM-dd</param>
        /// <returns>包含完整映射历史的合约信息</returns>
        public async Task<Dictionary<DateTime, string>> GetContinuousContractMappingAsync(
            string csymbol, string startDate = null, string endDate = null)
        {
            return await Task.Run(() =>
            {
                var mapping = new Dictionary<DateTime, string>();

                try
                {
                    var result = GMApi.FutGetContinuousContracts(csymbol, startDate, endDate);

                    if (result != null && result.data != null)
                    {
                        foreach (var item in result.data)
                        {
                            if (!string.IsNullOrEmpty(item.symbol))
                            {
                                mapping[item.tradeDate] = item.symbol;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    Debug.WriteLine($"获取连续合约映射失败: {ex.Message}");
                }

                return mapping;
            });
        }

        /// <summary>
        /// 获取次主力连续合约对应的真实合约
        /// 规则：金融期货按成交量第二大，商品期货按持仓量第二大
        /// </summary>
        /// <param name="csymbol">连续合约代码，次主力使用后缀 "22"，如 CFFEX.IF22</param>
        public async Task<List<MainContractInfo>> GetSubMainContractsAsync()
        {
            return await Task.Run(() =>
            {
                var subMainContracts = new List<MainContractInfo>();
                var productList = GetProductList();

                foreach (var product in productList)
                {
                    try
                    {
                        // 次主力连续合约代码：原代码 + "22"
                        string subMainSymbol = $"{product}22";
                        var continuousContracts = GMApi.FutGetContinuousContracts(subMainSymbol, null, null);

                        string actualContractSymbol = null;
                        DateTime? lastTradeDate = null;

                        if (continuousContracts != null && continuousContracts.data != null && continuousContracts.data.Count > 0)
                        {
                            var latestMapping = continuousContracts.data
                                .OrderByDescending(x => x.tradeDate)
                                .FirstOrDefault();

                            if (!string.IsNullOrEmpty(latestMapping.symbol))
                            {
                                actualContractSymbol = latestMapping.symbol;
                                lastTradeDate = latestMapping.tradeDate;
                            }
                        }

                        subMainContracts.Add(new MainContractInfo
                        {
                            ProductId = product,
                            ProductName = GetProductName(product),
                            MainSymbol = actualContractSymbol ?? $"{subMainSymbol} (无映射数据)",
                            Exchange = product.Split('.')[0],
                            ContractMonth = ExtractContractMonth(actualContractSymbol ?? ""),
                            ContinuousType = "SubMain"
                        });
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"获取 {product} 次主力合约失败: {ex.Message}");
                    }
                }

                return subMainContracts;
            });
        }

        /// <summary>
        /// 获取月份连续合约（最近5个月）
        /// 00-04 分别对应最近到第5近的月份合约
        /// </summary>
        /// <param name="csymbol">连续合约基础代码，如 SHFE.rb</param>
        /// <returns>月份连续合约列表，Key为月份序号，Value为真实合约代码</returns>
        public async Task<Dictionary<string, string>> GetMonthContinuousContractsAsync(string csymbol)
        {
            return await Task.Run(() =>
            {
                var monthContracts = new Dictionary<string, string>();
                var monthSuffixes = new[] { "00", "01", "02", "03", "04" };

                foreach (var suffix in monthSuffixes)
                {
                    try
                    {
                        string monthSymbol = $"{csymbol}{suffix}";
                        var result = GMApi.FutGetContinuousContracts(monthSymbol, null, null);

                        if (result != null && result.data != null && result.data.Count > 0)
                        {
                            var latestMapping = result.data
                                .OrderByDescending(x => x.tradeDate)
                                .FirstOrDefault();
                            if ( !string.IsNullOrEmpty(latestMapping.symbol))
                            {
                                monthContracts[suffix] = latestMapping.symbol;
                            }
                            else
                            {
                                monthContracts[suffix] = $"{monthSymbol} (无数据)";
                            }
                        }
                        else
                        {
                            monthContracts[suffix] = $"{monthSymbol} (无数据)";
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"获取 {csymbol}{suffix} 月份连续合约失败: {ex.Message}");
                        monthContracts[suffix] = $"获取失败: {ex.Message}";
                    }
                }

                return monthContracts;
            });
        }

        /// <summary>
        /// 批量获取多个品种的主力合约信息（更高效的实现）
        /// </summary>
        public async Task<List<MainContractInfo>> GetMainContractsBatchAsync()
        {
            return await Task.Run(() =>
            {
                var mainContracts = new List<MainContractInfo>();
                var productList = GetProductList();
                var productNames = GetProductNameDictionary();

                foreach (var csymbol in productList)
                {
                    try
                    {
                        // 调用 FutGetContinuousContracts 获取最新主力合约映射
                        var continuousContracts = GMApi.FutGetContinuousContracts(csymbol, null, null);

                        if (continuousContracts?.data != null && continuousContracts.data.Count > 0)
                        {
                            // 获取最新的映射
                            var latestMapping = continuousContracts.data
                                .OrderByDescending(x => x.tradeDate)
                                .First();

                            string exchange = csymbol.Split('.')[0];
                            string productCode = csymbol.Split('.').Last();

                            // 获取合约信息（交割月等）
                            var contractInfoList = GMApi.FutGetContractInfo(productCode);
                            var contractInfo = contractInfoList?.data.FirstOrDefault();
                            mainContracts.Add(new MainContractInfo
                            {
                                ProductId = csymbol,
                                ProductName = productNames.TryGetValue(csymbol, out string name) ? name : csymbol,
                                MainSymbol = latestMapping.symbol,
                                Exchange = exchange,
                                ContractMonth = ExtractContractMonth(latestMapping.symbol),
                                ContinuousType = "Main"
                            });
                        }
                        else
                        {
                            // 无数据时的处理
                            mainContracts.Add(new MainContractInfo
                            {
                                ProductId = csymbol,
                                ProductName = productNames.TryGetValue(csymbol, out string name) ? name : csymbol,
                                MainSymbol = "暂无主力合约数据",
                                Exchange = csymbol.Split('.')[0],
                                ContinuousType = "Main"
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"获取 {csymbol} 主力合约失败: {ex.Message}");
                        mainContracts.Add(new MainContractInfo
                        {
                            ProductId = csymbol,
                            ProductName = productNames.TryGetValue(csymbol, out string name) ? name : csymbol,
                            MainSymbol = $"获取失败: {ex.Message}",
                            Exchange = csymbol.Split('.')[0],
                            ContinuousType = "Main"
                        });
                    }
                }
                return mainContracts;
            });
        }
        // ==================== 辅助方法 ====================
        private List<string> GetProductList()
        {
            return new List<string>
            {
                // 上期所
                "SHFE.rb", "SHFE.cu", "SHFE.al", "SHFE.au", "SHFE.ag", "SHFE.ru",
                "SHFE.ni", "SHFE.zn", "SHFE.pb", "SHFE.sn", "SHFE.ss", "SHFE.bu",
                "SHFE.fu", "SHFE.sp", "SHFE.wr", "SHFE.hc",           
                // 大商所
                "DCE.m", "DCE.y", "DCE.a", "DCE.b", "DCE.c", "DCE.l", "DCE.v",
                "DCE.pp", "DCE.j", "DCE.jm", "DCE.i", "DCE.eg", "DCE.eb", "DCE.pg",
                "DCE.lh", "DCE.rr", "DCE.cs",    
                // 郑商所
                "CZCE.SR", "CZCE.TA", "CZCE.MA", "CZCE.CF", "CZCE.RM", "CZCE.OI",
                "CZCE.ZC", "CZCE.AP", "CZCE.CJ", "CZCE.PF", "CZCE.PK", "CZCE.SA",
                "CZCE.UR", "CZCE.SM", "CZCE.SF",   
                // 中金所
                "CFFEX.IF", "CFFEX.IH", "CFFEX.IC", "CFFEX.IM", "CFFEX.T", "CFFEX.TF", "CFFEX.TS"
            };
        }
        private Dictionary<string, string> GetProductNameDictionary()
        {
            return new Dictionary<string, string>
            {
                // 上期所
                { "SHFE.rb", "螺纹钢" }, { "SHFE.cu", "铜" }, { "SHFE.al", "铝" },
                { "SHFE.au", "黄金" }, { "SHFE.ag", "白银" }, { "SHFE.ru", "天然橡胶" },
                { "SHFE.ni", "镍" }, { "SHFE.zn", "锌" }, { "SHFE.pb", "铅" },
                { "SHFE.sn", "锡" }, { "SHFE.ss", "不锈钢" }, { "SHFE.bu", "沥青" },
                { "SHFE.fu", "燃料油" }, { "SHFE.sp", "纸浆" }, { "SHFE.wr", "线材" },
                { "SHFE.hc", "热轧卷板" },
                // 大商所
                { "DCE.m", "豆粕" }, { "DCE.y", "豆油" }, { "DCE.a", "黄大豆1号" },
                { "DCE.b", "黄大豆2号" }, { "DCE.c", "玉米" }, { "DCE.l", "聚乙烯" },
                { "DCE.v", "聚氯乙烯" }, { "DCE.pp", "聚丙烯" }, { "DCE.j", "焦炭" },
                { "DCE.jm", "焦煤" }, { "DCE.i", "铁矿石" }, { "DCE.eg", "乙二醇" },
                { "DCE.eb", "苯乙烯" }, { "DCE.pg", "液化石油气" }, { "DCE.lh", "生猪" },
                { "DCE.rr", "粳米" }, { "DCE.cs", "玉米淀粉" }, 
                // 郑商所
                { "CZCE.SR", "白糖" }, { "CZCE.TA", "PTA" }, { "CZCE.MA", "甲醇" },
                { "CZCE.CF", "棉花" }, { "CZCE.RM", "菜籽粕" }, { "CZCE.OI", "菜籽油" },
                { "CZCE.ZC", "动力煤" }, { "CZCE.AP", "苹果" }, { "CZCE.CJ", "红枣" },
                { "CZCE.PF", "短纤" }, { "CZCE.PK", "花生" }, { "CZCE.SA", "纯碱" },
                { "CZCE.UR", "尿素" }, { "CZCE.SM", "锰硅" }, { "CZCE.SF", "硅铁" },
                // 中金所
                { "CFFEX.IF", "沪深300股指期货" }, { "CFFEX.IH", "上证50股指期货" },
                { "CFFEX.IC", "中证500股指期货" }, { "CFFEX.IM", "中证1000股指期货" },
                { "CFFEX.T", "10年期国债期货" }, { "CFFEX.TF", "5年期国债期货" },
                { "CFFEX.TS", "2年期国债期货" }
            };
        }
        private string GetProductName(string productId)
        {
            var names = GetProductNameDictionary();
            return names.TryGetValue(productId, out string name) ? name : productId;
        }
        private string ExtractContractMonth(string symbol)
        {
            if (string.IsNullOrEmpty(symbol)) return "";
            var match = System.Text.RegularExpressions.Regex.Match(symbol, @"(\d{4,6})$");
            return match.Success ? match.Groups[1].Value : "";
        }
    }
}