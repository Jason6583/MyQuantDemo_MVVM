using System.Windows.Controls;

namespace MyQuantDemo.Dock.Layout
{
    public interface ILayoutOrientableGroup : ILayoutGroup
    {
        Orientation Orientation { get; set; }
    }
}