using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Sorted.Application.Interfaces;
using Sorted.Application.Models;
using Sorted.Core.Interfaces;
using Sorted.Core.Entities;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly ISearchService _searchService;
        private readonly IFileRepository _fileRepository;

        private ObservableCollection<ItemViewModel> _items;
        private ObservableCollection<ItemViewModel> _filteredItems;
        private SearchCriteria _currentSearchCriteria;
        private bool _isLoading;
        private string _statusMessage;
        private int _itemCount;

        public MainWindowViewModel(ISearchService searchService, IFileRepository fileRepository)
        {
            _searchService = searchService ?? throw new ArgumentNullException(nameof(searchService));
            _fileRepository = fileRepository ?? throw new ArgumentNullException(nameof(fileRepository));

            _items = new ObservableCollection<ItemViewModel>();
            _filteredItems = new ObservableCollection<ItemViewModel>();
            _currentSearchCriteria = new SearchCriteria();
            _statusMessage = "Ready";

            OpenFileCommand = new AsyncRelayCommand(OpenFileAsync);
            RefreshCommand = new AsyncRelayCommand(RefreshAsync);
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            EditItemCommand = new RelayCommand(EditItem);
            OpenDatabaseToolsCommand = new RelayCommand(OpenDatabaseTools);
        }

        public ObservableCollection<ItemViewModel> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        public ObservableCollection<ItemViewModel> FilteredItems
        {
            get => _filteredItems;
            set => SetProperty(ref _filteredItems, value);
        }

        public SearchCriteria CurrentSearchCriteria
        {
            get => _currentSearchCriteria;
            set => SetProperty(ref _currentSearchCriteria, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public int ItemCount
        {
            get => _itemCount;
            set => SetProperty(ref _itemCount, value);
        }

        public ICommand OpenFileCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand EditItemCommand { get; }
        public ICommand OpenDatabaseToolsCommand { get; }

        private async Task OpenFileAsync(object? parameter)
        {
            try
            {
                StatusMessage = "Opening file...";
                // TODO: Implement file dialog service to get path
                await Task.CompletedTask;
                StatusMessage = "File opened.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error opening file: {ex.Message}";
            }
        }

        private async Task RefreshAsync(object? parameter)
        {
            try
            {
                StatusMessage = "Refreshing...";
                await SearchAsync(null);
                StatusMessage = "Refreshed.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error refreshing: {ex.Message}";
            }
        }

        private async Task SearchAsync(object? parameter)
        {
            // If items are null, nothing to search
            if (_items == null) return;

            try
            {
                IsLoading = true;
                StatusMessage = "Searching...";

                // Map ItemViewModel to IItem for service call
                var sourceItems = _items.Select(vm => vm.Item);
                
                var results = await _searchService.SearchAsync(sourceItems, CurrentSearchCriteria);
                
                var resultViewModels = new List<ItemViewModel>();
                foreach (var itemInterface in results)
                {
                     if (itemInterface is Item item)
                     {
                        // Attempt to find existing VM to preserve state
                        // Note: This relies on GoodsID being unique.
                        var vm = _items.FirstOrDefault(x => x.Item.dwGoodsID == item.dwGoodsID);
                        if (vm != null)
                            resultViewModels.Add(vm);
                        else
                            resultViewModels.Add(new ItemViewModel(item));
                     }
                }

                FilteredItems = new ObservableCollection<ItemViewModel>(resultViewModels);
                ItemCount = FilteredItems.Count;
                StatusMessage = $"Found {ItemCount} items.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Search error: {ex.Message}";
                FilteredItems = new ObservableCollection<ItemViewModel>();
                ItemCount = 0;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void EditItem(object? parameter)
        {
            if (parameter is ItemViewModel itemVm)
            {
                StatusMessage = $"Editing item: {itemVm.GoodsId}";
                // TODO: Implement editing logic / dialog
            }
        }

        private void OpenDatabaseTools(object? parameter)
        {
            StatusMessage = "Opening Database Tools...";
            // TODO: Implement database tools logic / window
        }
    }
}
