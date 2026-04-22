using CollectionsManager.Models;
using CollectionsManager.Services;
using CollectionsManager.Views;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CollectionsManager.ViewModels
{
    internal class CategoriesViewModel
    {
        public ObservableCollection<Category> Categories { get; set; } 

        public CategoriesViewModel()
        {
            Categories = new ObservableCollection<Category>();
            _ = LoadDataAsync();
            Debug.WriteLine("Ścieżka Pliku"+DataManager.GetFilePath());
            ShowNewCategorySheet = new AsyncRelayCommand(ShowNewCategorySheetAsync);
            CategoryTappedCommand = new RelayCommand<Category>(OnCategoryTapped);
        }
        public IAsyncRelayCommand ShowNewCategorySheet { get; }
        public IRelayCommand<Category> CategoryTappedCommand { get; }
        public async Task ShowNewCategorySheetAsync()
        {
            string result = await Application.Current.MainPage.DisplayPromptAsync("Nowa Kolekcja", "Jak chcesz ją nazwać?");
            if (result == null || result == "")
            {
                return;
            }
            Categories.Add(new Category { Name = result });
            await DataManager.SaveAsync(Categories);
        }   

        private async void OnCategoryTapped(Category category)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "Category", category }
            };
            await Shell.Current.GoToAsync(nameof(CollectionPage) , navigationParameter);
        }
        private async Task LoadDataAsync()
        {
            var data = await DataManager.LoadAsync();

            Categories.Clear();

            foreach (var item in data)
                Categories.Add(item);
        }
    }
}
