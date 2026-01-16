using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.Generic;
using Sorted.Application.Interfaces;
using Sorted.Core.Interfaces;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.ViewModels
{
    public class DatabaseToolsViewModel : ViewModelBase
    {
        private readonly ISqlGenerator _sqlGenerator;
        private readonly IExportService _exportService;
        private CancellationTokenSource _cancellationTokenSource;

        private string _selectedTask;
        private int _progressValue;
        private string _statusMessage;
        private bool _isGenerating;
        private IEnumerable<IItem> _items;

        public DatabaseToolsViewModel(ISqlGenerator sqlGenerator, IExportService exportService)
        {
            _sqlGenerator = sqlGenerator ?? throw new ArgumentNullException(nameof(sqlGenerator));
            _exportService = exportService ?? throw new ArgumentNullException(nameof(exportService));

            AvailableTasks = new ObservableCollection<string>
            {
                "Sort To DB (GoodsInfoList)",
                // Add other tasks as they become available in ISqlGenerator
                // "Price To DB",
                // "Text To DB" 
            };
            
            if (AvailableTasks.Count > 0)
                SelectedTask = AvailableTasks[0];

            GenerateCommand = new AsyncRelayCommand(ExecuteGenerateAsync, CanExecuteGenerate);
            CancelCommand = new RelayCommand(ExecuteCancel, CanExecuteCancel);
        }

        public ObservableCollection<string> AvailableTasks { get; }

        public string SelectedTask
        {
            get => _selectedTask;
            set
            {
                if (SetProperty(ref _selectedTask, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public int ProgressValue
        {
            get => _progressValue;
            set => SetProperty(ref _progressValue, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsGenerating
        {
            get => _isGenerating;
            private set
            {
                if (SetProperty(ref _isGenerating, value))
                {
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public IEnumerable<IItem> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        public ICommand GenerateCommand { get; }
        public ICommand CancelCommand { get; }

        private bool CanExecuteGenerate()
        {
            return !IsGenerating && !string.IsNullOrEmpty(SelectedTask) && Items != null;
        }

        private async Task ExecuteGenerateAsync()
        {
            try
            {
                IsGenerating = true;
                ProgressValue = 0;
                StatusMessage = "Starting generation...";
                _cancellationTokenSource = new CancellationTokenSource();

                // Determine output path - In a real app we'd ask user, here we might default or mock
                // The requirements mention "Add File Save Dialog Integration" in Phase 4 (Task 4.7). 
                // For now (Task 1.5), we are just implementing the VM logic. 
                // We'll assume a fixed path or just generate to debug output if no file service.
                // However, IExportService takes a path.
                // I'll assume we generate to a default location for now or throw if path is missing.
                // Wait, Task 1.5 doesn't include File Dialogs yet.
                // I will use a dummy path or "Output.sql" for verification purposes.
                string outputPath = "Output.sql"; 

                string content = string.Empty;

                StatusMessage = "Generating SQL...";
                
                // Simulate some work or run generator on thread pool
                await Task.Run(() =>
                {
                    switch (SelectedTask)
                    {
                        case "Sort To DB (GoodsInfoList)":
                            content = _sqlGenerator.GenerateGoodsInfoListInsert(Items);
                            break;
                            // Future tasks
                        default:
                            throw new InvalidOperationException("Unknown task selected");
                    }
                }, _cancellationTokenSource.Token);

                if (_cancellationTokenSource.IsCancellationRequested) return;

                StatusMessage = "Exporting to file...";
                
                var progress = new Progress<int>(p => ProgressValue = p);
                await _exportService.ExportToSqlAsync(outputPath, content, progress, _cancellationTokenSource.Token);

                StatusMessage = "Completed successfully.";
                ProgressValue = 100;
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Operation cancelled.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private bool CanExecuteCancel()
        {
            return IsGenerating;
        }

        private void ExecuteCancel()
        {
            if (IsGenerating && _cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                StatusMessage = "Cancelling...";
                _cancellationTokenSource.Cancel();
            }
        }
    }
}
