using System.Collections.Generic;

namespace ShoppingListApp.Models
{
    public class Category
    {
        public string Name { get; set; } = "";

        // Коллекция продуктов в модели может быть простой List
        // ObservableCollection используется только в ViewModel для UI
        public List<Product> Products { get; set; } = new List<Product>();

        // Конструктор по умолчанию
        public Category()
        {
        }

        // Конструктор с именем категории
        public Category(string name)
        {
            Name = name;
        }
    }
}