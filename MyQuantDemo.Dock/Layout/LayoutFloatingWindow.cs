using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace MyQuantDemo.Dock.Layout
{
    [Serializable]
    public abstract class LayoutFloatingWindow : LayoutElement, ILayoutContainer, IXmlSerializable
    {
        public LayoutFloatingWindow()
        {

        }
        public abstract IEnumerable<ILayoutElement> Children { get; }
        public abstract void RemoveChild(ILayoutElement element);
        public abstract void ReplaceChild(ILayoutElement oldElement, ILayoutElement newElement);
        public abstract int ChildrenCount { get; }
        public abstract bool IsValid { get; }
        public XmlSchema GetSchema()
        {
            return null;
        }
        public abstract void ReadXml(XmlReader reader);
        public virtual void WriteXml(XmlWriter writer)
        {
            foreach (var child in Children)
            {
                var type = child.GetType();
                var serializer = new XmlSerializer(type);
                serializer.Serialize(writer, child);
            }
        }
    }
}
