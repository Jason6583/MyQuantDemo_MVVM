using System.Windows;
using MyQuantDemo.Models;
using DynamicData.Binding;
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
        //
        private int _jumpToPage = 1;
        public int JumpToPage
        {
            get => _jumpToPage;
            set => this.SetAndRaise(ref _jumpToPage, value);
        }
        public string PageStatsInfo => TotalCount > 0 ?
            $"当前显示第 {(CurrentPage - 1) * PageSize + 1} - {Math.Min(CurrentPage * PageSize, TotalCount)} 条，共 {TotalCount} 条记录" :
            "暂无数据";
        // 添加跳转命令
        public RelayCommand JumpToPageCommand { get; private set; }
        //
        private string _token = "f017a400cd1dd6f37f2c310fca3eff4377285d75";
        private string _symbol = "SHFE.rb2605";
        private DateTime _startDate = new DateTime(2025, 12, 1);
        private DateTime _endDate = new DateTime(2026, 12, 31);
        private string _selectedFrequency = "900s";
        private int _pageSize = 100;
        private int _currentPage = 1;
        private int _totalCount = 0;
        private string _statusText = "⚪ 未初始化";
        private string _resultText = "请先初始化SDK...";
        private string _dbStatusText = "⚪ DuckDB未连接";
        private bool _isSdkInitialized;
        private bool _isDbInitialized;
        private bool _isBusy;
        private ObservableCollection<BarDisplayModel> _historyData;
        private ObservableCollection<MainContractInfo> _mainContracts;
        private ObservableCollection<string> _previewItems;
        private List<FrequencyModel> _frequencies;
        public MainWindowViewModel(IGMSDKService gmsdkService, IDatabaseService databaseService, IExportService exportService)
        {
            _gmsdkService = gmsdkService;
            _databaseService = databaseService;
            _exportService = exportService;
            InitializeCommands();
            InitializeCollections();
            Frequencies = FrequencyModel.GetFrequencies();
        }
        // 属性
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
        public string SelectedFrequency
        {
            get => _selectedFrequency;
            set => this.SetAndRaise(ref _selectedFrequency, value);
        }
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if(this._pageSize!= value)
                {
                    this._pageSize = value;
                    CurrentPage = 1;
                    RefreshPageCommand?.RaiseCanExecuteChanged();
                    this.OnPropertyChanged();
                }
            }
        }
        public int CurrentPage
        {
            get => _currentPage;
            set => this.SetAndRaise(ref _currentPage, value);
        }
        public int TotalCount
        {
            get => _totalCount;
            set
            {
                if(this._totalCount!=value)
                {
                    this._totalCount = value;
                    this.OnPropertyChanged(nameof(PageInfo));
                    this.OnPropertyChanged(nameof(TotalPages));
                }
            }
        }
        public int TotalPages => TotalCount > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 1;
        public string PageInfo => TotalCount > 0 ? $"第 {CurrentPage} / {TotalPages} 页 (共 {TotalCount} 条)" : "暂无数据";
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
                if (this._isSdkInitialized != value)
                {
                    this.SetAndRaise(ref _isSdkInitialized, value);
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
                if (this._isDbInitialized != value)
                {
                    this.SetAndRaise(ref _isDbInitialized, value);
                    SaveToDatabaseCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    DeleteByDateRangeCommand?.RaiseCanExecuteChanged();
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
                    InitializeSdkCommand?.RaiseCanExecuteChanged();
                    QueryHistoryCommand?.RaiseCanExecuteChanged();
                    InitializeDatabaseCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    DeleteByDateRangeCommand?.RaiseCanExecuteChanged();
                    GetMainContractsCommand?.RaiseCanExecuteChanged();
                    GetMainContractsAltCommand?.RaiseCanExecuteChanged();
                    LoadMainContractsFromDbCommand?.RaiseCanExecuteChanged();
                    RefreshDbStatsCommand?.RaiseCanExecuteChanged();
                    FirstPageCommand?.RaiseCanExecuteChanged();
                    PreviousPageCommand?.RaiseCanExecuteChanged();
                    NextPageCommand?.RaiseCanExecuteChanged();
                    LastPageCommand?.RaiseCanExecuteChanged();
                    RefreshPageCommand?.RaiseCanExecuteChanged();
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
        public List<FrequencyModel> Frequencies
        {
            get => _frequencies;
            set => this.SetAndRaise(ref _frequencies, value);
        }
        // 命令
        public RelayCommand InitializeSdkCommand { get; private set; }
        public RelayCommand QueryHistoryCommand { get; private set; }
        public RelayCommand ExportToCsvCommand { get; private set; }
        public RelayCommand InitializeDatabaseCommand { get; private set; }
        public RelayCommand SaveToDatabaseCommand { get; private set; }
        public RelayCommand LoadFromDatabaseCommand { get; private set; }
        public RelayCommand DeleteHistoryDataCommand { get; private set; }
        public RelayCommand DeleteByDateRangeCommand { get; private set; }
        public RelayCommand GetMainContractsCommand { get; private set; }
        public RelayCommand GetMainContractsAltCommand { get; private set; }
        public RelayCommand ExportMainContractsCommand { get; private set; }
        public RelayCommand SaveMainContractsToDbCommand { get; private set; }
        public RelayCommand LoadMainContractsFromDbCommand { get; private set; }
        public RelayCommand RefreshDbStatsCommand { get; private set; }

        // 分页命令
        public RelayCommand FirstPageCommand { get; private set; }
        public RelayCommand PreviousPageCommand { get; private set; }
        public RelayCommand NextPageCommand { get; private set; }
        public RelayCommand LastPageCommand { get; private set; }
        public RelayCommand RefreshPageCommand { get; private set; }
        private void InitializeCommands()
        {
            InitializeSdkCommand = new RelayCommand(async () => await InitializeSdkAsync(), () => !IsBusy);
            QueryHistoryCommand = new RelayCommand(async () => await QueryHistoryAsync(), () => IsSdkInitialized && !IsBusy);
            ExportToCsvCommand = new RelayCommand(() => ExportToCsv(), () => HistoryData != null && HistoryData.Any());
            InitializeDatabaseCommand = new RelayCommand(async () => await InitializeDatabaseAsync(), () => !IsDbInitialized && !IsBusy);
            SaveToDatabaseCommand = new RelayCommand(async () => await SaveToDatabaseAsync(), () => IsDbInitialized && HistoryData != null && HistoryData.Any());
            LoadFromDatabaseCommand = new RelayCommand(async () => await LoadFromDatabasePagedAsync(), () => IsDbInitialized && !IsBusy);
            DeleteHistoryDataCommand = new RelayCommand(async () => await DeleteHistoryDataAsync(), () => IsDbInitialized && !IsBusy);
            DeleteByDateRangeCommand = new RelayCommand(async () => await DeleteByDateRangeAsync(), () => IsDbInitialized && !IsBusy);
            GetMainContractsCommand = new RelayCommand(async () => await GetMainContractsAsync(), () => IsSdkInitialized && !IsBusy);
            GetMainContractsAltCommand = new RelayCommand(async () => await GetMainContractsAltAsync(), () => IsSdkInitialized && !IsBusy);
            ExportMainContractsCommand = new RelayCommand(() => ExportMainContracts(), () => MainContracts != null && MainContracts.Any());
            SaveMainContractsToDbCommand = new RelayCommand(async () => await SaveMainContractsToDbAsync(), () => IsDbInitialized && MainContracts != null && MainContracts.Any());
            LoadMainContractsFromDbCommand = new RelayCommand(async () => await LoadMainContractsFromDbAsync(), () => IsDbInitialized && !IsBusy);
            RefreshDbStatsCommand = new RelayCommand(async () => await RefreshDbStatsAsync(), () => IsDbInitialized && !IsBusy);
            // 分页命令
            FirstPageCommand = new RelayCommand(() => GoToPage(1), () => !IsBusy && TotalCount > 0 && CurrentPage > 1);
            PreviousPageCommand = new RelayCommand(() => GoToPage(CurrentPage - 1), () => !IsBusy && TotalCount > 0 && CurrentPage > 1);
            NextPageCommand = new RelayCommand(() => GoToPage(CurrentPage + 1), () => !IsBusy && TotalCount > 0 && CurrentPage < TotalPages);
            LastPageCommand = new RelayCommand(() => GoToPage(TotalPages), () => !IsBusy && TotalCount > 0 && CurrentPage < TotalPages);
            RefreshPageCommand = new RelayCommand(async () => await LoadFromDatabasePagedAsync(), () => !IsBusy && IsDbInitialized);
            // 跳转命令
            JumpToPageCommand = new RelayCommand(() => GoToPage(JumpToPage), () => !IsBusy && TotalCount > 0 && JumpToPage >= 1 && JumpToPage <= TotalPages);
            // 修改刷新页面命令
            RefreshPageCommand = new RelayCommand(async () =>
            {
                if (IsDbInitialized)
                {
                    await LoadFromDatabasePagedAsync();
                }
                else if (HistoryData != null && HistoryData.Any())
                {
                    // 如果是从API查询的数据，重新计算分页
                    TotalCount = HistoryData.Count;
                    UpdatePreviewItemsByPage();
                    ResultText = $"✅ 数据刷新成功！当前第 {CurrentPage}/{TotalPages} 页";
                }
            }, () => !IsBusy);
        }
        //-----------------------------------------------
        private async Task QueryHistoryAsync()
        {
            if (string.IsNullOrEmpty(Symbol))
            {
                ResultText = "❌ 请输入合约代码！\n格式：交易所.合约代码，如SHFE.rb2501";
                return;
            }
            if (string.IsNullOrEmpty(SelectedFrequency))
            {
                ResultText = "❌ 请选择K线周期！";
                return;
            }
            IsBusy = true;
            try
            {
                ResultText = $"⏳ 正在查询 {SelectedFrequency} 周期数据，请稍候...";
                PreviewItems.Clear();
                var frequencyDisplay = Frequencies.FirstOrDefault(f => f.Value == SelectedFrequency)?.DisplayName ?? SelectedFrequency;
                var data = await _gmsdkService.QueryHistoryDataAsync(
                    Symbol,
                    SelectedFrequency,
                    StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndDate.ToString("yyyy-MM-dd HH:mm:ss")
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
                // 更新分页信息
                TotalCount = data.Count;
                CurrentPage = 1;
                JumpToPage = 1;
                // 根据当前页更新预览数据
                UpdatePreviewItemsByPage();
                var avgClose = data.Average(x => x.Close);
                var avgPosition = data.Average(x => x.Position);
                var totalVolume = data.Sum(x => x.Volume);
                ResultText = $"✅ 数据查询成功！\n\n📊 查询统计：\n• 合约代码：{Symbol}\n• K线周期：{frequencyDisplay}\n• 数据范围：{StartDate:yyyy-MM-dd HH:mm:ss} 至 {EndDate:yyyy-MM-dd HH:mm:ss}\n• 总数据量：{data.Count} 条记录\n\n📈 数据统计：\n• 平均收盘价：{avgClose:N2}\n• 平均持仓量：{avgPosition:N0}\n• 总成交量：{totalVolume:N0}\n• 最新收盘价：{data.Last().Close:N2}";
            }
            finally
            {
                IsBusy = false;
            }
        }
        private void UpdatePreviewItemsByPage()
        {
            if (HistoryData == null || !HistoryData.Any())
            {
                PreviewItems.Clear();
                return;
            }
            PreviewItems.Clear();
            var skip = (CurrentPage - 1) * PageSize;
            var previewData = HistoryData.Skip(skip).Take(PageSize);
            foreach (var item in previewData)
            {
                PreviewItems.Add($"{item.TradeDate:yyyy-MM-dd HH:mm:ss} | 开盘:{item.Open:N2} | 最高:{item.High:N2} | 最低:{item.Low:N2} | 收盘:{item.Close:N2} | 持仓量:{item.Position:N0}");
            }
        }
        private void UpdatePreview()
        {
            UpdatePreviewItemsByPage();
        }
        // 修改 GoToPage 方法
        private void GoToPage(int page)
        {
            if (page < 1) page = 1;
            if (page > TotalPages) page = TotalPages;
            if (page == CurrentPage) return;
            CurrentPage = page;
            JumpToPage = page;
            if (IsDbInitialized)
            {
                // 从数据库加载
                _ = LoadFromDatabasePagedAsync();
            }
            else if (HistoryData != null && HistoryData.Any())
            {
                // 从API查询的数据，更新预览
                UpdatePreviewItemsByPage();
                ResultText = $"✅ 已跳转到第 {CurrentPage}/{TotalPages} 页，显示 {PreviewItems.Count} 条记录";
            }
        }
        private async Task LoadFromDatabasePagedAsync()
        {
            if (string.IsNullOrEmpty(Symbol))
            {
                ResultText = "⚠️ 请先输入合约代码！";
                return;
            }
            IsBusy = true;
            try
            {
                var result = await _databaseService.LoadHistoryDataPagedAsync(
                    Symbol,
                    CurrentPage,
                    PageSize,
                    SelectedFrequency
                );
                TotalCount = result.TotalCount;
                HistoryData.Clear();
                foreach (var item in result.Data)
                {
                    HistoryData.Add(item);
                }
                UpdatePreviewItemsByPage();
                if (TotalCount == 0)
                {
                    ResultText = $"⚠️ 未找到合约 {Symbol} 的历史数据" +
                        (string.IsNullOrEmpty(SelectedFrequency) ? "" : $" (周期: {SelectedFrequency})");
                }
                else
                {
                    ResultText = $"✅ 从数据库加载成功！\n当前第 {CurrentPage}/{TotalPages} 页，显示 {PreviewItems.Count} 条记录，共 {TotalCount} 条记录";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        //----------------------------------------------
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
        private async void ExportToCsv()
        {
            try
            {
                string fileName = $"HistoryData_{Symbol}_{SelectedFrequency}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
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
                // 确保每条数据都有频率信息
                foreach (var item in HistoryData)
                {
                    if (string.IsNullOrEmpty(item.Frequency))
                    {
                        item.Frequency = SelectedFrequency;
                    }
                }

                int count = await _databaseService.SaveHistoryDataAsync(HistoryData.ToList());
                ResultText = $"✅ 数据保存成功！\n共保存 {count} 条记录";
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task DeleteHistoryDataAsync()
        {
            if (MessageBox.Show($"确定要删除合约 {Symbol} 的所有历史数据吗？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            IsBusy = true;
            try
            {
                int deletedCount = await _databaseService.DeleteHistoryDataAsync(Symbol, SelectedFrequency);
                ResultText = $"✅ 删除成功！\n已删除 {deletedCount} 条记录";
                HistoryData.Clear();
                PreviewItems.Clear();
                TotalCount = 0;
                CurrentPage = 1;
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task DeleteByDateRangeAsync()
        {
            //var dialog = new InputDialog("删除数据", "请输入开始日期和结束日期 (格式: yyyy-MM-dd,yyyy-MM-dd)");
            //// 简化的日期范围删除 - 实际应根据需求实现对话框
            if (MessageBox.Show($"确定要删除合约 {Symbol} 在 {StartDate:yyyy-MM-dd} 至 {EndDate:yyyy-MM-dd} 范围内的数据吗？",
                "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            IsBusy = true;
            try
            {
                int deletedCount = await _databaseService.DeleteHistoryDataByDateRangeAsync(Symbol, StartDate, EndDate, SelectedFrequency);
                ResultText = $"✅ 按日期范围删除成功！\n已删除 {deletedCount} 条记录";
                await LoadFromDatabasePagedAsync();
            }
            finally
            {
                IsBusy = false;
            }
        }

        //private void GoToPage(int page)
        //{
        //    if (page < 1 || page > TotalPages || page == CurrentPage) return;
        //    CurrentPage = page;
        //    _ = LoadFromDatabasePagedAsync();
        //}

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
                ResultText = $"📊 数据库统计：\n• 历史数据：{stats.TotalRecords} 条记录，{stats.TotalSymbols} 个合约，{stats.TotalFrequencies} 种周期\n• 主力合约：{stats.TotalContracts} 个品种";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}