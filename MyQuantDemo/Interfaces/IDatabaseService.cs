using MyQuantDemo.Models;

namespace MyQuantDemo.Interfaces
{
    public interface IDatabaseService
    {
        Task<bool> InitializeAsync(string databasePath);
        Task<int> SaveHistoryDataAsync(List<BarDisplayModel> data);
        Task<List<BarDisplayModel>> LoadHistoryDataAsync(string symbol);
        Task<int> DeleteHistoryDataAsync(string symbol);
        Task<int> SaveMainContractsAsync(List<MainContractInfo> contracts);
        Task<List<MainContractInfo>> LoadMainContractsAsync();
        Task<dynamic> ExecuteQueryAsync(string sql);
        Task<DatabaseStats> GetStatisticsAsync();
        bool IsInitialized { get; }
    }
}
