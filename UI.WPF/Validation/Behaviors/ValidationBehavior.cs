using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace Sorted.UI.WPF.Validation.Behaviors
{
    public class ValidationBehavior : Behavior<FrameworkElement>
    {
        public static readonly DependencyProperty HasErrorProperty =
            DependencyProperty.Register("HasError", typeof(bool), typeof(ValidationBehavior), new PropertyMetadata(false));

        public bool HasError
        {
            get { return (bool)GetValue(HasErrorProperty); }
            set { SetValue(HasErrorProperty, value); }
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            System.Windows.Controls.Validation.AddErrorHandler(AssociatedObject, OnValidationError);
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            System.Windows.Controls.Validation.RemoveErrorHandler(AssociatedObject, OnValidationError);
        }

        private void OnValidationError(object sender, ValidationErrorEventArgs e)
        {
            HasError = e.Action == ValidationErrorEventAction.Added;
        }
    }
}
