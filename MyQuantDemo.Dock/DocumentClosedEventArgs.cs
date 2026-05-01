using MyQuantDemo.Dock.Layout;

namespace MyQuantDemo.Dock
{
    public class DocumentClosedEventArgs : EventArgs
    {
        public DocumentClosedEventArgs(LayoutDocument document)
        {
            Document = document;
        }
        public LayoutDocument Document
        {
            get;
            private set;
        }
    }
}