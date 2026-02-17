using Avalonia.Controls;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();

            // Подписка на событие открытия окна категорий
            if (DataContext is MainWindowViewModel vm)
            {
                vm.RequestShowCategories += (s, e) =>
                {
                    var win = new EditCategoriesWindow();
                    win.DataContext = new EditCategoriesViewModel(vm.Categories);
                    win.Show(this);
                };
            }
        }
    }
}