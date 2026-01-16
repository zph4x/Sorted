using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Sorted.UI.WPF.Mvvm
{
    public abstract class ViewModelBase : ObservableObject, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return _errors.Values.SelectMany(x => x);
            }

            if (_errors.TryGetValue(propertyName, out var errors))
            {
                return errors;
            }

            return Enumerable.Empty<string>();
        }

        protected void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        protected override bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            
            field = value;
            OnPropertyChanged(propertyName);
            ValidateProperty(propertyName, value);
            
            return true;
        }

        public void ValidateProperty(string? propertyName, object? value)
        {
            if (string.IsNullOrEmpty(propertyName)) return;

            ClearErrors(propertyName);
            
            var errors = Sorted.UI.WPF.Validation.ValidationHelper.ValidateProperty(this, propertyName, value!);
            if (errors.Any())
            {
                AddErrors(propertyName, errors);
            }
        }

        public void Validate()
        {
            ClearAllErrors();

            var errors = Sorted.UI.WPF.Validation.ValidationHelper.ValidateObject(this);
            foreach (var kvp in errors)
            {
                AddErrors(kvp.Key, kvp.Value);
            }
        }

        private void AddErrors(string propertyName, List<string> errors)
        {
            if (!_errors.ContainsKey(propertyName))
            {
                _errors[propertyName] = new List<string>();
            }

            foreach (var error in errors)
            {
                _errors[propertyName].Add(error);
            }

            OnErrorsChanged(propertyName);
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                OnErrorsChanged(propertyName);
            }
        }

        private void ClearAllErrors()
        {
            var propertyNames = _errors.Keys.ToList();
            _errors.Clear();
            foreach (var propertyName in propertyNames)
            {
                OnErrorsChanged(propertyName);
            }
        }
    }
}
