using System.Windows.Controls;
using System.Windows.Data;
namespace MyQuantDemo.Dock.Controls
{
    public class ContextMenuEx : ContextMenu
    {
        static ContextMenuEx()
        {
        }
        public ContextMenuEx()
        {

        }
        protected override System.Windows.DependencyObject GetContainerForItemOverride()
        {
            return new MenuItemEx();
        }
        protected override void OnOpened(System.Windows.RoutedEventArgs e)
        {
            BindingOperations.GetBindingExpression(this, ItemsSourceProperty).UpdateTarget();
            base.OnOpened(e);
        }
    }
}