using MyQuantDemo.Dock.Layout;

namespace MyQuantDemo.Dock
{
    class LayoutEventArgs : EventArgs
    {
        public LayoutEventArgs(LayoutRoot layoutRoot)
        {
            LayoutRoot = layoutRoot;
        }
        public LayoutRoot LayoutRoot
        {
            get;
            private set;
        }
    }
}