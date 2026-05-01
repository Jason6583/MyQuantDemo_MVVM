using DynamicData.Binding;
using System.Windows.Input;
using MyQuantDemo.Interfaces;
using MyQuantDemo.Infrastructure;
using System.Collections.ObjectModel;

namespace MyQuantDemo.ViewModels
{
    public class DbQueryDialogViewModel : AbstractNotifyPropertyChanged
    {
        private readonly IDatabaseService _databaseService;
        private readonly IExportService _exportService;
        private string _sqlQuery = "-- 输入您的SQL查询语句\nSELECT * FROM history_data LIMIT 10;";
        private string _resultText = "共 0 条记录";
        private bool _isBusy;
        private ObservableCollection<dynamic> _queryResults;
        public DbQueryDialogViewModel(IDatabaseService databaseService, IExportService exportService)
        {
            _databaseService = databaseService;
            _exportService = exportService;
            QueryResults = new ObservableCollection<dynamic>();
            InitializeCommands();
        }
        public string SqlQuery
        {
            get => _sqlQuery;
            set => this.SetAndRaise(ref _sqlQuery, value);
        }
        public string ResultText
        {
            get => _resultText;
            set => this.SetAndRaise(ref _resultText, value);
        }
        public bool IsBusy
        {
            get => _isBusy;
            set => this.SetAndRaise(ref _isBusy, value);
        }
        public ObservableCollection<dynamic> QueryResults
        {
            get => _queryResults;
            set => this.SetAndRaise(ref _queryResults, value);
        }
        public ICommand ExecuteQueryCommand { get; private set; }
        public ICommand ClearQueryCommand { get; private set; }
        public ICommand ExportResultsCommand { get; private set; }
        public ICommand LoadExample1Command { get; private set; }
        public ICommand LoadExample2Command { get; private set; }
        public ICommand LoadExample3Command { get; private set; }
        private void InitializeCommands()
        {
            ExecuteQueryCommand = new RelayCommand(async () => await ExecuteQueryAsync(), () => !IsBusy);
            ClearQueryCommand = new RelayCommand(() => ClearQuery());
            ExportResultsCommand = new RelayCommand(async () => await ExportResultsAsync(), () => QueryResults != null && QueryResults.Count > 0);
            LoadExample1Command = new RelayCommand(() => LoadExample1());
            LoadExample2Command = new RelayCommand(() => LoadExample2());
            LoadExample3Command = new RelayCommand(() => LoadExample3());
        }
        private async Task ExecuteQueryAsync()
        {
            if (string.IsNullOrWhiteSpace(SqlQuery))
            {
                ResultText = "请输入SQL查询语句！";
                return;
            }

            IsBusy = true;
            try
            {
                var results = await _databaseService.ExecuteQueryAsync(SqlQuery);
                QueryResults.Clear();

                if (results != null)
                {
                    foreach (var result in results)
                    {
                        QueryResults.Add(result);
                    }
                    ResultText = $"共 {QueryResults.Count} 条记录";
                }
                else
                {
                    ResultText = "查询未返回任何结果";
                }
            }
            catch (Exception ex)
            {
                ResultText = $"查询失败：{ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ClearQuery()
        {
            SqlQuery = "";
            QueryResults.Clear();
            ResultText = "共 0 条记录";
        }
        private async Task ExportResultsAsync()
        {
            try
            {
                string fileName = $"QueryResult_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                await _exportService.ExportToCsvAsync(QueryResults, fileName);
                ResultText += $"\n✅ 导出成功：{fileName}";
            }
            catch (Exception ex)
            {
                ResultText += $"\n❌ 导出失败：{ex.Message}";
            }
        }
        private void LoadExample1()
        {
            SqlQuery = @"-- 查询所有合约及其数据量
SELECT 
    symbol,
    COUNT(*) as records_count,
    MIN(trade_date) as earliest_date,
    MAX(trade_date) as latest_date
FROM history_data
GROUP BY symbol
ORDER BY records_count DESC;";
        }
        private void LoadExample2()
        {
            SqlQuery = @"-- 查询最近10条数据
SELECT trade_date, symbol, open, high, low, close, volume
FROM history_data 
ORDER BY trade_date DESC 
LIMIT 10;";
        }
        private void LoadExample3()
        {
            SqlQuery = @"-- 查询主力合约信息
SELECT product_id, product_name, main_symbol, exchange
FROM main_contracts
WHERE main_symbol NOT LIKE '%失败%';";
        }
    }
}