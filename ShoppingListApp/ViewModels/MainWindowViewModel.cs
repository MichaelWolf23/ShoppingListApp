using Avalonia.Threading;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace ShoppingListApp.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<CategoryViewModel> Categories { get; }

        private decimal _totalPrice;
        public decimal TotalPrice
        {
            get => _totalPrice;
            set => SetProperty(ref _totalPrice, value);
        }

        // Команды
        public RelayCommand AddProductCommand { get; }
        public RelayCommand OpenCategoriesCommand { get; }

        public MainWindowViewModel()
        {
            Categories = new ObservableCollection<CategoryViewModel>
            {
                new CategoryViewModel("Молочное"),
                new CategoryViewModel("Овощи"),
                new CategoryViewModel("Хлеб")
            };

            // Подписка на изменения в категориях для пересчета общей суммы
            Categories.CollectionChanged += (s, e) => RecalculateTotal();
            foreach (var cat in Categories)
                cat.PropertyChanged += (s, e) => RecalculateTotal();

            AddProductCommand = new RelayCommand(AddProduct);
            OpenCategoriesCommand = new RelayCommand(OpenCategories);
        }

        private void RecalculateTotal()
        {
            // Сумма только купленных товаров (чек)
            TotalPrice = Categories.Sum(c => c.Products.Sum(p => p.IsPurchased ? p.Price : 0));
            RaisePropertyChanged(nameof(TotalPrice));
        }

        private void AddProduct(object? param)
        {
            // В реальном проекте здесь открытие диалога добавления
            // Для примера добавим в первую категорию
            if (Categories.Count > 0)
            {
                var newProduct = new ProductViewModel(new Models.Product
                {
                    Name = "Новый товар",
                    Price = 100,
                    IsPurchased = false
                });
                Categories[0].Products.Add(newProduct);
            }
        }

        private void OpenCategories(object? param)
        {
            // Логика открытия окна редактирования категорий
            // В Avalonia открытие окон часто выносят в сервис, но для простоты можно сделать через событие или передачу действия
            // Здесь мы просто вызываем событие, которое обработает View (Урок 6 - разделение ответственности)
            RequestShowCategories?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler? RequestShowCategories;
    }
}