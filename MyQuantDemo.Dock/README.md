# MyQuantDemo.Dock - 停靠面板系统

## 项目概述

MyQuantDemo.Dock是MyQuantDemo交易系统的停靠面板管理系统，提供了灵活的窗口停靠、布局管理功能。它允许用户自由组织和调整界面布局，支持多文档接口(MDI)、浮动窗口、停靠面板等现代化的界面交互体验，特别适合复杂的金融交易应用程序。

## 核心功能

### 1. 停靠管理
- **多种停靠模式**: 左、右、上、下、中央停靠
- **浮动窗口**: 支持面板脱离主窗口独立显示
- **自动隐藏**: 面板自动隐藏和显示功能
- **嵌套停靠**: 支持面板的嵌套和分组

### 2. 布局管理
- **布局保存/恢复**: 保存和恢复用户自定义布局
- **动态布局**: 运行时动态调整布局
- **布局模板**: 预定义的布局模板
- **响应式布局**: 支持窗口大小变化时的自适应调整

### 3. 文档管理
- **多文档界面**: 支持同时打开多个文档
- **标签页管理**: 文档标签页的创建、关闭、切换
- **文档状态**: 跟踪文档的修改状态
- **文档事件**: 文档打开、关闭、激活事件

## 核心组件

### 1. DockingManager - 停靠管理器

#### 主要职责
- **布局控制**: 管理整个停靠布局
- **面板注册**: 注册和管理停靠面板
- **事件协调**: 协调各种停靠事件
- **持久化**: 布局的序列化和反序列化

#### 核心属性
```csharp
public class DockingManager : Control
{
    // 布局根节点
    public LayoutRoot Layout { get; set; }
    
    // 主题设置
    public Theme Theme { get; set; }
    
    // 文档面板样式
    public Style DocumentPaneStyle { get; set; }
    
    // 工具窗口样式
    public Style AnchorablePaneStyle { get; set; }
    
    // 布局项容器样式
    public Style LayoutItemContainerStyle { get; set; }
}
```

#### 核心方法
```csharp
// 布局管理
public void LoadLayout(string layoutFile);
public void SaveLayout(string layoutFile);
public void RestoreDefaultLayout();

// 文档管理
public void AddDocument(LayoutDocument document);
public void RemoveDocument(LayoutDocument document);
public LayoutDocument GetActiveDocument();

// 面板管理
public void AddAnchorable(LayoutAnchorable anchorable);
public void RemoveAnchorable(LayoutAnchorable anchorable);
public void ShowAnchorable(LayoutAnchorable anchorable);
public void HideAnchorable(LayoutAnchorable anchorable);
```

### 2. Layout层次结构

#### LayoutRoot - 布局根节点
```csharp
public class LayoutRoot : LayoutElement
{
    public LayoutPanel RootPanel { get; set; }
    public LayoutDocumentPaneGroup DocumentPaneGroup { get; set; }
    public IEnumerable<LayoutAnchorable> Hidden { get; }
    public IEnumerable<LayoutFloatingWindow> FloatingWindows { get; }
}
```

#### LayoutPanel - 布局面板
```csharp
public class LayoutPanel : LayoutGroupBase
{
    public Orientation Orientation { get; set; }
    public override void AddChild(ILayoutElement child);
    public override void RemoveChild(ILayoutElement child);
}
```

#### LayoutDocumentPane - 文档面板
```csharp
public class LayoutDocumentPane : LayoutGroupBase, ILayoutDocumentPane
{
    public int SelectedContentIndex { get; set; }
    public LayoutContent SelectedContent { get; }
    public IEnumerable<LayoutDocument> Children { get; }
}
```

#### LayoutAnchorablePane - 可停靠面板
```csharp
public class LayoutAnchorablePane : LayoutGroupBase, ILayoutAnchorablePane
{
    public AnchorSide DockSide { get; set; }
    public double DockWidth { get; set; }
    public double DockHeight { get; set; }
    public bool IsAutoHidden { get; set; }
}
```

### 3. 控件组件

#### DockingManagerPanel - 主停靠面板
管理整个停靠区域的布局和渲染。

#### LayoutDocumentPaneControl - 文档面板控件
负责文档标签页的显示和交互。

#### LayoutAnchorablePaneControl - 可停靠面板控件
负责工具窗口的显示和停靠交互。

#### AutoHideWindowManager - 自动隐藏窗口管理器
管理自动隐藏面板的显示和隐藏逻辑。

### 4. 主题系统

#### Theme.xaml - 主题定义
```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <!-- 停靠面板样式 -->
    <Style x:Key="DockingManagerStyle" TargetType="DockingManager">
        <Setter Property="Background" Value="#FF2D2D30"/>
        <Setter Property="Foreground" Value="#FFFFFFFF"/>
    </Style>
    
    <!-- 文档标签样式 -->
    <Style x:Key="DocumentTabStyle" TargetType="TabItem">
        <Setter Property="Background" Value="Transparent"/>
        <Setter Property="Padding" Value="8,4"/>
        <Setter Property="Margin" Value="0,0,2,0"/>
    </Style>
    
    <!-- 停靠面板标题样式 -->
    <Style x:Key="AnchorableTitleStyle" TargetType="ContentPresenter">
        <Setter Property="Background" Value="#FF3F3F46"/>
        <Setter Property="Height" Value="24"/>
    </Style>
</ResourceDictionary>
```

## 使用示例

### 1. 基本停靠管理器设置
```xml
<Window x:Class="MainWindow"
        xmlns:dock="clr-namespace:MyQuantDemo.Dock;assembly=MyQuantDemo.Dock">
    
    <dock:DockingManager x:Name="dockManager" 
                        Theme="{StaticResource DarkTheme}"
                        DocumentClosed="OnDocumentClosed"
                        DocumentClosing="OnDocumentClosing">
        
        <dock:DockingManager.Layout>
            <dock:LayoutRoot>
                <!-- 主面板 -->
                <dock:LayoutPanel Orientation="Horizontal">
                    
                    <!-- 左侧工具面板 -->
                    <dock:LayoutAnchorablePane DockWidth="250">
                        <dock:LayoutAnchorable Title="策略列表" ContentId="StrategyList">
                            <local:StrategyListView/>
                        </dock:LayoutAnchorable>
                        <dock:LayoutAnchorable Title="参数配置" ContentId="Parameters">
                            <local:ParameterConfigView/>
                        </dock:LayoutAnchorable>
                    </dock:LayoutAnchorablePane>
                    
                    <!-- 中央文档区域 -->
                    <dock:LayoutDocumentPaneGroup>
                        <dock:LayoutDocumentPane>
                            <dock:LayoutDocument Title="策略编辑器" ContentId="Editor">
                                <local:StrategyEditorView/>
                            </dock:LayoutDocument>
                            <dock:LayoutDocument Title="回测结果" ContentId="Backtest">
                                <local:BacktestResultView/>
                            </dock:LayoutDocument>
                        </dock:LayoutDocumentPane>
                    </dock:LayoutDocumentPaneGroup>
                    
                    <!-- 右侧面板 -->
                    <dock:LayoutAnchorablePane DockWidth="300">
                        <dock:LayoutAnchorable Title="属性面板" ContentId="Properties">
                            <local:PropertyGridView/>
                        </dock:LayoutAnchorable>
                    </dock:LayoutAnchorablePane>
                </dock:LayoutPanel>
                
                <!-- 底部面板 -->
                <dock:LayoutAnchorablePane DockHeight="200" DockSide="Bottom">
                    <dock:LayoutAnchorable Title="输出" ContentId="Output">
                        <local:OutputView/>
                    </dock:LayoutAnchorable>
                    <dock:LayoutAnchorable Title="错误列表" ContentId="ErrorList">
                        <local:ErrorListView/>
                    </dock:LayoutAnchorable>
                </dock:LayoutAnchorablePane>
                
            </dock:LayoutRoot>
        </dock:DockingManager.Layout>
    </dock:DockingManager>
</Window>
```

### 2. 动态添加文档和面板
```csharp
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        InitializeDocking();
    }
    
    private void InitializeDocking()
    {
        // 设置文档数据模板
        dockManager.LayoutItemTemplateSelector = new DocumentTemplateSelector();
        
        // 设置容器样式选择器
        dockManager.LayoutItemContainerStyleSelector = new ContainerStyleSelector();
    }
    
    // 动态添加文档
    public void AddDocument(string title, UserControl content)
    {
        var document = new LayoutDocument
        {
            Title = title,
            ContentId = Guid.NewGuid().ToString(),
            Content = content
        };
        
        var documentPane = dockManager.Layout.Descendents()
            .OfType<LayoutDocumentPane>()
            .FirstOrDefault();
            
        if (documentPane != null)
        {
            documentPane.Children.Add(document);
            document.IsSelected = true;
        }
    }
    
    // 动态添加工具窗口
    public void AddToolWindow(string title, UserControl content, AnchorSide side)
    {
        var anchorable = new LayoutAnchorable
        {
            Title = title,
            ContentId = Guid.NewGuid().ToString(),
            Content = content
        };
        
        var anchorablePane = new LayoutAnchorablePane
        {
            DockSide = side,
            DockWidth = 250,
            DockHeight = 200
        };
        
        anchorablePane.Children.Add(anchorable);
        dockManager.Layout.RootPanel.Children.Add(anchorablePane);
    }
}
```

### 3. 布局持久化
```csharp
public class LayoutManager
{
    private readonly DockingManager _dockingManager;
    private readonly string _layoutFilePath;
    
    public LayoutManager(DockingManager dockingManager, string layoutPath)
    {
        _dockingManager = dockingManager;
        _layoutFilePath = layoutPath;
    }
    
    // 保存布局
    public void SaveLayout()
    {
        try
        {
            var layoutSerializer = new XmlLayoutSerializer(_dockingManager);
            using (var stream = new FileStream(_layoutFilePath, FileMode.Create))
            {
                layoutSerializer.Serialize(stream);
            }
        }
        catch (Exception ex)
        {
            // 记录错误
            Logger.Error($"Failed to save layout: {ex.Message}");
        }
    }
    
    // 加载布局
    public void LoadLayout()
    {
        try
        {
            if (File.Exists(_layoutFilePath))
            {
                var layoutSerializer = new XmlLayoutSerializer(_dockingManager);
                layoutSerializer.LayoutSerializationCallback = OnLayoutSerialization;
                
                using (var stream = new FileStream(_layoutFilePath, FileMode.Open))
                {
                    layoutSerializer.Deserialize(stream);
                }
            }
        }
        catch (Exception ex)
        {
            // 加载失败时使用默认布局
            Logger.Warning($"Failed to load layout: {ex.Message}");
            LoadDefaultLayout();
        }
    }
    
    private void OnLayoutSerialization(object sender, LayoutSerializationCallbackEventArgs e)
    {
        // 根据ContentId恢复内容
        var contentId = e.Model.ContentId;
        e.Content = CreateContentByContentId(contentId);
        
        if (e.Content == null)
        {
            e.Cancel = true; // 取消此项的反序列化
        }
    }
    
    private object CreateContentByContentId(string contentId)
    {
        // 根据ContentId创建对应的内容
        switch (contentId)
        {
            case "StrategyList":
                return new StrategyListView();
            case "Parameters":
                return new ParameterConfigView();
            case "Editor":
                return new StrategyEditorView();
            case "Output":
                return new OutputView();
            default:
                return null;
        }
    }
}
```

### 4. 自定义主题
```csharp
public class CustomTheme : Theme
{
    public override ResourceDictionary GetThemeResourceDictionary()
    {
        var theme = new ResourceDictionary();
        
        // 定义颜色
        theme["BackgroundBrush"] = new SolidColorBrush(Colors.DarkSlateGray);
        theme["ForegroundBrush"] = new SolidColorBrush(Colors.White);
        theme["AccentBrush"] = new SolidColorBrush(Colors.Orange);
        
        // 定义样式
        var documentPaneStyle = new Style(typeof(LayoutDocumentPaneControl));
        documentPaneStyle.Setters.Add(new Setter(Control.BackgroundProperty, 
            theme["BackgroundBrush"]));
        theme[typeof(LayoutDocumentPaneControl)] = documentPaneStyle;
        
        return theme;
    }
}

// 应用自定义主题
dockingManager.Theme = new CustomTheme();
```

## 事件处理

### 1. 文档事件
```csharp
private void OnDocumentClosing(object sender, DocumentClosingEventArgs e)
{
    // 检查文档是否有未保存的更改
    var document = e.Document;
    if (HasUnsavedChanges(document))
    {
        var result = MessageBox.Show("文档有未保存的更改，是否保存？", 
            "确认", MessageBoxButton.YesNoCancel);
        
        switch (result)
        {
            case MessageBoxResult.Yes:
                SaveDocument(document);
                break;
            case MessageBoxResult.Cancel:
                e.Cancel = true; // 取消关闭
                break;
        }
    }
}

private void OnDocumentClosed(object sender, DocumentClosedEventArgs e)
{
    // 清理资源
    var content = e.Document.Content as IDisposable;
    content?.Dispose();
}
```

### 2. 停靠面板事件
```csharp
private void OnAnchorableHiding(object sender, CancelEventArgs e)
{
    var anchorable = sender as LayoutAnchorable;
    
    // 某些关键面板不允许隐藏
    if (anchorable?.ContentId == "StrategyList")
    {
        e.Cancel = true;
        MessageBox.Show("策略列表面板不能隐藏");
    }
}
```

## 性能优化

### 1. 虚拟化
对于包含大量子项的面板，启用虚拟化：

```xml
<dock:LayoutAnchorable VirtualizingPanel.IsVirtualizing="True"
                      VirtualizingPanel.VirtualizationMode="Recycling">
    <ListBox ItemsSource="{Binding LargeDataSet}"/>
</dock:LayoutAnchorable>
```

### 2. 延迟加载
```csharp
public class LazyContentResolver : ILayoutContentResolver
{
    private readonly Dictionary<string, Func<object>> _contentFactories;
    
    public LazyContentResolver()
    {
        _contentFactories = new Dictionary<string, Func<object>>();
    }
    
    public void RegisterContentFactory(string contentId, Func<object> factory)
    {
        _contentFactories[contentId] = factory;
    }
    
    public object ResolveContent(string contentId)
    {
        if (_contentFactories.TryGetValue(contentId, out var factory))
        {
            return factory();
        }
        return null;
    }
}
```

## 扩展开发

### 1. 自定义停靠面板
```csharp
public class CustomAnchorablePane : LayoutAnchorablePane
{
    // 添加自定义属性
    public bool AllowFloating { get; set; } = true;
    public bool AllowDocking { get; set; } = true;
    
    // 重写行为
    protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
    {
        if (AllowFloating)
        {
            base.OnMouseDoubleClick(e);
        }
    }
}
```

### 2. 自定义布局算法
```csharp
public class CustomLayoutEngine : ILayoutEngine
{
    public Size Measure(ILayoutElement element, Size availableSize)
    {
        // 实现自定义测量逻辑
        return MeasureElement(element, availableSize);
    }
    
    public void Arrange(ILayoutElement element, Rect finalRect)
    {
        // 实现自定义排列逻辑
        ArrangeElement(element, finalRect);
    }
}
```

## 依赖关系

```
MyQuantDemo.Dock
├── System.Windows (WPF框架)
├── System.Xml (XML序列化)
├── WindowsBase (基础Windows类)
└── PresentationCore (WPF核心)
```

## 最佳实践

### 1. 布局设计
- 为关键面板提供合理的默认大小
- 使用ContentId确保布局持久化的稳定性
- 提供默认布局作为备份

### 2. 性能优化
- 对大数据集使用虚拟化
- 实现延迟加载减少启动时间
- 及时释放不需要的资源

### 3. 用户体验
- 提供直观的停靠提示
- 支持快捷键操作
- 保存用户的布局偏好

MyQuantDemo.Dock为MyQuantDemo交易系统提供了专业的停靠面板管理功能，支持复杂的多窗口界面布局，是构建现代化金融应用程序界面的重要组件。