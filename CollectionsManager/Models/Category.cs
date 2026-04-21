using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    public class Category 
    {
        public required string Name { get; set; }
        public ObservableCollection<Item> Items { get; set; } = new();
    }
}
