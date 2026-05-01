// Interfaces/IDatabaseService.cs (更新)
using MyQuantDemo.Models;

namespace MyQuantDemo.Interfaces
{
    public interface IDatabaseService
    {
        bool IsInitialized { get; }
        Task<bool> InitializeAsync(string databasePath);

        // 历史数据 CRUD 操作
        Task<int> SaveHistoryDataAsync(List<BarDisplayModel> data);
        Task<List<BarDisplayModel>> LoadHistoryDataAsync(string symbol, string frequency = null);
        Task<PagedResult<BarDisplayModel>> LoadHistoryDataPagedAsync(string symbol, int pageNumber, int pageSize, string frequency = null);
        Task<int> DeleteHistoryDataAsync(string symbol, string frequency = null);
        Task<int> DeleteHistoryDataByDateRangeAsync(string symbol, DateTime startDate, DateTime endDate, string frequency = null);
        Task<int> UpdateHistoryDataAsync(BarDisplayModel data);
        Task<bool> HistoryDataExistsAsync(string symbol, DateTime tradeDate, string frequency = null);
        Task<List<string>> GetAvailableSymbolsAsync();
        Task<List<string>> GetAvailableFrequenciesAsync(string symbol = null);

        // 主力合约操作
        Task<int> SaveMainContractsAsync(List<MainContractInfo> contracts);
        Task<List<MainContractInfo>> LoadMainContractsAsync();
        Task<int> DeleteMainContractAsync(string productId);

        // 统计和查询
        Task<DatabaseStats> GetStatisticsAsync();
        Task<dynamic> ExecuteQueryAsync(string sql);
    }
}