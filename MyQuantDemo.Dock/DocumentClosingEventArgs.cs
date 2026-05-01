using System.ComponentModel;
using MyQuantDemo.Dock.Layout;

namespace MyQuantDemo.Dock
{
    public class DocumentClosingEventArgs : CancelEventArgs
    {
        public DocumentClosingEventArgs(LayoutDocument document)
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