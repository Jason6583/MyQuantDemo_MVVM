using MyQuantDemo.Models;

namespace MyQuantDemo.Interfaces
{
    public interface IGMSDKService
    {
        bool IsInitialized { get; }
        string LastError { get; }

        Task<List<MainContractInfo>> GetMainContractsAltAsync();
        Task<List<MainContractInfo>> GetMainContractsAsync();
        Task<bool> InitializeAsync(string token);
        Task<List<BarDisplayModel>> QueryHistoryDataAsync(string symbol, string frequency, string startDate, string endDate);
        Task<Dictionary<string, List<BarDisplayModel>>> QueryMultipleHistoryDataAsync(List<string> symbols, string frequency, string startDate, string endDate);
    }
}