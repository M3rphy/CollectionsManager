using CollectionsManager.Models;
using CollectionsManager.Services;
using CollectionsManager.Views;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    [QueryProperty(nameof(Category), "Category")]
    [QueryProperty(nameof(DeletedItem), "DeletedItem")]
    public partial class CollectionDetailsViewModel : ObservableObject
    {
        private Item deletedItem;
        public Item DeletedItem
        {
            get => deletedItem;
            set
            {
                deletedItem = value;

                if (value != null)
                {
                    Category?.Items?.Remove(value);
                    SortItemsByCondition();
                    if (Category != null)
                    {
                        _ = DataManager.UpdateCategoryAsync(Category);
                    }
                }
            }
        }
        private Category category;
        public Category Category
        {
            get => category;
            set => SetProperty(ref category, value);
        }
        public CollectionDetailsViewModel()
        {
            WeakReferenceMessenger.Default.Register<EditItemMessage>(this, (r, m) =>
            {
                var index = Category.Items.IndexOf(m.OldItem);

                if (index >= 0)
                {
                    Category.Items[index] = m.NewItem;
                }
                SortItemsByCondition();
                    if (Category != null)
                    {
                        _ = DataManager.UpdateCategoryAsync(Category);
                    }

            });
            SortItemsByCondition();

            ItemTappedCommand = new RelayCommand<Item>(OnItemTapped);
            AddItemCommand = new AsyncRelayCommand(AddItem);
            ShowRaportCommand = new AsyncRelayCommand(ShowRaport);
        }
        public IAsyncRelayCommand AddItemCommand { get; }
        public IRelayCommand<Item> ItemTappedCommand { get; }
        public IRelayCommand ShowRaportCommand { get; }
        private async Task AddItem()
        {
            var popup = new AddItemPopup(new AddItemViewModel());
            var result = (Item)await Application.Current.MainPage.ShowPopupAsync(popup);
            var allItemsNames = Category.Items.Select(i => i.Name).ToList();
            if (allItemsNames.Contains(result.Name))
            {
                var confirm = await Application.Current.MainPage.DisplayAlert(
                 "Taki przedmiot już istnieje w kolekcji",
                 "Czy na pewno Chcesz go dodać",
                 "Tak",
                 "Nie");
                if (!confirm)
                    return;
            }
            if (Category == null)
            {
                return;
            }
            if (result == null)
            {
                return;
            }
            Category.Items.Add(result);
            SortItemsByCondition();
            await DataManager.UpdateCategoryAsync(Category);
            OnPropertyChanged(nameof(Category));
        }
        private async void OnItemTapped(Item item)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "Item", item }
            };
            await Shell.Current.GoToAsync(nameof(ItemDetailsPopup), navigationParameter);
        }
        private void SortItemsByCondition()
        {
            if (Category == null || Category.Items == null)
            {
                return;
            }
            var sortedItems = Category.Items.OrderBy(i => i.Condition == "Sprzedany").ToList();
            foreach (var item in sortedItems)
            {
                item.OnConditionChanged();
            }
            Category.Items = new ObservableCollection<Item>(sortedItems);
            OnPropertyChanged(nameof(Category));
        }
        public async Task ShowRaport()
        {
            var popup = new RaportPopup(new RaportViewModel(Category));
            await Application.Current.MainPage.ShowPopupAsync(popup);
        }
    }
}
