using ShoppingListApp.Models;
// Уберите using System.ComponentModel, если есть, так как наследуемся от ViewModelBase

namespace ShoppingListApp.ViewModels
{
    // Наследуемся от ViewModelBase (Урок 6)
    public class ProductViewModel : ViewModelBase
    {
        private readonly Product _model;

        public ProductViewModel(Product model)
        {
            _model = model;
        }

        public string Name
        {
            get => _model.Name;
            set
            {
                if (_model.Name != value)
                {
                    _model.Name = value;
                    RaisePropertyChanged(); // Используем метод из базового класса
                }
            }
        }

        public decimal Price
        {
            get => _model.Price;
            set
            {
                if (_model.Price != value)
                {
                    _model.Price = value;
                    RaisePropertyChanged();
                }
            }
        }

        public bool IsPurchased
        {
            get => _model.IsPurchased;
            set
            {
                if (_model.IsPurchased != value)
                {
                    _model.IsPurchased = value;
                    RaisePropertyChanged();
                    // Уведомляем, что свойство изменилось (для пересчета суммы в родителе)
                    RaisePropertyChanged(nameof(IsPurchased));
                }
            }
        }

        public bool IsImportant
        {
            get => _model.IsImportant;
            set
            {
                if (_model.IsImportant != value)
                {
                    _model.IsImportant = value;
                    RaisePropertyChanged();
                }
            }
        }

        // УДАЛИТЕ отсюда объявление event PropertyChanged и метод RaisePropertyChanged, 
        // они уже есть в ViewModelBase!
    }
}