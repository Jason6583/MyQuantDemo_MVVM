namespace MyQuantDemo.Controls.DragDrop
{
    public interface IDropTarget
    {
        void DragOver(IDropInfo dropInfo);
        void Drop(IDropInfo dropInfo);
    }
}