using MyQuantDemo.Models;

namespace MyQuantDemo.Interfaces
{
    public interface IGMSDKService
    {
        Task<bool> InitializeAsync(string token);
        Task<List<BarDisplayModel>> QueryHistoryDataAsync(string symbol, string startDate, string endDate);
        Task<List<MainContractInfo>> GetMainContractsAsync();
        Task<List<MainContractInfo>> GetMainContractsAltAsync();
        bool IsInitialized { get; }
        string LastError { get; }
    }
}
