using CollectionsManager.Models;
using CollectionsManager.Views;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    [QueryProperty(nameof(Item), "Item")]
    public partial class ItemDetailsViewModel : ObservableObject
    {
        private Item item;
        public Item Item
        {
            get => item;
            set => SetProperty(ref item, value);
        }
        public ItemDetailsViewModel()
        {
            EditItemCommand = new RelayCommand(EditItem);
            DeleteItemCommand = new AsyncRelayCommand(DeleteItem);
        }
        public IRelayCommand EditItemCommand { get; }
        public IRelayCommand DeleteItemCommand{ get; }
        private async void EditItem()
        {
            var popup = new AddItemPopup(new AddItemViewModel(Item));
            var result = (Item)await Application.Current.MainPage.ShowPopupAsync(popup);
            if (result == null)
            {
                return;
            }
           
            WeakReferenceMessenger.Default.Send(
                new EditItemMessage(Item, result)
            );
            Item.Name = result.Name;
            Item.Description = result.Description;
            Item.Condition = result.Condition;
            Item.Price = result.Price;
            Item.Rating = result.Rating;
            Item.ImagePath = result.ImagePath;
            OnPropertyChanged(nameof(Item));

        }
        public async Task DeleteItem()
        {
            var confirm = await Application.Current.MainPage.DisplayAlert(
                 "Potwierdzenie",
                 "Czy na pewno chcesz usunąć ten przedmiot?",
                 "Tak",
                 "Nie");
            if (confirm)
            {
                await Shell.Current.GoToAsync("..", new Dictionary<string, object>
                {
                    { "DeletedItem", Item }
                });
            }

        }

    }
}
