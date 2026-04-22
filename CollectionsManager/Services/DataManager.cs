using CollectionsManager.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CollectionsManager.Services
{
    public class DataManager : ObservableObject
    {
        private static readonly string FilePath =
       Path.Combine(FileSystem.AppDataDirectory, "data.txt");
        public static string GetFilePath()
        {
                       return FilePath;
        }
        public static async Task SaveAsync(ObservableCollection<Category> categories)
        {
            var sb = new StringBuilder();

            foreach (var category in categories)
            {
                sb.AppendLine($"#CATEGORY|{category.Name}");

                foreach (var item in category.Items)
                {
                    sb.AppendLine($"ITEM|{item.Name.Replace("|", "\\|") ?? ""}|{item.Description.Replace("|", "\\|") ?? ""}|{item.Condition}|{item.Price}|{item.Rating}|{item.ImagePath.Replace("|", "\\|") ?? ""}");
                }
            }

            await File.WriteAllTextAsync(FilePath, sb.ToString());
        }
        public static async Task<ObservableCollection<Category>> LoadAsync()
        {
            var categories = new ObservableCollection<Category>();

            if (!File.Exists(FilePath))
                return categories;

            var lines = await File.ReadAllLinesAsync(FilePath);

            Category currentCategory = null;

            foreach (var line in lines)
            {
                if (line.StartsWith("#CATEGORY"))
                {
                    var name = line.Split('|')[1];
                    currentCategory = new Category { Name = name };
                    categories.Add(currentCategory);
                }
                else if (line.StartsWith("ITEM") && currentCategory != null)
                {
                    var parts = line.Split('|');

                    var item = new Item(
                        parts[1].Replace("\\|", "|") ?? "",
                        parts[2].Replace("\\|", "|") ?? "",
                        parts[3],
                        int.Parse(parts[4]),
                        int.Parse(parts[5]),
                        parts[6].Replace("\\|", "|") ?? ""
                    );

                    currentCategory.Items.Add(item);
                }
            }

            return categories;
        }
        public static async Task UpdateCategoryAsync(Category updatedCategory)
        {
            if (!File.Exists(FilePath))
                return;

            var categories = await LoadAsync();

            var index = categories.ToList().FindIndex(c => c.Name == updatedCategory.Name);

            if (index >= 0)
            {
                categories[index] = updatedCategory;
                await SaveAsync(categories);
            }
        }

    }
}
