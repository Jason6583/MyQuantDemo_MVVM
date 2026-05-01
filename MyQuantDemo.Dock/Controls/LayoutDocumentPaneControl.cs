using System.Windows;
using MyQuantDemo.Dock.Layout;
using System.Windows.Data;
using System.Windows.Controls;

namespace MyQuantDemo.Dock.Controls
{
    public class LayoutDocumentPaneControl : TabControl, ILayoutControl//, ILogicalChildrenContainer
    {
        static LayoutDocumentPaneControl()
        {
            FocusableProperty.OverrideMetadata(typeof(LayoutDocumentPaneControl), new FrameworkPropertyMetadata(false));
        }
        internal LayoutDocumentPaneControl(LayoutDocumentPane model)
        {
            if (model == null)
                throw new ArgumentNullException("model");

            _model = model;
            SetBinding(ItemsSourceProperty, new Binding("Model.Children") { Source = this });
            SetBinding(FlowDirectionProperty, new Binding("Model.Root.Manager.FlowDirection") { Source = this });

            this.LayoutUpdated += new EventHandler(OnLayoutUpdated);
        }
        void OnLayoutUpdated(object sender, EventArgs e)
        {
            var modelWithAtcualSize = _model as ILayoutPositionableElementWithActualSize;
            modelWithAtcualSize.ActualWidth = ActualWidth;
            modelWithAtcualSize.ActualHeight = ActualHeight;
        }
        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            try
            {
                base.OnSelectionChanged(e);
                if (_model.SelectedContent != null)
                    _model.SelectedContent.IsActive = true;
            }
            catch (Exception)
            {
                Console.WriteLine("OnSelectionChanged error");
            }
        }
        List<object> _logicalChildren = new List<object>();
        protected override System.Collections.IEnumerator LogicalChildren
        {
            get
            {
                return _logicalChildren.GetEnumerator();
            }
        }
        LayoutDocumentPane _model;
        public ILayoutElement Model
        {
            get
            {
                return _model;
            }
        }
        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!e.Handled && _model.SelectedContent != null)
                _model.SelectedContent.IsActive = true;
        }
        protected override void OnMouseRightButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonDown(e);
            if (!e.Handled && _model.SelectedContent != null)
                _model.SelectedContent.IsActive = true;

        }
    }
}
