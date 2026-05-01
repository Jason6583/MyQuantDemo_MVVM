using MyQuantDemo.Models;
using DynamicData.Binding;
using System.Windows.Input;
using MyQuantDemo.Interfaces;
using MyQuantDemo.Infrastructure;
using System.Collections.ObjectModel;

namespace MyQuantDemo.ViewModels
{
    public class MainWindowViewModel : AbstractNotifyPropertyChanged
    {
        private readonly IGMSDKService _gmsdkService;
        private readonly IDatabaseService _databaseService;
        private readonly IExportService _exportService;
        private string _token = "f017a400cd1dd6f37f2c310fca3eff4377285d75";
        private string _symbol = "SHFE.rb2605";
        private DateTime _startDate = new DateTime(2025, 12, 1);
        private DateTime _endDate = new DateTime(2026, 12, 31);
        private int _previewLimit = 10;
        private string _statusText = "⚪ 未初始化";
        private string _resultText = "请先初始化SDK...";
        private string _dbStatusText = "⚪ DuckDB未连接";
        private bool _isSdkInitialized;
        private bool _isDbInitialized;
        private bool _isBusy;
        private ObservableCollection<BarDisplayModel> _historyData;
        private ObservableCollection<MainContractInfo> _mainContracts;
        private ObservableCollection<string> _previewItems;
        public MainWindowViewModel(IGMSDKService gmsdkService, IDatabaseService databaseService, IExportService exportService)
        {
            _gmsdkService = gmsdkService;
            _databaseService = databaseService;
            _exportService = exportService;
            InitializeCommands();
            InitializeCollections();
        }
        public string Token
        {
            get => _token;
            set => this.SetAndRaise(ref _token, value);
        }
        public string Symbol
        {
            get => _symbol;
            set => this.SetAndRaise(ref _symbol, value);
        }
        public DateTime StartDate
        {
            get => _startDate;
            set => this.SetAndRaise(ref _startDate, value);
        }
        public DateTime EndDate
        {
            get => _endDate;
            set => this.SetAndRaise(ref _endDate, value);
        }
        public int PreviewLimit
        {
            get => _previewLimit;
            set => this.SetAndRaise(ref _previewLimit, value);
        }
        public string StatusText
        {
            get => _statusText;
            set => this.SetAndRaise(ref _statusText, value);
        }
        public string ResultText
        {
            get => _resultText;
            set => this.SetAndRaise(ref _resultText, value);
        }
        public string DbStatusText
        {
            get => _dbStatusText;
            set => this.SetAndRaise(ref _dbStatusText, value);
        }
        public bool IsSdkInitialized
        {
            get => _isSdkInitialized;
            set
            {
                if(this._isSdkInitialized != value)
                {
                    this.SetAndRaise(ref _isSdkInitialized, value);
                    // 通知相关命令重新评估可用性
                    QueryHistoryCommand?.RaiseCanExecuteChanged();
                    GetMainContractsCommand?.RaiseCanExecuteChanged();
                    GetMainContractsAltCommand?.RaiseCanExecuteChanged();
                }
            }
        }
        public bool IsDbInitialized
        {
            get => _isDbInitialized;
            set
            {
                if(this._isDbInitialized != value)
                {
                    this.SetAndRaise(ref _isDbInitialized, value);
                    // 通知相关命令重新评估可用性
                    SaveToDatabaseCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    LoadMainContractsFromDbCommand?.RaiseCanExecuteChanged();
                    RefreshDbStatsCommand?.RaiseCanExecuteChanged();
                }
            }
        }
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (this._isBusy != value)
                {
                    this.SetAndRaise(ref _isBusy, value);
                    // 所有依赖 IsBusy 的命令都需要重新评估
                    InitializeSdkCommand?.RaiseCanExecuteChanged();
                    QueryHistoryCommand?.RaiseCanExecuteChanged();
                    InitializeDatabaseCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    GetMainContractsCommand?.RaiseCanExecuteChanged();
                    GetMainContractsAltCommand?.RaiseCanExecuteChanged();
                    LoadMainContractsFromDbCommand?.RaiseCanExecuteChanged();
                    RefreshDbStatsCommand?.RaiseCanExecuteChanged();
                }
            }
        }
        public ObservableCollection<BarDisplayModel> HistoryData
        {
            get => _historyData;
            set => this.SetAndRaise(ref _historyData, value);
        }
        public ObservableCollection<MainContractInfo> MainContracts
        {
            get => _mainContracts;
            set => this.SetAndRaise(ref _mainContracts, value);
        }
        public ObservableCollection<string> PreviewItems
        {
            get => _previewItems;
            set => this.SetAndRaise(ref _previewItems, value);
        }
        public RelayCommand InitializeSdkCommand { get; private set; }
        public RelayCommand QueryHistoryCommand { get; private set; }
        public RelayCommand ExportToCsvCommand { get; private set; }
        public RelayCommand InitializeDatabaseCommand { get; private set; }
        public RelayCommand SaveToDatabaseCommand { get; private set; }
        public RelayCommand LoadFromDatabaseCommand { get; private set; }
        public RelayCommand DeleteHistoryDataCommand { get; private set; }
        public RelayCommand GetMainContractsCommand { get; private set; }
        public RelayCommand GetMainContractsAltCommand { get; private set; }
        public RelayCommand ExportMainContractsCommand { get; private set; }
        public RelayCommand SaveMainContractsToDbCommand { get; private set; }
        public RelayCommand LoadMainContractsFromDbCommand { get; private set; }
        public RelayCommand RefreshDbStatsCommand { get; private set; }
        private void InitializeCommands()
        {
            InitializeSdkCommand = new RelayCommand(async () => await InitializeSdkAsync(), () => !IsBusy);
            QueryHistoryCommand = new RelayCommand(async () => await QueryHistoryAsync(), () => IsSdkInitialized && !IsBusy);
            ExportToCsvCommand = new RelayCommand(() => ExportToCsv(), () => HistoryData != null && HistoryData.Any());
            InitializeDatabaseCommand = new RelayCommand(async () => await InitializeDatabaseAsync(), () => !IsDbInitialized && !IsBusy);
            SaveToDatabaseCommand = new RelayCommand(async () => await SaveToDatabaseAsync(), () => IsDbInitialized && HistoryData != null && HistoryData.Any());
            LoadFromDatabaseCommand = new RelayCommand(async () => await LoadFromDatabaseAsync(), () => IsDbInitialized && !IsBusy);
            DeleteHistoryDataCommand = new RelayCommand(async () => await DeleteHistoryDataAsync(), () => IsDbInitialized && !IsBusy);
            GetMainContractsCommand = new RelayCommand(async () => await GetMainContractsAsync(), () => IsSdkInitialized && !IsBusy);
            GetMainContractsAltCommand = new RelayCommand(async () => await GetMainContractsAltAsync(), () => IsSdkInitialized && !IsBusy);
            ExportMainContractsCommand = new RelayCommand(() => ExportMainContracts(), () => MainContracts != null && MainContracts.Any());
            SaveMainContractsToDbCommand = new RelayCommand(async () => await SaveMainContractsToDbAsync(), () => IsDbInitialized && MainContracts != null && MainContracts.Any());
            LoadMainContractsFromDbCommand = new RelayCommand(async () => await LoadMainContractsFromDbAsync(), () => IsDbInitialized && !IsBusy);
            RefreshDbStatsCommand = new RelayCommand(async () => await RefreshDbStatsAsync(), () => IsDbInitialized && !IsBusy);
        }
        private void InitializeCollections()
        {
            HistoryData = new ObservableCollection<BarDisplayModel>();
            MainContracts = new ObservableCollection<MainContractInfo>();
            PreviewItems = new ObservableCollection<string>();
        }
        private async Task InitializeSdkAsync()
        {
            if (string.IsNullOrEmpty(Token))
            {
                ResultText = "❌ 请输入Token！";
                return;
            }
            IsBusy = true;
            try
            {
                bool success = await _gmsdkService.InitializeAsync(Token);
                if (success)
                {
                    IsSdkInitialized = true;
                    StatusText = "✅ SDK已初始化";
                    ResultText = "✅ SDK初始化成功！\n📌 现在可以查询期货历史数据\n💡 提示：请确保掘金终端已开启并登录";
                }
                else
                {
                    StatusText = "❌ 初始化失败";
                    ResultText = $"❌ SDK初始化失败\n错误信息：{_gmsdkService.LastError}";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task QueryHistoryAsync()
        {
            if (string.IsNullOrEmpty(Symbol))
            {
                ResultText = "❌ 请输入合约代码！\n格式：交易所.合约代码，如SHFE.rb2501";
                return;
            }
            IsBusy = true;
            try
            {
                ResultText = "⏳ 正在查询数据，请稍候...";
                PreviewItems.Clear();
                var data = await _gmsdkService.QueryHistoryDataAsync(
                    Symbol,
                    StartDate.ToString("yyyy-MM-dd"),
                    EndDate.ToString("yyyy-MM-dd")
                );
                if (data == null || !data.Any())
                {
                    ResultText = "⚠️ 未查询到数据\n\n请检查：\n• 合约代码是否正确\n• 日期范围是否在合约生命周期内\n• 该时间段是否有交易日";
                    return;
                }
                HistoryData.Clear();
                foreach (var item in data)
                {
                    HistoryData.Add(item);
                }
                foreach (var item in data.Take(PreviewLimit))
                {
                    PreviewItems.Add($"{item.TradeDate:yyyy-MM-dd} | 开盘:{item.Open:N2} | 最高:{item.High:N2} | 最低:{item.Low:N2} | 收盘:{item.Close:N2} | 持仓量:{item.Position:N0}");
                }
                var avgClose = data.Average(x => x.Close);
                var avgPosition = data.Average(x => x.Position);
                var totalVolume = data.Sum(x => x.Volume);
                ResultText = $"✅ 数据查询成功！\n\n📊 查询统计：\n• 合约代码：{Symbol}\n• 数据范围：{StartDate:yyyy-MM-dd} 至 {EndDate:yyyy-MM-dd}\n• 总数据量：{data.Count} 条记录\n\n📈 数据统计：\n• 平均收盘价：{avgClose:N2}\n• 平均持仓量：{avgPosition:N0}\n• 总成交量：{totalVolume:N0}\n• 最新收盘价：{data.Last().Close:N2}";
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async void ExportToCsv()
        {
            try
            {
                string fileName = $"HistoryData_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                await _exportService.ExportToCsvAsync(HistoryData.ToList(), fileName);
                ResultText += $"\n\n✅ 数据已导出到：{fileName}";
            }
            catch (Exception ex)
            {
                ResultText += $"\n\n❌ 导出失败：{ex.Message}";
            }
        }
        private async Task InitializeDatabaseAsync()
        {
            IsBusy = true;
            try
            {
                bool success = await _databaseService.InitializeAsync("quant_data.db");
                if (success)
                {
                    IsDbInitialized = true;
                    DbStatusText = "✅ DuckDB已连接";
                    ResultText += $"\n\n✅ DuckDB数据库初始化成功！\n数据库路径：{System.IO.Path.GetFullPath("quant_data.db")}";
                }
                else
                {
                    DbStatusText = "❌ DuckDB连接失败";
                    ResultText += "\n\n❌ DuckDB初始化失败";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SaveToDatabaseAsync()
        {
            IsBusy = true;
            try
            {
                int count = await _databaseService.SaveHistoryDataAsync(HistoryData.ToList());
                ResultText = $"✅ 数据保存成功！\n共保存 {count} 条记录";
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task LoadFromDatabaseAsync()
        {
            IsBusy = true;
            try
            {
                var data = await _databaseService.LoadHistoryDataAsync(Symbol);
                if (!data.Any())
                {
                    ResultText = $"⚠️ 未找到合约 {Symbol} 的历史数据";
                    return;
                }

                HistoryData.Clear();
                foreach (var item in data)
                {
                    HistoryData.Add(item);
                }

                ResultText = $"✅ 从数据库加载成功！\n共加载 {data.Count} 条记录";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteHistoryDataAsync()
        {
            IsBusy = true;
            try
            {
                int deletedCount = await _databaseService.DeleteHistoryDataAsync(Symbol);
                ResultText = $"✅ 删除成功！\n已删除 {deletedCount} 条记录";
                HistoryData.Clear();
                PreviewItems.Clear();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GetMainContractsAsync()
        {
            IsBusy = true;
            try
            {
                var contracts = await _gmsdkService.GetMainContractsAsync();
                MainContracts.Clear();
                foreach (var contract in contracts)
                {
                    MainContracts.Add(contract);
                }

                ResultText = $"✅ 主力合约列表获取完成！\n共获取 {contracts.Count} 个品种";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GetMainContractsAltAsync()
        {
            IsBusy = true;
            try
            {
                var contracts = await _gmsdkService.GetMainContractsAltAsync();
                MainContracts.Clear();
                foreach (var contract in contracts)
                {
                    MainContracts.Add(contract);
                }

                ResultText = $"✅ 备用方法获取完成！\n共获取 {contracts.Count} 个品种";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async void ExportMainContracts()
        {
            try
            {
                string fileName = $"MainContracts_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                await _exportService.ExportToCsvAsync(MainContracts.ToList(), fileName);
                ResultText += $"\n\n✅ 主力合约已导出到：{fileName}";
            }
            catch (Exception ex)
            {
                ResultText += $"\n\n❌ 导出失败：{ex.Message}";
            }
        }

        private async Task SaveMainContractsToDbAsync()
        {
            IsBusy = true;
            try
            {
                int count = await _databaseService.SaveMainContractsAsync(MainContracts.ToList());
                ResultText = $"✅ 主力合约保存成功！\n共保存 {count} 条记录";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadMainContractsFromDbAsync()
        {
            IsBusy = true;
            try
            {
                var contracts = await _databaseService.LoadMainContractsAsync();
                MainContracts.Clear();
                foreach (var contract in contracts)
                {
                    MainContracts.Add(contract);
                }

                ResultText = $"✅ 从数据库加载主力合约成功！\n共加载 {contracts.Count} 条记录";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshDbStatsAsync()
        {
            IsBusy = true;
            try
            {
                var stats = await _databaseService.GetStatisticsAsync();
                ResultText = $"📊 数据库统计：\n• 历史数据：{stats.TotalRecords} 条记录，{stats.TotalSymbols} 个合约\n• 主力合约：{stats.TotalContracts} 个品种";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}