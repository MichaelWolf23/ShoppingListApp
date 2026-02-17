using ShoppingListApp.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace ShoppingListApp.ViewModels
{
    public class CategoryViewModel : ViewModelBase
    {
        public string Name { get; set; }
        public ObservableCollection<ProductViewModel> Products { get; }

        public CategoryViewModel(string name)
        {
            Name = name;
            Products = new ObservableCollection<ProductViewModel>();
            Products.CollectionChanged += (s, e) => RaisePropertyChanged(nameof(TotalCategoryPrice));
        }

        public decimal TotalCategoryPrice =>
            Products.Sum(p => p.IsPurchased ? p.Price : 0);
    }
}