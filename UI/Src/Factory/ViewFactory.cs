using System;
using System.Windows.Forms;
using Sorted.UI.Views;

namespace Sorted.UI.Factory
{
    public class ViewFactory
    {
        public static Form CreateSortEditor()
        {
            return new SortEditor();
        }

        public static Form CreateItemEditor(Core.Entities.Item item)
        {
            return new ItemEditor(item);
        }

        // Add other views if needed
    }
}
