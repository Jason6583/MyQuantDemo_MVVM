using System.Windows;
using System.Windows.Controls;
namespace MyQuantDemo.Controls.DragDrop.Utilities
{
    public static class TreeViewItemExtensions
    {
        public static Size GetHeaderSize(this TreeViewItem item)
        {
            if (item == null)
            {
                return Size.Empty;
            }
            var header = GetHeaderControl(item);
            return header != null ? new Size(header.ActualWidth, header.ActualHeight) : item.RenderSize;
        }
        public static FrameworkElement GetHeaderControl(this TreeViewItem item)
        {
            return item?.Template?.FindName("PART_Header", item) as FrameworkElement;
        }
    }
}