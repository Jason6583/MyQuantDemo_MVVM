namespace MyQuantDemo.Dock.Layout
{
    public interface ILayoutPanelElement : ILayoutElement
    {
        bool IsVisible { get; }
    }
}