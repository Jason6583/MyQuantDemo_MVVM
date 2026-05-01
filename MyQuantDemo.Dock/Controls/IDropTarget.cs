using System.Windows;
using System.Windows.Media;
using MyQuantDemo.Dock.Layout;

namespace MyQuantDemo.Dock.Controls
{
    internal interface IDropTarget
    {
        Geometry GetPreviewPath(OverlayWindow overlayWindow, LayoutFloatingWindow floatingWindow);
        bool HitTest(Point dragPoint);
        DropTargetType Type { get; }
        void Drop(LayoutFloatingWindow floatingWindow);
        void DragEnter();
        void DragLeave();
    }
}