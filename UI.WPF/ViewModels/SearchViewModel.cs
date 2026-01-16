using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Threading;
using Sorted.Application.Interfaces;
using Sorted.Application.Models;
using Sorted.Core.Enums;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        private readonly ISearchService _searchService;
        private SearchType _selectedSearchType;
        private string _searchTerm = string.Empty;
        private ECharType? _selectedCharacter;
        private Timer? _debounceTimer;
        private const int DebounceDelay = 500;

        public SearchViewModel(ISearchService searchService)
        {
            _searchService = searchService ?? throw new ArgumentNullException(nameof(searchService));
            
            AvailableSearchTypes = new ObservableCollection<SearchType>(Enum.GetValues(typeof(SearchType)).Cast<SearchType>());
            AvailableCharacters = new ObservableCollection<ECharType>(Enum.GetValues(typeof(ECharType)).Cast<ECharType>());
            
            _selectedSearchType = SearchType.ByName; // Default
            
            ExecuteSearchCommand = new AsyncRelayCommand(_ => ExecuteSearchAsync());
            ClearSearchCommand = new RelayCommand(_ => ClearSearch());
        }

        public ObservableCollection<SearchType> AvailableSearchTypes { get; }

        public SearchType SelectedSearchType
        {
            get => _selectedSearchType;
            set
            {
                if (SetProperty(ref _selectedSearchType, value))
                {
                    OnSearchParameterChanged();
                }
            }
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                {
                    DebounceSearch();
                }
            }
        }

        public ObservableCollection<ECharType> AvailableCharacters { get; }

        public ECharType? SelectedCharacter
        {
            get => _selectedCharacter;
            set
            {
                if (SetProperty(ref _selectedCharacter, value))
                {
                    OnSearchParameterChanged();
                }
            }
        }

        public ICommand ExecuteSearchCommand { get; }
        public ICommand ClearSearchCommand { get; }
        
        public event EventHandler<SearchCriteria>? SearchRequested;

        private void DebounceSearch()
        {
            _debounceTimer?.Dispose();
            _debounceTimer = new Timer(OnDebounceTimerElapsed, null, DebounceDelay, Timeout.Infinite);
        }

        private void OnDebounceTimerElapsed(object? state)
        {
             System.Windows.Application.Current?.Dispatcher?.Invoke(() =>
             {
                 if (ExecuteSearchCommand.CanExecute(null))
                     ExecuteSearchCommand.Execute(null);
             });
        }

        private void OnSearchParameterChanged()
        {
            if (ExecuteSearchCommand.CanExecute(null))
                ExecuteSearchCommand.Execute(null);
        }

        private async Task ExecuteSearchAsync()
        {
            var criteria = new SearchCriteria
            {
                Type = SelectedSearchType,
                SearchTerm = SearchTerm,
                CharacterFilter = SelectedCharacter.HasValue ? (int)SelectedCharacter.Value : 0
            };

            SearchRequested?.Invoke(this, criteria);
            // SearchService usage logic would go here if we were executing it directly.
            // For now, we delegate via event.
            await Task.CompletedTask;
        }

        private void ClearSearch()
        {
            _searchTerm = string.Empty;
            OnPropertyChanged(nameof(SearchTerm));
            
            _selectedCharacter = null;
            OnPropertyChanged(nameof(SelectedCharacter));
            
            _selectedSearchType = SearchType.ByName;
            OnPropertyChanged(nameof(SelectedSearchType));

            if (ExecuteSearchCommand.CanExecute(null))
                ExecuteSearchCommand.Execute(null);
        }
    }
}
