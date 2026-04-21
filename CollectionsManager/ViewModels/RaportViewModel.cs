using CollectionsManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    public class RaportViewModel
    {
        private Category _category;
        public string RaportText {  get; set; }
        public RaportViewModel(Category category) 
        {
            _category = category;
            GenerateRaport();
        }

        public RaportViewModel()
        {

        }
        private void GenerateRaport()
        {
            var totalItems = _category.Items.Count;
            var soldItems = _category.Items.Count(i => i.IsSold);
            var wantToSellItems = _category.Items.Count(i => i.Condition == "Na sprzedaż");
            RaportText = $"Raport dla kolekcji: {_category.Name}\n" +
                         $"Łączna liczba przedmiotów: {totalItems}\n" +
                         $"Liczba sprzedanych przedmiotów: {soldItems}\n" +
                         $"Liczba przedmiotów na sprzedaż: {wantToSellItems}";
        }
    }
}
