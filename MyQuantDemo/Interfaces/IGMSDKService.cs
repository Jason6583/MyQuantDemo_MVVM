using MyQuantDemo.Models;

namespace MyQuantDemo.Interfaces
{
    public interface IGMSDKService
    {
        bool IsInitialized { get; }
        string LastError { get; }

        Task<bool> InitializeAsync(string token);
        Task<List<BarDisplayModel>> QueryHistoryDataAsync(string symbol, string frequency, string startDate, string endDate);
        Task<Dictionary<string, List<BarDisplayModel>>> QueryMultipleHistoryDataAsync(List<string> symbols, string frequency, string startDate, string endDate);

        // 主力合约相关方法
        Task<List<MainContractInfo>> GetMainContractsAsync();
        Task<List<MainContractInfo>> GetMainContractsBatchAsync();
        Task<List<MainContractInfo>> GetSubMainContractsAsync();
        Task<Dictionary<DateTime, string>> GetContinuousContractMappingAsync(string csymbol, string startDate = null, string endDate = null);
        Task<Dictionary<string, string>> GetMonthContinuousContractsAsync(string csymbol);
    }
}