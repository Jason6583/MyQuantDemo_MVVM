# MyQuantDemo.Colors - 颜色管理系统

## 项目概述

MyQuantDemo.Colors是MyQuantDemo交易系统的颜色管理模块，提供了完整的颜色体系和调色板管理功能。该模块为整个系统提供统一的颜色标准，支持主题切换、颜色配置和可视化定制，特别适合金融交易应用程序的多样化界面需求。

## 核心组件

### 1. Hue.cs - 色调管理

#### 功能描述
`Hue`类负责管理颜色的色调(Hue)属性，提供了HSV颜色空间中色调的表示和操作方法。

#### 主要特性
- **色调值管理**: 0-360度的色调值表示
- **颜色转换**: HSV到RGB的颜色空间转换
- **色调计算**: 色调的数学运算和插值
- **预定义色调**: 常用色调的预定义常量

#### 使用示例
```csharp
// 创建色调实例
var redHue = new Hue(0);     // 红色色调
var greenHue = new Hue(120); // 绿色色调
var blueHue = new Hue(240);  // 蓝色色调

// 色调运算
var orangeHue = redHue.Add(30);  // 红色偏橙色
var purpleHue = redHue.Add(300); // 红色偏紫色

// 色调插值
var interpolatedHue = Hue.Interpolate(redHue, blueHue, 0.5); // 红蓝中间色调
```

### 2. Swatch.cs - 色板样本

#### 功能描述
`Swatch`类表示一个颜色样本，包含完整的颜色信息和相关属性，是颜色系统的基础单元。

#### 主要属性
- **主色(Primary)**: 主要颜色值
- **明度变化(Accent)**: 不同明度的颜色变体
- **色调信息**: 关联的色调对象
- **颜色名称**: 颜色的可读名称
- **使用建议**: 颜色的推荐使用场景

#### 颜色变体
每个Swatch通常包含多个明度变体：
- **50**: 最浅色调（用于背景）
- **100-400**: 浅色调（用于次要元素）
- **500**: 主色调（默认颜色）
- **600-900**: 深色调（用于强调和对比）
- **A100-A700**: 强调色（用于重点突出）

#### 使用示例
```csharp
// 创建色板样本
var blueSwatch = new Swatch
{
    Name = "Blue",
    Primary = Colors.Blue,
    Hue = new Hue(240)
};

// 添加明度变体
blueSwatch.AddAccent(50, Color.FromRgb(227, 242, 253));   // 最浅蓝
blueSwatch.AddAccent(100, Color.FromRgb(187, 222, 251));  // 浅蓝
blueSwatch.AddAccent(500, Color.FromRgb(33, 150, 243));   // 标准蓝
blueSwatch.AddAccent(900, Color.FromRgb(13, 71, 161));    // 深蓝

// 获取特定明度的颜色
var lightBlue = blueSwatch.GetAccent(100);
var darkBlue = blueSwatch.GetAccent(900);
```

### 3. SwatchesProvider.cs - 调色板提供者

#### 功能描述
`SwatchesProvider`是颜色系统的核心管理类，负责提供和管理所有可用的颜色样本，支持动态加载、缓存和主题切换。

#### 主要功能
- **颜色库管理**: 管理完整的颜色样本库
- **主题支持**: 支持明亮/暗黑等多种主题
- **动态加载**: 支持从配置文件动态加载颜色
- **缓存机制**: 提供高效的颜色查询和缓存
- **事件通知**: 颜色变更时的事件通知机制

#### 预定义颜色方案
```csharp
public class SwatchesProvider
{
    // 主要颜色集合
    public static readonly Swatch Red = CreateRedSwatch();
    public static readonly Swatch Pink = CreatePinkSwatch();
    public static readonly Swatch Purple = CreatePurpleSwatch();
    public static readonly Swatch DeepPurple = CreateDeepPurpleSwatch();
    public static readonly Swatch Indigo = CreateIndigoSwatch();
    public static readonly Swatch Blue = CreateBlueSwatch();
    public static readonly Swatch LightBlue = CreateLightBlueSwatch();
    public static readonly Swatch Cyan = CreateCyanSwatch();
    public static readonly Swatch Teal = CreateTealSwatch();
    public static readonly Swatch Green = CreateGreenSwatch();
    public static readonly Swatch LightGreen = CreateLightGreenSwatch();
    public static readonly Swatch Lime = CreateLimeSwatch();
    public static readonly Swatch Yellow = CreateYellowSwatch();
    public static readonly Swatch Amber = CreateAmberSwatch();
    public static readonly Swatch Orange = CreateOrangeSwatch();
    public static readonly Swatch DeepOrange = CreateDeepOrangeSwatch();
    
    // 中性色
    public static readonly Swatch Brown = CreateBrownSwatch();
    public static readonly Swatch Grey = CreateGreySwatch();
    public static readonly Swatch BlueGrey = CreateBlueGreySwatch();
    
    // 特殊颜色
    public static readonly Swatch Black = CreateBlackSwatch();
    public static readonly Swatch White = CreateWhiteSwatch();
    
    // 获取所有颜色样本
    public static IEnumerable<Swatch> GetAllSwatches()
    {
        return new[]
        {
            Red, Pink, Purple, DeepPurple, Indigo, Blue, LightBlue, Cyan,
            Teal, Green, LightGreen, Lime, Yellow, Amber, Orange, DeepOrange,
            Brown, Grey, BlueGrey, Black, White
        };
    }
    
    // 根据名称查找颜色
    public static Swatch GetSwatchByName(string name)
    {
        return GetAllSwatches().FirstOrDefault(s => 
            string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
    }
    
    // 根据色调查找颜色
    public static IEnumerable<Swatch> GetSwatchesByHue(double hue, double tolerance = 15)
    {
        return GetAllSwatches().Where(s => 
            Math.Abs(s.Hue.Value - hue) <= tolerance);
    }
}
```

## 金融应用颜色方案

### 1. 交易状态颜色
```csharp
public static class TradingColors
{
    // 盈利相关
    public static readonly Color ProfitGreen = SwatchesProvider.Green.GetAccent(500);
    public static readonly Color ProfitLightGreen = SwatchesProvider.Green.GetAccent(100);
    
    // 亏损相关
    public static readonly Color LossRed = SwatchesProvider.Red.GetAccent(500);
    public static readonly Color LossLightRed = SwatchesProvider.Red.GetAccent(100);
    
    // 中性状态
    public static readonly Color NeutralGrey = SwatchesProvider.Grey.GetAccent(500);
    public static readonly Color NeutralLightGrey = SwatchesProvider.Grey.GetAccent(200);
    
    // 警告状态
    public static readonly Color WarningAmber = SwatchesProvider.Amber.GetAccent(500);
    public static readonly Color WarningLightAmber = SwatchesProvider.Amber.GetAccent(100);
    
    // 信息状态
    public static readonly Color InfoBlue = SwatchesProvider.Blue.GetAccent(500);
    public static readonly Color InfoLightBlue = SwatchesProvider.Blue.GetAccent(100);
}
```

### 2. 图表颜色方案
```csharp
public static class ChartColors
{
    // K线颜色
    public static readonly Color CandleUpColor = SwatchesProvider.Green.GetAccent(500);
    public static readonly Color CandleDownColor = SwatchesProvider.Red.GetAccent(500);
    public static readonly Color CandleBorderColor = SwatchesProvider.Grey.GetAccent(700);
    
    // 均线颜色序列
    public static readonly Color[] MovingAverageColors = 
    {
        SwatchesProvider.Blue.GetAccent(500),
        SwatchesProvider.Orange.GetAccent(500),
        SwatchesProvider.Purple.GetAccent(500),
        SwatchesProvider.Teal.GetAccent(500),
        SwatchesProvider.Pink.GetAccent(500)
    };
    
    // 技术指标颜色
    public static readonly Color RSIColor = SwatchesProvider.Purple.GetAccent(500);
    public static readonly Color MACDLineColor = SwatchesProvider.Blue.GetAccent(500);
    public static readonly Color MACDSignalColor = SwatchesProvider.Red.GetAccent(500);
    public static readonly Color MACDHistogramColor = SwatchesProvider.Grey.GetAccent(500);
    
    // 背景颜色
    public static readonly Color ChartBackground = SwatchesProvider.Grey.GetAccent(50);
    public static readonly Color GridLineColor = SwatchesProvider.Grey.GetAccent(200);
}
```

### 3. 主题颜色方案
```csharp
public static class ThemeColors
{
    // 明亮主题
    public static class LightTheme
    {
        public static readonly Color Primary = SwatchesProvider.Blue.GetAccent(500);
        public static readonly Color PrimaryDark = SwatchesProvider.Blue.GetAccent(700);
        public static readonly Color PrimaryLight = SwatchesProvider.Blue.GetAccent(100);
        
        public static readonly Color Secondary = SwatchesProvider.Orange.GetAccent(500);
        public static readonly Color SecondaryDark = SwatchesProvider.Orange.GetAccent(700);
        public static readonly Color SecondaryLight = SwatchesProvider.Orange.GetAccent(100);
        
        public static readonly Color Background = SwatchesProvider.White.Primary;
        public static readonly Color Surface = SwatchesProvider.Grey.GetAccent(50);
        public static readonly Color OnBackground = SwatchesProvider.Grey.GetAccent(900);
        public static readonly Color OnSurface = SwatchesProvider.Grey.GetAccent(800);
    }
    
    // 暗黑主题
    public static class DarkTheme
    {
        public static readonly Color Primary = SwatchesProvider.Blue.GetAccent(200);
        public static readonly Color PrimaryDark = SwatchesProvider.Blue.GetAccent(400);
        public static readonly Color PrimaryLight = SwatchesProvider.Blue.GetAccent(100);
        
        public static readonly Color Secondary = SwatchesProvider.Orange.GetAccent(200);
        public static readonly Color SecondaryDark = SwatchesProvider.Orange.GetAccent(400);
        public static readonly Color SecondaryLight = SwatchesProvider.Orange.GetAccent(100);
        
        public static readonly Color Background = Color.FromRgb(18, 18, 18);
        public static readonly Color Surface = Color.FromRgb(30, 30, 30);
        public static readonly Color OnBackground = SwatchesProvider.White.Primary;
        public static readonly Color OnSurface = SwatchesProvider.Grey.GetAccent(100);
    }
}
```

## 高级功能

### 1. 动态颜色生成
```csharp
public static class ColorGenerator
{
    // 生成颜色序列
    public static IEnumerable<Color> GenerateColorSequence(int count, double saturation = 0.8, double lightness = 0.5)
    {
        var colors = new List<Color>();
        var hueStep = 360.0 / count;
        
        for (int i = 0; i < count; i++)
        {
            var hue = i * hueStep;
            var color = HslToRgb(hue, saturation, lightness);
            colors.Add(color);
        }
        
        return colors;
    }
    
    // 生成互补色
    public static Color GetComplementaryColor(Color color)
    {
        var hsl = RgbToHsl(color);
        var complementaryHue = (hsl.H + 180) % 360;
        return HslToRgb(complementaryHue, hsl.S, hsl.L);
    }
    
    // 生成类似色
    public static IEnumerable<Color> GetAnalogousColors(Color baseColor, int count = 3, double angle = 30)
    {
        var hsl = RgbToHsl(baseColor);
        var colors = new List<Color> { baseColor };
        
        for (int i = 1; i <= count / 2; i++)
        {
            var hue1 = (hsl.H + i * angle) % 360;
            var hue2 = (hsl.H - i * angle + 360) % 360;
            
            colors.Add(HslToRgb(hue1, hsl.S, hsl.L));
            colors.Add(HslToRgb(hue2, hsl.S, hsl.L));
        }
        
        return colors.Take(count);
    }
}
```

### 2. 颜色插值和渐变
```csharp
public static class ColorInterpolation
{
    // 线性颜色插值
    public static Color Lerp(Color color1, Color color2, double t)
    {
        t = Math.Max(0, Math.Min(1, t)); // 限制在0-1范围内
        
        var r = (byte)(color1.R + (color2.R - color1.R) * t);
        var g = (byte)(color1.G + (color2.G - color1.G) * t);
        var b = (byte)(color1.B + (color2.B - color1.B) * t);
        var a = (byte)(color1.A + (color2.A - color1.A) * t);
        
        return Color.FromArgb(a, r, g, b);
    }
    
    // 创建渐变色序列
    public static IEnumerable<Color> CreateGradient(Color startColor, Color endColor, int steps)
    {
        var colors = new List<Color>();
        
        for (int i = 0; i < steps; i++)
        {
            var t = (double)i / (steps - 1);
            colors.Add(Lerp(startColor, endColor, t));
        }
        
        return colors;
    }
    
    // HSV空间插值（更自然的颜色过渡）
    public static Color LerpHsv(Color color1, Color color2, double t)
    {
        var hsv1 = RgbToHsv(color1);
        var hsv2 = RgbToHsv(color2);
        
        // 处理色调的循环特性
        var hueDiff = hsv2.H - hsv1.H;
        if (Math.Abs(hueDiff) > 180)
        {
            if (hueDiff > 0)
                hsv1.H += 360;
            else
                hsv2.H += 360;
        }
        
        var h = (hsv1.H + (hsv2.H - hsv1.H) * t) % 360;
        var s = hsv1.S + (hsv2.S - hsv1.S) * t;
        var v = hsv1.V + (hsv2.V - hsv1.V) * t;
        
        return HsvToRgb(h, s, v);
    }
}
```

### 3. 无障碍颜色支持
```csharp
public static class AccessibilityColors
{
    // 计算颜色对比度
    public static double CalculateContrast(Color foreground, Color background)
    {
        var l1 = GetRelativeLuminance(foreground);
        var l2 = GetRelativeLuminance(background);
        
        var lighter = Math.Max(l1, l2);
        var darker = Math.Min(l1, l2);
        
        return (lighter + 0.05) / (darker + 0.05);
    }
    
    // 检查是否符合WCAG标准
    public static bool MeetsWCAGStandard(Color foreground, Color background, WCAGLevel level = WCAGLevel.AA)
    {
        var contrast = CalculateContrast(foreground, background);
        
        return level switch
        {
            WCAGLevel.AA => contrast >= 4.5,
            WCAGLevel.AAA => contrast >= 7.0,
            _ => contrast >= 3.0
        };
    }
    
    // 自动调整颜色以满足对比度要求
    public static Color AdjustForContrast(Color foreground, Color background, double targetContrast = 4.5)
    {
        var currentContrast = CalculateContrast(foreground, background);
        
        if (currentContrast >= targetContrast)
            return foreground;
        
        var hsv = RgbToHsv(foreground);
        var backgroundLuminance = GetRelativeLuminance(background);
        
        // 调整明度来满足对比度要求
        if (backgroundLuminance > 0.5)
        {
            // 背景较亮，使前景更暗
            hsv.V = Math.Max(0, hsv.V - 0.1);
        }
        else
        {
            // 背景较暗，使前景更亮
            hsv.V = Math.Min(1, hsv.V + 0.1);
        }
        
        var adjustedColor = HsvToRgb(hsv.H, hsv.S, hsv.V);
        
        // 递归调整直到满足要求
        return CalculateContrast(adjustedColor, background) >= targetContrast 
            ? adjustedColor 
            : AdjustForContrast(adjustedColor, background, targetContrast);
    }
}

public enum WCAGLevel
{
    A,
    AA,
    AAA
}
```

## 使用示例

### 1. 在WPF中使用颜色系统
```xml
<Window x:Class="MainWindow"
        xmlns:colors="clr-namespace:MyQuantDemo.Colors;assembly=MyQuantDemo.Colors">
    
    <Window.Resources>
        <SolidColorBrush x:Key="PrimaryBrush" 
                        Color="{x:Static colors:SwatchesProvider.Blue.Primary}"/>
        <SolidColorBrush x:Key="AccentBrush" 
                        Color="{x:Static colors:SwatchesProvider.Orange.Primary}"/>
        
        <!-- 交易状态颜色 -->
        <SolidColorBrush x:Key="ProfitBrush" 
                        Color="{x:Static colors:TradingColors.ProfitGreen}"/>
        <SolidColorBrush x:Key="LossBrush" 
                        Color="{x:Static colors:TradingColors.LossRed}"/>
    </Window.Resources>
    
    <Grid Background="{StaticResource PrimaryBrush}">
        <TextBlock Text="盈利" Foreground="{StaticResource ProfitBrush}"/>
        <TextBlock Text="亏损" Foreground="{StaticResource LossBrush}"/>
    </Grid>
</Window>
```

### 2. 程序化使用颜色
```csharp
public class ChartRenderer
{
    public void RenderCandlestick(CandlestickData data)
    {
        var color = data.Close > data.Open 
            ? ChartColors.CandleUpColor 
            : ChartColors.CandleDownColor;
        
        // 使用颜色进行渲染
        DrawCandlestick(data, color);
    }
    
    public void ApplyTheme(bool isDarkTheme)
    {
        if (isDarkTheme)
        {
            BackgroundColor = ThemeColors.DarkTheme.Background;
            TextColor = ThemeColors.DarkTheme.OnBackground;
        }
        else
        {
            BackgroundColor = ThemeColors.LightTheme.Background;
            TextColor = ThemeColors.LightTheme.OnBackground;
        }
        
        Invalidate(); // 重绘界面
    }
}
```

## 依赖关系

```
MyQuantDemo.Colors
├── System.Windows.Media (WPF颜色支持)
├── System.Drawing (GDI+颜色支持)
└── System.Linq (颜色查询和筛选)
```

MyQuantDemo.Colors为MyQuantDemo交易系统提供了完整的颜色管理解决方案，确保了整个系统的视觉一致性和用户体验，特别适合需要丰富颜色表现的金融应用程序。