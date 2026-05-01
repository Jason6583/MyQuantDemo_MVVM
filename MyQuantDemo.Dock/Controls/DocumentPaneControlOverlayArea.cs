using System.Windows;
namespace MyQuantDemo.Dock.Controls
{
    public class DocumentPaneControlOverlayArea : OverlayArea
    {
        internal DocumentPaneControlOverlayArea(
            IOverlayWindow overlayWindow,
            LayoutDocumentPaneControl documentPaneControl)
            : base(overlayWindow)
        {
            _documentPaneControl = documentPaneControl;
            base.SetScreenDetectionArea(new Rect(
                _documentPaneControl.PointToScreenDPI(new Point()),
                _documentPaneControl.TransformActualSizeToAncestor()));
        }
        LayoutDocumentPaneControl _documentPaneControl;
    }
}