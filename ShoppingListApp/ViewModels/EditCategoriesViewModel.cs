using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Input;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp.ViewModels
{
    public class EditCategoriesViewModel : ViewModelBase
    {
        private readonly ObservableCollection<CategoryViewModel> _categories;
        private CategoryViewModel? _selectedCategory;

        public ObservableCollection<CategoryViewModel> Categories { get; }

        public CategoryViewModel? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        // Команды
        public RelayCommand AddCategoryCommand { get; }
        public RelayCommand RemoveCategoryCommand { get; }

        public EditCategoriesViewModel(ObservableCollection<CategoryViewModel> categories)
        {
            _categories = categories;
            Categories = categories;

            // Инициализация команд (Урок 6 - Commands)
            AddCategoryCommand = new RelayCommand(AddCategory, CanAddCategory);
            RemoveCategoryCommand = new RelayCommand(RemoveCategory, CanRemoveCategory);
        }

        // Можно ли добавить категорию (всегда true, но можно добавить валидацию)
        private bool CanAddCategory(object? parameter) => true;

        // Можно ли удалить категорию (только если что-то выбрано)
        private bool CanRemoveCategory(object? parameter) => SelectedCategory != null;

        private void AddCategory(object? parameter)
        {
            // Создаём новую категорию с уникальным именем
            string newCategoryName = "Новая категория";
            int counter = 1;

            // Проверяем, чтобы имя было уникальным
            while (Categories.Any(c => c.Name == newCategoryName))
            {
                counter++;
                newCategoryName = $"Новая категория {counter}";
            }

            var newCategory = new CategoryViewModel(newCategoryName);
            Categories.Add(newCategory);

            // Выбираем newly созданную категорию
            SelectedCategory = newCategory;

            // Обновляем состояние команд
            RaiseCanExecuteChanged();
        }

        private void RemoveCategory(object? parameter)
        {
            if (SelectedCategory != null)
            {
                Categories.Remove(SelectedCategory);
                SelectedCategory = null;

                // Обновляем состояние команд
                RaiseCanExecuteChanged();
            }
        }

        // Метод для обновления состояния CanExecute у команд
        private void RaiseCanExecuteChanged()
        {
            (AddCategoryCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RemoveCategoryCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        // Переопределяем SetProperty для обновления команд при изменении SelectedCategory
        protected override bool SetProperty<T>(ref T field, T value, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            bool result = base.SetProperty(ref field, value, propertyName);

            // Если изменилось SelectedCategory, обновляем доступность команд
            if (propertyName == nameof(SelectedCategory))
            {
                RaiseCanExecuteChanged();
            }

            return result;
        }
    }
}