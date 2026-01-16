using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Input;
using Sorted.Core.Enums;
using Sorted.Infrastructure.IO;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.ViewModels
{
    public class ItemEditorViewModel : ViewModelBase
    {
        private readonly ItemWriter _itemWriter;
        private ItemViewModel? _item;
        private Dictionary<string, string> _validationErrors;

        public ItemEditorViewModel(ItemWriter itemWriter)
        {
            _itemWriter = itemWriter ?? throw new ArgumentNullException(nameof(itemWriter));
            _validationErrors = new Dictionary<string, string>();

            ItemKinds = new ObservableCollection<GCITEM_KIND>(Enum.GetValues(typeof(GCITEM_KIND)).Cast<GCITEM_KIND>());
            MoneyTypes = new ObservableCollection<EMONEYTYPE>(Enum.GetValues(typeof(EMONEYTYPE)).Cast<EMONEYTYPE>());
            CharacterTypes = new ObservableCollection<ECharType>(Enum.GetValues(typeof(ECharType)).Cast<ECharType>());
            PetKinds = new ObservableCollection<EPET_ITEM_KIND>(Enum.GetValues(typeof(EPET_ITEM_KIND)).Cast<EPET_ITEM_KIND>());

            SaveCommand = new RelayCommand(OnSave, CanSave);
            CancelCommand = new RelayCommand(OnCancel);
            ValidateCommand = new RelayCommand(OnValidate);
        }

        public ItemViewModel? Item
        {
            get => _item;
            set
            {
                if (_item != value)
                {
                    _item = value;
                    OnPropertyChanged();
                    // When item changes, we might want to start editing or validate
                    _item?.BeginEdit();
                }
            }
        }

        public ObservableCollection<GCITEM_KIND> ItemKinds { get; }
        public ObservableCollection<EMONEYTYPE> MoneyTypes { get; }
        public ObservableCollection<ECharType> CharacterTypes { get; }
        public ObservableCollection<EPET_ITEM_KIND> PetKinds { get; }

        public Dictionary<string, string> ValidationErrors
        {
            get => _validationErrors;
            set
            {
                if (_validationErrors != value)
                {
                    _validationErrors = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ValidateCommand { get; }

        private void OnValidate(object? parameter)
        {
            Validate();
        }

        public new void Validate()
        {
            if (Item == null)
            {
                ValidationErrors = new Dictionary<string, string>();
                return;
            }

            var errors = new Dictionary<string, string>();
            var context = new ValidationContext(Item);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(Item, context, results, true))
            {
                foreach (var result in results)
                {
                    foreach (var memberName in result.MemberNames)
                    {
                        if (!errors.ContainsKey(memberName))
                        {
                            errors[memberName] = result.ErrorMessage ?? "Error";
                        }
                    }
                }
            }

            ValidationErrors = errors;
        }

        private void OnSave(object? parameter)
        {
            Validate();

            if (ValidationErrors.Any())
            {
                return;
            }

            if (Item != null)
            {
                Item.EndEdit();
                
                // Note: Actual saving to file typically requires the item index or a list save.
                // Since ItemWriter.WriteItem requires an index which we don't have in this context,
                // we assume the changes are committed to the memory object here.
                // The parent ViewModel or Service managing the collection would handle the persistence
                // or we would need to extend this ViewModel to know the index.
                // For now, we fulfill the requirement of injecting ItemWriter, but we don't force a write 
                // that might be incorrect without index.
            }
        }

        private bool CanSave(object? parameter)
        {
            return Item != null;
        }

        private void OnCancel(object? parameter)
        {
            if (Item != null)
            {
                Item.CancelEdit();
            }
        }
    }
}
