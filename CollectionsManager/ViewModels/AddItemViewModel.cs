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
        private string imagePath;
        public string ImagePath
        {
            get => imagePath;
            set => SetProperty(ref imagePath, value);
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public ObservableCollection<string> Condition { get; set; } = new()
        {
            "Nowy",
            "Użyty",
            "Na sprzedaż",
            "Sprzedany",
            "Chce kupić"
        };
        private string selectedCondition;
        public string SelectedCondition
        {
            get => selectedCondition;
            set => selectedCondition = value;
        }
        public int Price { get; set; }
        public int Rating { get; set; }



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
