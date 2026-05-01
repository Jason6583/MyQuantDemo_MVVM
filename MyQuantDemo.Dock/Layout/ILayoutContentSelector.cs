namespace MyQuantDemo.Dock.Layout
{
    public interface ILayoutContentSelector
    {
        int SelectedContentIndex { get; set; }
        int IndexOf(LayoutContent content);
        LayoutContent SelectedContent { get; }
    }
}