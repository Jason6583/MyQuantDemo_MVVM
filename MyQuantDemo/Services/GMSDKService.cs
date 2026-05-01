using GMSDK;
using MyQuantDemo.Models;
using System.Diagnostics;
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
                    // 根据官方文档使用正确的参数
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

        // 新增：支持批量查询多个合约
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

        // 获取主力合约方法保持不变
        public async Task<List<MainContractInfo>> GetMainContractsAsync()
        {
            return await Task.Run(() =>
            {
                var mainContracts = new List<MainContractInfo>();
                var productList = GetProductList();

                foreach (var mainContractSymbol in productList)
                {
                    try
                    {
                        string productCode = mainContractSymbol.Split('.')[1];
                        var continuousContracts = GMApi.FutGetContinuousContracts(mainContractSymbol, null, null);
                        string actualContractSymbol = null;
                        string lastTradeDate = null;

                        if (continuousContracts != null && continuousContracts.data != null && continuousContracts.data.Count > 0)
                        {
                            var latestMapping = continuousContracts.data.OrderByDescending(x => x.tradeDate).FirstOrDefault();
                            if (!string.IsNullOrEmpty(latestMapping.symbol))
                            {
                                actualContractSymbol = latestMapping.symbol;
                                lastTradeDate = latestMapping.tradeDate.ToString();
                            }
                        }

                        var contractInfoList = GMApi.FutGetContractInfo(productCode);
                        var contractInfo = contractInfoList?.data.FirstOrDefault();

                        if (string.IsNullOrEmpty(actualContractSymbol))
                        {
                            actualContractSymbol = $"{mainContractSymbol} (主力连续)";
                        }

                        var mainContractInfo = new MainContractInfo
                        {
                            ProductId = mainContractSymbol,
                            ProductName = GetProductName(mainContractSymbol),
                            MainSymbol = actualContractSymbol,
                            Exchange = mainContractSymbol.Split('.')[0],
                            ContractMonth = ExtractContractMonth(actualContractSymbol),
                            LastTradeDate = DateTime.TryParse(lastTradeDate, out DateTime deliveryDate) ? deliveryDate : DateTime.MinValue,
                            DeliveryMonth = contractInfo?.deliveryMonth ?? ""
                        };

                        mainContracts.Add(mainContractInfo);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"获取 {mainContractSymbol} 主力合约失败: {ex.Message}");
                        mainContracts.Add(new MainContractInfo
                        {
                            ProductId = mainContractSymbol,
                            ProductName = GetProductName(mainContractSymbol),
                            MainSymbol = $"获取失败: {ex.Message}",
                            Exchange = mainContractSymbol.Split('.')[0],
                            ContractMonth = "",
                            LastTradeDate = DateTime.MinValue,
                            DeliveryMonth = ""
                        });
                    }
                }

                return mainContracts;
            });
        }

        public async Task<List<MainContractInfo>> GetMainContractsAltAsync()
        {
            return await Task.Run(() =>
            {
                var mainContracts = new List<MainContractInfo>();
                var productList = GetProductList().Take(5).ToList();

                foreach (var product in productList)
                {
                    try
                    {
                        var result = GMApi.GetContinuousContracts(product);
                        if (result != null && result.data != null && result.data.Rows.Count > 0)
                        {
                            foreach (System.Data.DataRow row in result.data.Rows)
                            {
                                string symbol = row["symbol"]?.ToString() ?? "";
                                if (!string.IsNullOrEmpty(symbol))
                                {
                                    mainContracts.Add(new MainContractInfo
                                    {
                                        ProductId = product,
                                        ProductName = GetProductName(product),
                                        MainSymbol = symbol,
                                        Exchange = product.Split('.')[0],
                                        ContractMonth = symbol.Length >= 6 ? symbol.Substring(symbol.Length - 4) : "",
                                        LastTradeDate = DateTime.MinValue,
                                        DeliveryMonth = row["delivery_month"]?.ToString() ?? ""
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"备用方法获取 {product} 失败: {ex.Message}");
                    }
                }

                return mainContracts;
            });
        }

        private List<string> GetProductList()
        {
            return new List<string>
            {
                "SHFE.rb", "SHFE.cu", "SHFE.al", "SHFE.au", "SHFE.ag", "SHFE.ru",
                "DCE.m", "DCE.y", "DCE.a", "DCE.b", "DCE.c", "DCE.l", "DCE.v", "DCE.pp", "DCE.j", "DCE.jm", "DCE.i", "DCE.eg",
                "CZCE.SR", "CZCE.TA", "CZCE.MA", "CZCE.CF", "CZCE.RM", "CZCE.OI", "CZCE.ZC", "CZCE.AP",
                "CFFEX.IF", "CFFEX.IH", "CFFEX.IC", "CFFEX.IM", "CFFEX.T", "CFFEX.TF"
            };
        }

        private string GetProductName(string productId)
        {
            var productNames = new Dictionary<string, string>
            {
                { "SHFE.rb", "螺纹钢" }, { "SHFE.cu", "铜" }, { "SHFE.al", "铝" }, { "SHFE.au", "黄金" }, { "SHFE.ag", "白银" }, { "SHFE.ru", "天然橡胶" },
                { "DCE.m", "豆粕" }, { "DCE.y", "豆油" }, { "DCE.a", "黄大豆1号" }, { "DCE.b", "黄大豆2号" }, { "DCE.c", "玉米" },
                { "DCE.l", "聚乙烯" }, { "DCE.v", "聚氯乙烯" }, { "DCE.pp", "聚丙烯" }, { "DCE.j", "焦炭" }, { "DCE.jm", "焦煤" }, { "DCE.i", "铁矿石" }, { "DCE.eg", "乙二醇" },
                { "CZCE.SR", "白糖" }, { "CZCE.TA", "PTA" }, { "CZCE.MA", "甲醇" }, { "CZCE.CF", "棉花" }, { "CZCE.RM", "菜籽粕" }, { "CZCE.OI", "菜籽油" }, { "CZCE.ZC", "动力煤" }, { "CZCE.AP", "苹果" },
                { "CFFEX.IF", "沪深300股指期货" }, { "CFFEX.IH", "上证50股指期货" }, { "CFFEX.IC", "中证500股指期货" }, { "CFFEX.IM", "中证1000股指期货" }, { "CFFEX.T", "10年期国债期货" }, { "CFFEX.TF", "5年期国债期货" }
            };
            return productNames.TryGetValue(productId, out string name) ? name : productId;
        }
        private string ExtractContractMonth(string symbol)
        {
            if (string.IsNullOrEmpty(symbol)) return "";
            var match = System.Text.RegularExpressions.Regex.Match(symbol, @"(\d{4,6})$");
            return match.Success ? match.Groups[1].Value : "";
        }
    }
}