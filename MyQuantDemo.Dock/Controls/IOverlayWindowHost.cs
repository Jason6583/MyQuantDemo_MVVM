using System.Collections.Generic;
using System.Windows;

namespace MyQuantDemo.Dock.Controls
{
    internal interface IOverlayWindowHost
    {
        bool HitTest(Point dragPoint);
        IOverlayWindow ShowOverlayWindow(LayoutFloatingWindowControl draggingWindow);
        void HideOverlayWindow();
        IEnumerable<IDropArea> GetDropAreas(LayoutFloatingWindowControl draggingWindow);
        DockingManager Manager { get; }
    }
}