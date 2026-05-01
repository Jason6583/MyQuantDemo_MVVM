using System.Collections;
using System.Collections.ObjectModel;

namespace MyQuantDemo.Controls.Common
{
    /// <summary>
    /// Implements a collection of objects.
    /// </summary>
    /// <remarks>
    /// ObjectCollection is intended to simplify the task of populating an
    /// ItemsSource property in XAML.
    /// </remarks>
    public partial class ObjectCollection : Collection<object>
    {
        /// <summary>
        /// Initializes a new instance of the ObjectCollection class.
        /// </summary>
        public ObjectCollection()
        {
        }
        /// <summary>
        /// Initializes a new instance of the ObjectCollection class.
        /// </summary>
        /// <param name="collection">The collection whose elements are copied to the new ObjectCollection.</param>
        public ObjectCollection(IEnumerable collection)
        {
            foreach (object obj in collection)
            {
                Add(obj);
            }
        }
    }
}
