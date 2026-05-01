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

        private int _jumpToPage = 1;
        public int JumpToPage
        {
            get => _jumpToPage;
            set => this.SetAndRaise(ref _jumpToPage, value);
        }

        public string PageStatsInfo => TotalCount > 0 ?
            $"当前显示第 {(CurrentPage - 1) * PageSize + 1} - {Math.Min(CurrentPage * PageSize, TotalCount)} 条，共 {TotalCount} 条记录" :
            "暂无数据";

        public RelayCommand JumpToPageCommand { get; private set; }

        private string _token = "f017a400cd1dd6f37f2c310fca3eff4377285d75";
        private string _symbol = "SHFE.rb2605";
        private DateTime _startDate = new DateTime(2025, 12, 1);
        private DateTime _endDate = new DateTime(2026, 12, 31);
        private string _selectedFrequency = "900s";
        private int _pageSize = 100;
        private int _currentPage = 1;
        private int _totalCount = 0;
        private string _statusText = "⚪ 未初始化";
        private string _resultText = "请先初始化系统...";
        private string _dbStatusText = "⚪ 系统未初始化";
        private bool _isSystemInitialized;
        private bool _isBusy;
        private ObservableCollection<BarDisplayModel> _historyData;
        private ObservableCollection<MainContractInfo> _mainContracts;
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
                if (this._pageSize != value)
                {
                    this._pageSize = value;
                    CurrentPage = 1;
                    this.OnPropertyChanged();

                    // 如果系统已初始化且有合约代码，重新加载数据
                    if (IsSystemInitialized && !string.IsNullOrEmpty(Symbol))
                    {
                        _ = LoadFromDatabasePagedAsync();
                    }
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
                if (this._totalCount != value)
                {
                    this._totalCount = value;
                    this.OnPropertyChanged(nameof(PageInfo));
                    this.OnPropertyChanged(nameof(TotalPages));
                    this.OnPropertyChanged(nameof(PageStatsInfo));
                    // 🔧 关键修复：TotalCount 变化后刷新所有分页命令
                    RefreshPaginationCommands();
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

        public bool IsSystemInitialized
        {
            get => _isSystemInitialized;
            set
            {
                if (this._isSystemInitialized != value)
                {
                    this.SetAndRaise(ref _isSystemInitialized, value);
                    QueryAndSaveCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    DeleteByDateRangeCommand?.RaiseCanExecuteChanged();
                    GetMainContractsCommand?.RaiseCanExecuteChanged();
                    GetMainContractsAltCommand?.RaiseCanExecuteChanged();
                    LoadMainContractsFromDbCommand?.RaiseCanExecuteChanged();
                    RefreshDbStatsCommand?.RaiseCanExecuteChanged();
                    SaveMainContractsToDbCommand?.RaiseCanExecuteChanged();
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
                    InitializeSystemCommand?.RaiseCanExecuteChanged();
                    QueryAndSaveCommand?.RaiseCanExecuteChanged();
                    LoadFromDatabaseCommand?.RaiseCanExecuteChanged();
                    DeleteHistoryDataCommand?.RaiseCanExecuteChanged();
                    DeleteByDateRangeCommand?.RaiseCanExecuteChanged();
                    GetMainContractsCommand?.RaiseCanExecuteChanged();
                    GetMainContractsAltCommand?.RaiseCanExecuteChanged();
                    LoadMainContractsFromDbCommand?.RaiseCanExecuteChanged();
                    RefreshDbStatsCommand?.RaiseCanExecuteChanged();
                    SaveMainContractsToDbCommand?.RaiseCanExecuteChanged();
                    FirstPageCommand?.RaiseCanExecuteChanged();
                    PreviousPageCommand?.RaiseCanExecuteChanged();
                    NextPageCommand?.RaiseCanExecuteChanged();
                    LastPageCommand?.RaiseCanExecuteChanged();
                    RefreshPageCommand?.RaiseCanExecuteChanged();
                    JumpToPageCommand?.RaiseCanExecuteChanged();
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

        public List<FrequencyModel> Frequencies
        {
            get => _frequencies;
            set => this.SetAndRaise(ref _frequencies, value);
        }

        // 命令
        public RelayCommand InitializeSystemCommand { get; private set; }
        public RelayCommand QueryAndSaveCommand { get; private set; }
        public RelayCommand ExportToCsvCommand { get; private set; }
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
            InitializeSystemCommand = new RelayCommand(async () => await InitializeSystemAsync(), () => !IsBusy);
            QueryAndSaveCommand = new RelayCommand(async () => await QueryAndSaveAsync(), () => IsSystemInitialized && !IsBusy);
            ExportToCsvCommand = new RelayCommand(() => ExportToCsv(), () => HistoryData != null && HistoryData.Any());
            LoadFromDatabaseCommand = new RelayCommand(async () => await LoadFromDatabasePagedAsync(), () => IsSystemInitialized && !IsBusy);
            DeleteHistoryDataCommand = new RelayCommand(async () => await DeleteHistoryDataAsync(), () => IsSystemInitialized && !IsBusy);
            DeleteByDateRangeCommand = new RelayCommand(async () => await DeleteByDateRangeAsync(), () => IsSystemInitialized && !IsBusy);
            GetMainContractsCommand = new RelayCommand(async () => await GetMainContractsAsync(), () => IsSystemInitialized && !IsBusy);
            GetMainContractsAltCommand = new RelayCommand(async () => await GetMainContractsAltAsync(), () => IsSystemInitialized && !IsBusy);
            ExportMainContractsCommand = new RelayCommand(() => ExportMainContracts(), () => MainContracts != null && MainContracts.Any());
            SaveMainContractsToDbCommand = new RelayCommand(async () => await SaveMainContractsToDbAsync(), () => IsSystemInitialized && MainContracts != null && MainContracts.Any());
            LoadMainContractsFromDbCommand = new RelayCommand(async () => await LoadMainContractsFromDbAsync(), () => IsSystemInitialized && !IsBusy);
            RefreshDbStatsCommand = new RelayCommand(async () => await RefreshDbStatsAsync(), () => IsSystemInitialized && !IsBusy);

            // 分页命令
            FirstPageCommand = new RelayCommand(() => GoToPage(1), () => !IsBusy && TotalCount > 0 && CurrentPage > 1);
            PreviousPageCommand = new RelayCommand(() => GoToPage(CurrentPage - 1), () => !IsBusy && TotalCount > 0 && CurrentPage > 1);
            NextPageCommand = new RelayCommand(() => GoToPage(CurrentPage + 1), () => !IsBusy && TotalCount > 0 && CurrentPage < TotalPages);
            LastPageCommand = new RelayCommand(() => GoToPage(TotalPages), () => !IsBusy && TotalCount > 0 && CurrentPage < TotalPages);
            RefreshPageCommand = new RelayCommand(async () => await RefreshCurrentPageAsync(), () => !IsBusy && IsSystemInitialized);
            JumpToPageCommand = new RelayCommand(() => GoToPage(JumpToPage), () => !IsBusy && TotalCount > 0 && JumpToPage >= 1 && JumpToPage <= TotalPages);
        }

        // 初始化系统 - 同时初始化SDK和DuckDB
        private async Task InitializeSystemAsync()
        {
            if (string.IsNullOrEmpty(Token))
            {
                ResultText = "❌ 请输入Token！";
                return;
            }

            IsBusy = true;
            ResultText = "⏳ 正在初始化系统，请稍候...";

            try
            {
                bool sdkSuccess = false;
                bool dbSuccess = false;
                string sdkError = string.Empty;
                string dbError = string.Empty;

                // 初始化SDK
                try
                {
                    sdkSuccess = await _gmsdkService.InitializeAsync(Token);
                    if (!sdkSuccess)
                    {
                        sdkError = _gmsdkService.LastError;
                    }
                }
                catch (Exception ex)
                {
                    sdkError = ex.Message;
                }

                // 初始化DuckDB
                try
                {
                    dbSuccess = await _databaseService.InitializeAsync("quant_data.db");
                    if (!dbSuccess)
                    {
                        dbError = "数据库初始化失败";
                    }
                }
                catch (Exception ex)
                {
                    dbError = ex.Message;
                }

                // 判断初始化结果
                if (sdkSuccess && dbSuccess)
                {
                    IsSystemInitialized = true;
                    StatusText = "✅ 系统已初始化";
                    DbStatusText = "✅ 系统已就绪";
                    ResultText = "✅ 系统初始化成功！\n\n📌 SDK和DuckDB均已就绪\n💡 现在可以查询期货历史数据并自动保存到数据库";
                }
                else if (sdkSuccess && !dbSuccess)
                {
                    StatusText = "⚠️ SDK已初始化";
                    DbStatusText = "❌ 数据库初始化失败";
                    ResultText = $"⚠️ 系统部分初始化成功\n\n✅ SDK初始化成功\n❌ DuckDB初始化失败：{dbError}\n\n部分功能可能不可用";
                }
                else if (!sdkSuccess && dbSuccess)
                {
                    StatusText = "❌ SDK初始化失败";
                    DbStatusText = "✅ 数据库已就绪";
                    ResultText = $"⚠️ 系统部分初始化成功\n\n✅ DuckDB初始化成功\n❌ SDK初始化失败：{sdkError}\n\n无法查询期货数据";
                }
                else
                {
                    StatusText = "❌ 系统初始化失败";
                    DbStatusText = "❌ 系统初始化失败";
                    ResultText = $"❌ 系统初始化失败\n\nSDK错误：{sdkError}\n数据库错误：{dbError}";
                }
            }
            catch (Exception ex)
            {
                StatusText = "❌ 初始化异常";
                DbStatusText = "❌ 初始化异常";
                ResultText = $"❌ 系统初始化异常：{ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // 查询数据并直接保存到数据库，然后从数据库分页加载
        private async Task QueryAndSaveAsync()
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
                var frequencyDisplay = Frequencies?.FirstOrDefault(f => f.Value == SelectedFrequency)?.DisplayName ?? SelectedFrequency;
                ResultText = $"⏳ 正在查询 {frequencyDisplay} 周期数据并保存到数据库，请稍候...";

                // 从API查询数据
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

                // 确保每条数据都有频率信息
                foreach (var item in data)
                {
                    if (string.IsNullOrEmpty(item.Frequency))
                    {
                        item.Frequency = SelectedFrequency;
                    }
                }

                // 保存到数据库
                int savedCount = await _databaseService.SaveHistoryDataAsync(data.ToList());

                // 🔧 修改：重置分页前先清除旧数据
                CurrentPage = 1;
                JumpToPage = 1;
                TotalCount = 0; // 先清零
                HistoryData?.Clear();

                // 从数据库加载第一页数据
                await LoadFromDatabasePagedAsync();

                // 计算统计数据
                var avgClose = data.Average(x => x.Close);
                var avgPosition = data.Average(x => x.Position);
                var totalVolume = data.Sum(x => x.Volume);

                ResultText = $"✅ 数据查询并保存成功！\n\n📊 查询统计：\n• 合约代码：{Symbol}\n• K线周期：{frequencyDisplay}\n• 数据范围：{StartDate:yyyy-MM-dd HH:mm:ss} 至 {EndDate:yyyy-MM-dd HH:mm:ss}\n• 总数据量：{data.Count} 条记录\n• 已保存到数据库：{savedCount} 条记录\n\n📈 数据统计：\n• 平均收盘价：{avgClose:N2}\n• 平均持仓量：{avgPosition:N0}\n• 总成交量：{totalVolume:N0}\n• 最新收盘价：{data.Last().Close:N2}";
            }
            catch (Exception ex)
            {
                ResultText = $"❌ 查询或保存失败：{ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
        // 从数据库分页加载数据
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

                // 确保 Collection 已初始化
                if (HistoryData == null)
                {
                    HistoryData = new ObservableCollection<BarDisplayModel>();
                }

                HistoryData.Clear();
                foreach (var item in result.Data)
                {
                    HistoryData.Add(item);
                }

                if (TotalCount == 0)
                {
                    ResultText = $"⚠️ 未找到合约 {Symbol} 的历史数据" +
                        (string.IsNullOrEmpty(SelectedFrequency) ? "" : $" (周期: {SelectedFrequency})");
                }
                else
                {
                    var frequencyDisplay = Frequencies?.FirstOrDefault(f => f.Value == SelectedFrequency)?.DisplayName ?? SelectedFrequency;
                    ResultText = $"✅ 从数据库加载成功！\n\n📊 合约：{Symbol}\n📈 周期：{frequencyDisplay}\n📄 当前第 {CurrentPage}/{TotalPages} 页\n📋 显示 {result.Data.Count} 条记录\n💾 共 {TotalCount} 条记录";
                }
            }
            catch (Exception ex)
            {
                ResultText = $"❌ 从数据库加载失败：{ex.Message}";
                TotalCount = 0;
                HistoryData?.Clear();
            }
            finally
            {
                IsBusy = false;
                // 🔧 使用 Dispatcher 延迟刷新命令状态
                // 确保 IsBusy 的变化已经传播完成
                Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                {
                    RefreshPaginationCommands();
                    // 额外触发属性变化通知
                    OnPropertyChanged(nameof(PageInfo));
                    OnPropertyChanged(nameof(TotalPages));
                    OnPropertyChanged(nameof(PageStatsInfo));
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
        }
        // 刷新当前页面
        private async Task RefreshCurrentPageAsync()
        {
            if (IsSystemInitialized)
            {
                await LoadFromDatabasePagedAsync();
            }
        }
        // 跳转页面
        private async void GoToPage(int page)
        {
            if (page < 1) page = 1;
            if (page > TotalPages) page = TotalPages;
            if (page == CurrentPage) return;
            CurrentPage = page;
            JumpToPage = page;
            // 刷新当前页面时禁用命令
            FirstPageCommand?.RaiseCanExecuteChanged();
            PreviousPageCommand?.RaiseCanExecuteChanged();
            NextPageCommand?.RaiseCanExecuteChanged();
            LastPageCommand?.RaiseCanExecuteChanged();
            await LoadFromDatabasePagedAsync();
        }
        private void InitializeCollections()
        {
            HistoryData = new ObservableCollection<BarDisplayModel>();
            MainContracts = new ObservableCollection<MainContractInfo>();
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

        private async Task DeleteHistoryDataAsync()
        {
            if (MessageBox.Show($"确定要删除合约 {Symbol} 的所有历史数据吗？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            IsBusy = true;
            try
            {
                int deletedCount = await _databaseService.DeleteHistoryDataAsync(Symbol, SelectedFrequency);
                ResultText = $"✅ 删除成功！\n已删除 {deletedCount} 条记录";
                HistoryData?.Clear();
                TotalCount = 0;
                CurrentPage = 1;
                // 🔧 删除后刷新命令状态
                RefreshPaginationCommands();
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task DeleteByDateRangeAsync()
        {
            if (MessageBox.Show($"确定要删除合约 {Symbol} 在 {StartDate:yyyy-MM-dd} 至 {EndDate:yyyy-MM-dd} 范围内的数据吗？",
                "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            IsBusy = true;
            try
            {
                int deletedCount = await _databaseService.DeleteHistoryDataByDateRangeAsync(Symbol, StartDate, EndDate, SelectedFrequency);
                ResultText = $"✅ 按日期范围删除成功！\n已删除 {deletedCount} 条记录";
                // 🔧 删除后重新加载当前页
                if (deletedCount > 0)
                {
                    await LoadFromDatabasePagedAsync();
                }
                else
                {
                    RefreshPaginationCommands();
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
        private void RefreshPaginationCommands()
        {
            // 刷新所有分页命令的可用状态
            FirstPageCommand?.RaiseCanExecuteChanged();
            PreviousPageCommand?.RaiseCanExecuteChanged();
            NextPageCommand?.RaiseCanExecuteChanged();
            LastPageCommand?.RaiseCanExecuteChanged();
            JumpToPageCommand?.RaiseCanExecuteChanged();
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
                ResultText = $"📊 数据库统计：\n• 历史数据：{stats.TotalRecords} 条记录，{stats.TotalSymbols} 个合约，{stats.TotalFrequencies} 种周期\n• 主力合约：{stats.TotalContracts} 个品种";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}