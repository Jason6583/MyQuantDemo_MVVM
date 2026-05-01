using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using System.Diagnostics;
using MyQuantDemo.Controls;
using System.Windows.Input;
using MyQuantDemo.ViewModels;
using System.Windows.Controls;

namespace MyQuantDemo.Views
{
    public partial class DbQueryDialog : MetroWindow
    {
        private readonly DbQueryDialogViewModel _viewModel;
        private Stopwatch _queryStopwatch;
        public DbQueryDialog(DbQueryDialogViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            _queryStopwatch = new Stopwatch();
            // 订阅ViewModel的属性变化事件
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            // 设置快捷键
            InitializeKeyboardShortcuts();
        }
        private void InitializeKeyboardShortcuts()
        {
            // CTRL+Enter 执行查询
            this.PreviewKeyDown += (sender, e) =>
            {
                if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    if (_viewModel.ExecuteQueryCommand.CanExecute(null))
                        _viewModel.ExecuteQueryCommand.Execute(null);
                    e.Handled = true;
                }
                // CTRL+F 聚焦搜索
                else if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    SearchInResults_Click(sender, e);
                    e.Handled = true;
                }
                // F5 执行查询
                else if (e.Key == Key.F5)
                {
                    if (_viewModel.ExecuteQueryCommand.CanExecute(null))
                        _viewModel.ExecuteQueryCommand.Execute(null);
                    e.Handled = true;
                }
            };
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.IsBusy))
            {
                if (!_viewModel.IsBusy)
                {
                    QueryTimeText.Text = $"{_queryStopwatch.ElapsedMilliseconds} ms";
                }
                else
                {
                    _queryStopwatch.Restart();
                }
            }
        }

        #region 示例查询方法

        private void LoadMonthlyStatsExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 月线统计数据
SELECT 
    symbol,
    strftime(trade_date, '%Y-%m') as month,
    MIN(low) as month_low,
    MAX(high) as month_high,
    AVG(close) as month_avg_close,
    SUM(volume) as total_volume,
    FIRST(open) as month_open,
    LAST(close) as month_close
FROM history_data
WHERE symbol = 'SHFE.rb2605'
GROUP BY symbol, strftime(trade_date, '%Y-%m')
ORDER BY month DESC
LIMIT 12;";
        }

        private void LoadMAExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 计算移动平均线 (MA5, MA10, MA20)
WITH daily_prices AS (
    SELECT 
        trade_date,
        symbol,
        close,
        ROW_NUMBER() OVER (ORDER BY trade_date) as rn
    FROM history_data
    WHERE symbol = 'SHFE.rb2605'
    ORDER BY trade_date
)
SELECT 
    trade_date,
    close,
    AVG(close) OVER (ORDER BY trade_date ROWS BETWEEN 4 PRECEDING AND CURRENT ROW) as MA5,
    AVG(close) OVER (ORDER BY trade_date ROWS BETWEEN 9 PRECEDING AND CURRENT ROW) as MA10,
    AVG(close) OVER (ORDER BY trade_date ROWS BETWEEN 19 PRECEDING AND CURRENT ROW) as MA20
FROM daily_prices
ORDER BY trade_date DESC
LIMIT 30;";
        }

        private void LoadVolatilityExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 波动率分析（计算收益率和波动率）
WITH daily_returns AS (
    SELECT 
        trade_date,
        symbol,
        close,
        LAG(close, 1) OVER (ORDER BY trade_date) as prev_close,
        (close / LAG(close, 1) OVER (ORDER BY trade_date) - 1) * 100 as daily_return
    FROM history_data
    WHERE symbol = 'SHFE.rb2605'
)
SELECT 
    trade_date,
    close,
    daily_return,
    AVG(daily_return) OVER (ORDER BY trade_date ROWS BETWEEN 19 PRECEDING AND CURRENT ROW) as avg_return_20,
    STDDEV(daily_return) OVER (ORDER BY trade_date ROWS BETWEEN 19 PRECEDING AND CURRENT ROW) as volatility_20
FROM daily_returns
WHERE daily_return IS NOT NULL
ORDER BY trade_date DESC
LIMIT 20;";
        }

        private void LoadVolumeExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 成交量分析（查找异常放量）
WITH volume_stats AS (
    SELECT 
        trade_date,
        symbol,
        volume,
        AVG(volume) OVER (ORDER BY trade_date ROWS BETWEEN 19 PRECEDING AND CURRENT ROW) as avg_volume_20,
        STDDEV(volume) OVER (ORDER BY trade_date ROWS BETWEEN 19 PRECEDING AND CURRENT ROW) as std_volume
    FROM history_data
    WHERE symbol = 'SHFE.rb2605'
)
SELECT 
    trade_date,
    volume,
    avg_volume_20,
    ROUND(volume / avg_volume_20, 2) as volume_ratio,
    CASE 
        WHEN volume > avg_volume_20 + 2 * std_volume THEN '🔴 异常放量'
        WHEN volume > avg_volume_20 + std_volume THEN '🟡 显著放量'
        ELSE '🟢 正常'
    END as volume_status
FROM volume_stats
WHERE volume_ratio > 1.5
ORDER BY volume_ratio DESC
LIMIT 20;";
        }

        private void LoadPriceDistributionExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 价格分布统计（直方图）
WITH price_ranges AS (
    SELECT 
        close,
        CASE 
            WHEN close < 3000 THEN '<3000'
            WHEN close BETWEEN 3000 AND 3200 THEN '3000-3200'
            WHEN close BETWEEN 3200 AND 3400 THEN '3200-3400'
            WHEN close BETWEEN 3400 AND 3600 THEN '3400-3600'
            WHEN close BETWEEN 3600 AND 3800 THEN '3600-3800'
            WHEN close BETWEEN 3800 AND 4000 THEN '3800-4000'
            ELSE '>4000'
        END as price_range
    FROM history_data
    WHERE symbol = 'SHFE.rb2605'
)
SELECT 
    price_range,
    COUNT(*) as frequency,
    ROUND(COUNT(*) * 100.0 / SUM(COUNT(*)) OVER(), 2) as percentage
FROM price_ranges
GROUP BY price_range
ORDER BY MIN(close);";
        }

        private void LoadMainContractPriceExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 主力合约价格走势
SELECT 
    h.trade_date,
    h.symbol,
    h.close,
    m.product_name,
    m.main_symbol
FROM history_data h
JOIN main_contracts m ON h.symbol = m.main_symbol
WHERE m.main_symbol NOT LIKE '%失败%'
ORDER BY h.trade_date DESC
LIMIT 50;";
        }

        private void LoadContractSwitchExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 主力合约切换分析
WITH ranked_contracts AS (
    SELECT 
        trade_date,
        symbol,
        close,
        ROW_NUMBER() OVER (PARTITION BY trade_date ORDER BY position DESC) as rank
    FROM history_data
    WHERE symbol LIKE 'SHFE.rb%'
)
SELECT 
    trade_date,
    symbol as main_contract,
    close
FROM ranked_contracts
WHERE rank = 1
ORDER BY trade_date DESC
LIMIT 50;";
        }

        private void LoadProductStatsExample(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = @"-- 各品种统计对比
SELECT 
    SUBSTR(symbol, 1, INSTR(symbol, '.') - 1) as exchange,
    SUBSTR(symbol, INSTR(symbol, '.') + 1, 2) as product,
    COUNT(*) as trading_days,
    MIN(trade_date) as earliest_date,
    MAX(trade_date) as latest_date,
    AVG(close) as avg_price,
    AVG(volume) as avg_volume
FROM history_data
GROUP BY exchange, product
HAVING trading_days > 100
ORDER BY trading_days DESC;";
        }

        #endregion

        #region 结果操作功能

        private void SearchInResults_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.ItemsSource == null || ResultDataGrid.Items.Count == 0)
            {
                MessageBox.Show("没有可搜索的数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string searchText = Microsoft.VisualBasic.Interaction.InputBox("请输入搜索内容:", "搜索数据", "", -1, -1);
            if (string.IsNullOrEmpty(searchText))
                return;

            bool found = false;
            foreach (var item in ResultDataGrid.Items)
            {
                var properties = item.GetType().GetProperties();
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item)?.ToString();
                    if (value != null && value.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    {
                        ResultDataGrid.SelectedItem = item;
                        ResultDataGrid.ScrollIntoView(item);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }

            if (!found)
            {
                MessageBox.Show($"未找到包含 '{searchText}' 的内容", "搜索结果", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CopyCell_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.SelectedCells.Count > 0)
            {
                var cell = ResultDataGrid.SelectedCells[0];
                if (cell.Column != null && cell.Item != null)
                {
                    var property = cell.Column.GetType().GetProperty("BoundProperty");
                    if (property != null)
                    {
                        var value = property.GetValue(cell.Column);
                        Clipboard.SetText(value?.ToString() ?? "");
                        ShowStatusMessage("已复制单元格内容");
                    }
                }
            }
        }

        private void CopyRow_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.SelectedItem != null)
            {
                var item = ResultDataGrid.SelectedItem;
                var properties = item.GetType().GetProperties();
                var rowData = new StringBuilder();

                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item);
                    rowData.AppendLine($"{prop.Name}: {value}");
                }

                Clipboard.SetText(rowData.ToString());
                ShowStatusMessage("已复制行数据");
            }
        }

        private void CopyAllResults_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.ItemsSource == null || ResultDataGrid.Items.Count == 0)
            {
                MessageBox.Show("没有可复制的数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var sb = new StringBuilder();

                // 获取列头 - 使用更可靠的方法
                foreach (var column in ResultDataGrid.Columns)
                {
                    sb.Append(column.Header?.ToString() ?? "");
                    sb.Append("\t");
                }
                sb.AppendLine();

                // 获取数据 - 使用反射获取属性值
                foreach (var item in ResultDataGrid.ItemsSource)
                {
                    var properties = item.GetType().GetProperties();
                    foreach (var prop in properties)
                    {
                        var value = prop.GetValue(item);
                        sb.Append(value?.ToString() ?? "");
                        sb.Append("\t");
                    }
                    sb.AppendLine();
                }
                Clipboard.SetText(sb.ToString());
                ShowStatusMessage($"已复制 {ResultDataGrid.Items.Count} 行数据到剪贴板");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"复制失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void PrintResults_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.ItemsSource == null || ResultDataGrid.Items.Count == 0)
            {
                MessageBox.Show("没有可打印的数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    // 创建打印文档
                    var printCapabilities = printDialog.PrintQueue.GetPrintCapabilities(printDialog.PrintTicket);
                    double scale = Math.Min(1.0, printCapabilities.PageImageableArea.ExtentWidth / ResultDataGrid.ActualWidth);

                    ResultDataGrid.Measure(new Size(printCapabilities.PageImageableArea.ExtentWidth / scale, double.PositiveInfinity));
                    ResultDataGrid.Arrange(new Rect(new Point(0, 0), ResultDataGrid.DesiredSize));

                    printDialog.PrintVisual(ResultDataGrid, "查询结果打印");
                    ShowStatusMessage("已发送到打印机");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExportSelectedRows_Click(object sender, RoutedEventArgs e)
        {
            if (ResultDataGrid.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要导出的行", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV文件 (*.csv)|*.csv|Excel文件 (*.xlsx)|*.xlsx",
                DefaultExt = "csv",
                FileName = $"SelectedRows_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var selectedData = ResultDataGrid.SelectedItems.Cast<object>().ToList();

                    // 直接在这里实现导出功能，而不是调用ViewModel的方法
                    await ExportDataToFile(selectedData, saveDialog.FileName);
                    ShowStatusMessage($"已导出 {selectedData.Count} 行数据");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // 添加导出辅助方法
        private async Task ExportDataToFile(List<object> data, string filePath)
        {
            await Task.Run(() =>
            {
                try
                {
                    if (filePath.EndsWith(".csv"))
                    {
                        using (var writer = new System.IO.StreamWriter(filePath, false, Encoding.UTF8))
                        {
                            if (data.Count == 0) return;

                            // 获取所有属性名
                            var properties = data[0].GetType().GetProperties();

                            // 写入表头
                            writer.WriteLine(string.Join(",", properties.Select(p => p.Name)));

                            // 写入数据
                            foreach (var item in data)
                            {
                                var values = properties.Select(p =>
                                {
                                    var value = p.GetValue(item);
                                    return FormatCsvValue(value?.ToString() ?? "");
                                });
                                writer.WriteLine(string.Join(",", values));
                            }
                        }
                    }
                    else if (filePath.EndsWith(".xlsx"))
                    {
                        // 对于Excel，简单保存为CSV格式但提示用户
                        string csvPath = Path.ChangeExtension(filePath, ".csv");
                        using (var writer = new System.IO.StreamWriter(csvPath, false, Encoding.UTF8))
                        {
                            var properties = data[0].GetType().GetProperties();
                            writer.WriteLine(string.Join(",", properties.Select(p => p.Name)));

                            foreach (var item in data)
                            {
                                var values = properties.Select(p =>
                                {
                                    var value = p.GetValue(item);
                                    return FormatCsvValue(value?.ToString() ?? "");
                                });
                                writer.WriteLine(string.Join(",", values));
                            }
                        }
                        // 提示用户实际保存为CSV格式
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            MessageBox.Show($"已将数据保存为CSV格式（Excel可打开）\n文件路径：{csvPath}",
                                "导出提示", MessageBoxButton.OK, MessageBoxImage.Information);
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"导出失败: {ex.Message}", ex);
                }
            });
        }
        // 添加CSV值格式化方法
        private string FormatCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // 如果包含逗号、换行符或双引号，需要用双引号包围并转义
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = value.Replace("\"", "\"\"");
                value = $"\"{value}\"";
            }

            return value;
        }
        private void FormatSql_Click(object sender, RoutedEventArgs e)
        {
            // 简单的SQL格式化
            if (!string.IsNullOrEmpty(_viewModel.SqlQuery))
            {
                var formatted = System.Text.RegularExpressions.Regex.Replace(
                    _viewModel.SqlQuery,
                    @"\s+",
                    " "
                );
                formatted = formatted.Replace("SELECT ", "SELECT\n    ")
                                     .Replace("FROM ", "\nFROM ")
                                     .Replace("WHERE ", "\nWHERE ")
                                     .Replace("ORDER BY ", "\nORDER BY ")
                                     .Replace("GROUP BY ", "\nGROUP BY ")
                                     .Replace("HAVING ", "\nHAVING ")
                                     .Replace(", ", ",\n    ");

                _viewModel.SqlQuery = formatted;
            }
        }

        private void ClearEditor_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.SqlQuery = "";
        }

        #endregion

        #region 辅助方法

        private void ShowStatusMessage(string message)
        {
            // 可以在这里添加状态栏消息显示
            this.Title = $"DuckDB高级查询 - {message}";
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            timer.Tick += (s, e) =>
            {
                this.Title = "DuckDB高级查询";
                timer.Stop();
            };
            timer.Start();
        }

        #endregion
    }
}