# MyQuantDemo.Controls - UI控件库

## 项目概述

MyQuantDemo.Controls是MyQuantDemo交易系统的UI控件库，提供了丰富的自定义WPF控件和主题资源，专门为金融交易应用程序设计。该控件库包含了图表控件、数据网格、按钮、面板等各种UI组件，以及完整的主题样式系统。

## 目录结构

### Controls/ (168个控件文件)
包含了大量自定义控件的实现，涵盖以下类别：

#### 基础控件
- **Button类控件**: 各种样式的按钮控件
- **TextBox类控件**: 输入框控件
- **ComboBox类控件**: 下拉选择框控件
- **CheckBox/RadioButton**: 选择控件
- **Label/TextBlock**: 文本显示控件

#### 数据展示控件
- **DataGrid**: 高性能数据网格控件
- **ListBox/ListView**: 列表控件
- **TreeView**: 树形控件
- **TabControl**: 选项卡控件

#### 图表控件
- **CandlestickChart**: K线图控件
- **LineChart**: 线图控件
- **BarChart**: 柱状图控件
- **PieChart**: 饼图控件
- **ScatterChart**: 散点图控件

#### 容器控件
- **Panel类控件**: 各种布局面板
- **Border**: 边框控件
- **GroupBox**: 分组框控件
- **Expander**: 可展开控件

#### 导航控件
- **Menu**: 菜单控件
- **ToolBar**: 工具栏控件
- **StatusBar**: 状态栏控件
- **Ribbon**: 功能区控件

#### 输入控件
- **NumericUpDown**: 数值输入控件
- **DatePicker**: 日期选择控件
- **TimePicker**: 时间选择控件
- **ColorPicker**: 颜色选择控件

#### 进度与状态控件
- **ProgressBar**: 进度条控件
- **StatusIndicator**: 状态指示器
- **LoadingSpinner**: 加载动画控件
- **Notification**: 通知控件

### Controlzex/ (11个文件)
第三方控件库扩展，提供额外的控件功能：
- **WindowChrome**: 窗口样式定制
- **PopupBox**: 弹出框控件
- **RippleEffect**: 涟漪效果
- **其他增强控件**: 提供现代化的UI交互体验

### Effects/ (6个文件)
视觉效果库：
- **DropShadowEffect**: 阴影效果
- **BlurEffect**: 模糊效果
- **GlowEffect**: 发光效果
- **GradientEffect**: 渐变效果

### Properties/ (5个文件)
程序集属性和资源定义

### Resources/ (1个目录)
资源文件，包括图标、图片等静态资源

### Styles/ (37个样式文件)
完整的控件样式定义：
- **ButtonStyles.xaml**: 按钮样式
- **TextBoxStyles.xaml**: 输入框样式
- **DataGridStyles.xaml**: 数据网格样式
- **ChartStyles.xaml**: 图表样式
- **MenuStyles.xaml**: 菜单样式
- **ToolBarStyles.xaml**: 工具栏样式
- **其他控件样式**: 覆盖所有自定义控件

### Themes/ (100个主题文件)
丰富的主题资源：
- **LightTheme**: 浅色主题
- **DarkTheme**: 深色主题
- **BlueTheme**: 蓝色主题
- **GreenTheme**: 绿色主题
- **CustomThemes**: 各种自定义主题

## 核心特性

### 1. 金融交易专用控件

#### CandlestickChart - K线图控件
```xml
<controls:CandlestickChart 
    ItemsSource="{Binding BarData}"
    XPath="DateTime"
    OpenPath="Open"
    HighPath="High" 
    LowPath="Low"
    ClosePath="Close"
    VolumePath="Volume">
    
    <controls:CandlestickChart.Indicators>
        <controls:MovingAverageIndicator Period="20" Color="Blue"/>
        <controls:RSIIndicator Period="14" Separate="True"/>
    </controls:CandlestickChart.Indicators>
</controls:CandlestickChart>
```

#### TradingDataGrid - 交易数据网格
```xml
<controls:TradingDataGrid 
    ItemsSource="{Binding Orders}"
    AllowSorting="True"
    AllowFiltering="True"
    AllowGrouping="True"
    VirtualizationMode="Standard">
    
    <controls:TradingDataGrid.Columns>
        <controls:TradingDataGridColumn Header="Symbol" Binding="{Binding Symbol}"/>
        <controls:TradingDataGridColumn Header="Price" Binding="{Binding Price}" 
                                      CellTemplate="{StaticResource PriceTemplate}"/>
    </controls:TradingDataGrid.Columns>
</controls:TradingDataGrid>
```

#### OrderPanel - 订单面板控件
```xml
<controls:OrderPanel 
    Symbol="{Binding SelectedSymbol}"
    OrderType="{Binding OrderType}"
    Quantity="{Binding Quantity}"
    Price="{Binding Price}"
    OnOrderSubmit="OrderPanel_OrderSubmit"/>
```

### 2. 高性能数据虚拟化

#### 虚拟化支持
所有数据控件都支持UI虚拟化，确保在处理大量数据时保持流畅的用户体验：

```csharp
public class VirtualizingDataGrid : DataGrid
{
    static VirtualizingDataGrid()
    {
        VirtualizingPanel.VirtualizationModeProperty.OverrideMetadata(
            typeof(VirtualizingDataGrid), 
            new FrameworkPropertyMetadata(VirtualizationMode.Recycling));
    }
}
```

### 3. 实时数据绑定

#### 实时更新机制
支持实时数据更新，特别适合金融数据的实时显示：

```csharp
public class RealTimeChart : UserControl, INotifyPropertyChanged
{
    private ObservableCollection<PricePoint> _data;
    public ObservableCollection<PricePoint> Data
    {
        get => _data;
        set
        {
            _data = value;
            OnPropertyChanged();
            InvalidateVisual();
        }
    }
    
    public void AddDataPoint(PricePoint point)
    {
        Dispatcher.BeginInvoke(() => {
            Data.Add(point);
            if (Data.Count > MaxDataPoints)
                Data.RemoveAt(0);
        });
    }
}
```

### 4. 主题系统

#### 动态主题切换
```csharp
public class ThemeManager
{
    public static void ApplyTheme(string themeName)
    {
        var themeDict = new ResourceDictionary();
        themeDict.Source = new Uri($"pack://application:,,,/MyQuantDemo.Controls;component/Themes/{themeName}.xaml");
        
        Application.Current.Resources.MergedDictionaries.Clear();
        Application.Current.Resources.MergedDictionaries.Add(themeDict);
    }
}
```

#### 主题配置
```xml
<!-- Dark Theme Example -->
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <!-- Color Palette -->
    <Color x:Key="PrimaryColor">#FF1E1E1E</Color>
    <Color x:Key="SecondaryColor">#FF2D2D30</Color>
    <Color x:Key="AccentColor">#FF007ACC</Color>
    <Color x:Key="TextColor">#FFFFFFFF</Color>
    
    <!-- Brushes -->
    <SolidColorBrush x:Key="PrimaryBrush" Color="{StaticResource PrimaryColor}"/>
    <SolidColorBrush x:Key="SecondaryBrush" Color="{StaticResource SecondaryColor}"/>
    <SolidColorBrush x:Key="AccentBrush" Color="{StaticResource AccentColor}"/>
    <SolidColorBrush x:Key="TextBrush" Color="{StaticResource TextColor}"/>
    
    <!-- Control Styles -->
    <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
        <Setter Property="Background" Value="{StaticResource SecondaryBrush}"/>
        <Setter Property="Foreground" Value="{StaticResource TextBrush}"/>
        <Setter Property="BorderBrush" Value="{StaticResource AccentBrush}"/>
    </Style>
</ResourceDictionary>
```

## 使用示例

### 1. 基本控件使用
```xml
<Window x:Class="MainWindow"
        xmlns:controls="clr-namespace:MyQuantDemo.Controls;assembly=MyQuantDemo.Controls">
    
    <Grid>
        <!-- 交易面板 -->
        <controls:TradingPanel Grid.Row="0" 
                              Symbol="{Binding CurrentSymbol}"
                              Account="{Binding CurrentAccount}"/>
        
        <!-- K线图 -->
        <controls:CandlestickChart Grid.Row="1" 
                                  ItemsSource="{Binding ChartData}"
                                  CrosshairEnabled="True"
                                  ZoomEnabled="True"/>
        
        <!-- 订单列表 -->
        <controls:TradingDataGrid Grid.Row="2" 
                                 ItemsSource="{Binding Orders}"
                                 SelectedItem="{Binding SelectedOrder}"/>
    </Grid>
</Window>
```

### 2. 自定义控件开发
```csharp
[TemplatePart(Name = "PART_Canvas", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_ScrollViewer", Type = typeof(ScrollViewer))]
public class CustomTradingChart : Control
{
    static CustomTradingChart()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CustomTradingChart),
            new FrameworkPropertyMetadata(typeof(CustomTradingChart)));
    }
    
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        
        var canvas = GetTemplateChild("PART_Canvas") as Canvas;
        var scrollViewer = GetTemplateChild("PART_ScrollViewer") as ScrollViewer;
        
        if (canvas != null && scrollViewer != null)
        {
            InitializeChart(canvas, scrollViewer);
        }
    }
    
    // 依赖属性定义
    public static readonly DependencyProperty DataSourceProperty =
        DependencyProperty.Register("DataSource", typeof(IEnumerable), 
        typeof(CustomTradingChart), new PropertyMetadata(null, OnDataSourceChanged));
    
    public IEnumerable DataSource
    {
        get => (IEnumerable)GetValue(DataSourceProperty);
        set => SetValue(DataSourceProperty, value);
    }
    
    private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var chart = d as CustomTradingChart;
        chart?.RefreshChart();
    }
}
```

### 3. 样式定制
```xml
<!-- 自定义按钮样式 -->
<Style x:Key="TradingButtonStyle" TargetType="Button">
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="Button">
                <Border Name="border" 
                        Background="{TemplateBinding Background}"
                        BorderBrush="{TemplateBinding BorderBrush}"
                        BorderThickness="2"
                        CornerRadius="5">
                    <ContentPresenter HorizontalAlignment="Center" 
                                    VerticalAlignment="Center"/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property="IsMouseOver" Value="True">
                        <Setter TargetName="border" Property="Background" Value="#FF007ACC"/>
                    </Trigger>
                    <Trigger Property="IsPressed" Value="True">
                        <Setter TargetName="border" Property="Background" Value="#FF005A9E"/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

## 性能优化

### 1. 虚拟化策略
```csharp
// 数据虚拟化
public class VirtualizingCollection<T> : IList<T>, INotifyCollectionChanged
{
    private readonly IDataProvider<T> _dataProvider;
    private readonly Dictionary<int, T> _cache = new Dictionary<int, T>();
    
    public T this[int index]
    {
        get
        {
            if (!_cache.ContainsKey(index))
            {
                _cache[index] = _dataProvider.GetItem(index);
            }
            return _cache[index];
        }
    }
}
```

### 2. 渲染优化
```csharp
// 自定义渲染逻辑
protected override void OnRender(DrawingContext drawingContext)
{
    if (_dataPoints == null || _dataPoints.Count == 0)
        return;
    
    // 只渲染可见区域的数据
    var visibleRange = GetVisibleRange();
    var visibleData = _dataPoints.Skip(visibleRange.Start).Take(visibleRange.Count);
    
    foreach (var point in visibleData)
    {
        RenderDataPoint(drawingContext, point);
    }
}
```

### 3. 内存管理
```csharp
// 实现IDisposable接口
public class ChartControl : UserControl, IDisposable
{
    private bool _disposed = false;
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            // 清理资源
            _dataSubscription?.Dispose();
            _renderTimer?.Stop();
            _renderTimer?.Dispose();
        }
        _disposed = true;
    }
}
```

## 扩展开发

### 1. 添加新控件
```csharp
// 1. 创建控件类
public class NewTradingControl : Control
{
    static NewTradingControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(NewTradingControl),
            new FrameworkPropertyMetadata(typeof(NewTradingControl)));
    }
}

// 2. 创建控件模板 (Themes/Generic.xaml)
<Style TargetType="{x:Type local:NewTradingControl}">
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="{x:Type local:NewTradingControl}">
                <!-- 控件模板定义 -->
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

### 2. 自定义主题
```xml
<!-- 创建新主题文件 CustomTheme.xaml -->
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <!-- 定义颜色方案 -->
    <Color x:Key="CustomPrimary">#FF123456</Color>
    <Color x:Key="CustomSecondary">#FF789ABC</Color>
    
    <!-- 定义控件样式 -->
    <Style TargetType="Button">
        <!-- 自定义样式定义 -->
    </Style>
</ResourceDictionary>
```

## 依赖关系

```
MyQuantDemo.Controls
├── System.Windows (WPF框架)
├── System.Windows.Interactivity (交互行为)
├── Microsoft.Xaml.Behaviors (行为库)
└── Third-party Dependencies
    ├── LiveCharts (图表库)
    ├── MaterialDesignThemes (Material设计)
    └── Controlzex (控件扩展)
```

## 最佳实践

### 1. 性能优化
- 使用虚拟化减少内存占用
- 实现增量渲染提高响应速度
- 合理使用数据绑定避免内存泄漏

### 2. 可维护性
- 遵循MVVM模式分离关注点
- 使用依赖属性支持数据绑定
- 提供完整的样式和模板支持

### 3. 用户体验
- 支持主题切换和个性化定制
- 提供丰富的交互反馈
- 确保控件的可访问性

MyQuantDemo.Controls为MyQuantDemo交易系统提供了专业、高性能的UI控件库，支持复杂的金融数据展示和交互需求，是构建现代化交易界面的重要基础。