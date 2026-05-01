using System.Windows;
namespace MyQuantDemo.Dock.Controls
{
    interface IOverlayWindowDropTarget
    {
        Rect ScreenDetectionArea { get; }
        OverlayWindowDropTargetType Type { get; }
    }
}