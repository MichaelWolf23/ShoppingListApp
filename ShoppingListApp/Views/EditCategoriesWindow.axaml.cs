using Avalonia.Controls;
using Avalonia.Interactivity;
// using ShoppingListApp.ViewModels; // Подключать не обязательно, если DataContext ставится извне

namespace ShoppingListApp.Views
{
    // 1. Класс должен быть public partial и наследоваться от Window
    public partial class EditCategoriesWindow : Window
    {
        public EditCategoriesWindow()
        {
            // 2. Обязательно: загрузка XAML разметки
            InitializeComponent();

            // 3. DataContext обычно устанавливается в том месте, где открывается окно 
            // (в MainWindow.axaml.cs), поэтому здесь создавать ViewModel не нужно.
            // Если вы хотите создавать её здесь, раскомментируйте строку ниже:
            // DataContext = new EditCategoriesViewModel(...); 
        }

        // 4. Обработчик для кнопки "Закрыть" (чистая логика UI)
        // В XAML у кнопки должно быть: Click="CloseButton_Click"
        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}