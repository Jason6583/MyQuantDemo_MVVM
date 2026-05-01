namespace MyQuantDemo.Dock.Layout
{
    interface ILayoutPreviousContainer
    {
        ILayoutContainer PreviousContainer { get; set; }
        string PreviousContainerId { get; set; }
    }
}