using CollectionsManager.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    public class AddItemViewModel : ObservableObject
    {
        private Item _item = new Item();
        public string ImagePath 
        { 
            get =>_item.ImagePath;
            set
            {
                if (_item.ImagePath != value)
                {
                    _item.ImagePath = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Name
        {
            get => _item.Name;
            set
            {
                if (_item.Name != value)
                {
                    _item.Name = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Description
        {
            get => _item.Description;
            set
            {
                if (_item.Description != value)
                {
                    _item.Description = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<string> Condition { get; set; } = new()
        {
            "Nowy",
            "Użyty",
            "Na sprzedaż",
            "Sprzedany",
            "Chce kupić"
        };
        public string SelectedCondition
        {
            get => _item.Condition;
            set
            {
                if (_item.Condition != value)
                {
                    _item.Condition = value;
                    OnPropertyChanged();
                }
            }
        }
        public int Price
        {
            get => _item.Price;
            set
            {
                if (_item.Price != value)
                {
                    _item.Price = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Rating
        {
            
                get => _item.Rating;
                set
            {
                    if (_item.Rating != value)
                    {
                        _item.Rating = value;
                        OnPropertyChanged();
                    }
                }
            
        }



        public Action<object> CloseAction { get; set; }
        public AddItemViewModel(Item item)
        {
            ImagePath = item.ImagePath;
            Name = item.Name;
            Description = item.Description;
            SelectedCondition = item.Condition;
            Price = item.Price;
            Rating = item.Rating;
            SaveItemCommand = new RelayCommand(SaveItem);
            PostImageCommand = new AsyncRelayCommand(PostImage);

        }
        public AddItemViewModel()
        {
            ImagePath = "";
            Name = "";
            Description = "";
            SelectedCondition = Condition.FirstOrDefault();
            Price = 0;
            Rating = 0;
            SaveItemCommand = new RelayCommand(SaveItem);
            PostImageCommand = new AsyncRelayCommand(PostImage);
        }
        public IRelayCommand SaveItemCommand { get; }
        public IRelayCommand PostImageCommand { get; }
        public async void SaveItem()
        {
            Debug.WriteLine($"Price: {Price} {Price.GetType()}, Rating: {Rating} {Rating.GetType()}");
            if (Price < 0 )
            {
                Price = 0;
            }
            if (Rating < 0)
            {
                Rating = 0;
            } else if (Rating > 10)
            {
                Rating = 10;
            }
            if (SelectedCondition == null) {
                SelectedCondition = Condition.FirstOrDefault();
            }
            if(Name == null|| Name == "")
            {
                Name = "Brak nazwy";
            }
            Debug.WriteLine($"Selected photo path: {ImagePath}");

            CloseAction?.Invoke(new Item(Name, Description, SelectedCondition, Price, Rating, ImagePath));
        }
        public async Task PostImage()
        {
            try
            {
                var photo = await MediaPicker.Default.PickPhotoAsync();
                if (photo != null)
                {
                    byte[] fileBytes = File.ReadAllBytes(photo.FullPath);
                    ImagePath = Convert.ToBase64String(fileBytes);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error picking photo: {ex.Message}");
            }
        }
        
    }
}
