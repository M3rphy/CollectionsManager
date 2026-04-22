using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.Models
{
    public class Item : ObservableObject
    {
        private string _name;
        public string Name 
        { 
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string Description { get; set; }
        public string Condition { get; set; }
        public int Price { get; set; }
        public int Rating { get; set; }

        private string _imagePath;
        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged(nameof(ImagePath));
            }
        }

        public bool IsSold =>
        Condition == "Sprzedany" ? true : false;
        public void OnConditionChanged()
        {
            OnPropertyChanged(nameof(IsSold));
        }

        public Item(string name= "", string description = "", string condition = "", int price = 0, int rating = 0, string imagePath = "")
        {
            Name = name;
            Description = description;
            Condition = condition;
            Price = price;
            Rating = rating;
            ImagePath = imagePath;
        }
    }
    
}
