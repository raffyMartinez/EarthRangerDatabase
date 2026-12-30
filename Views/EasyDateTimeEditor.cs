using System.Windows;
using System.Windows.Data;
using Xceed.Wpf.Toolkit;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
namespace EarthRangerDatabase.Views
{
    public class EasyDateTimeEditor : ITypeEditor
    {
        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            var picker = new DateTimePicker
            {
                // Shows both date and time (e.g., 12/30/2026 6:40 AM)
                Format = DateTimeFormat.Custom,
                FormatString = "MMM-dd-yyyy HH:mm",

                // Configures the dropdown time selector
                TimeFormat = DateTimeFormat.ShortTime,
                TimePickerVisibility = Visibility.Visible,

                // Quality-of-life UX tweaks
                AutoCloseCalendar = false, // Keeps popup open so user can pick time after date
                ShowButtonSpinner = true,
                BorderThickness = new Thickness(0)
            };

            var binding = new Binding("Value")
            {
                Source = propertyItem,
                Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                ValidatesOnExceptions = true,
                ValidatesOnDataErrors = true
            };

            BindingOperations.SetBinding(picker, DateTimePicker.ValueProperty, binding);
            return picker;
        }
    }
}

