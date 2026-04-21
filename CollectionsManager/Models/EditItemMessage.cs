using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    public class EditItemMessage
    {
        public Item OldItem { get; }
        public Item NewItem { get; }

        public EditItemMessage(Item oldItem, Item newItem)
        {
            OldItem = oldItem;
            NewItem = newItem;
        }
    }
}
