using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using System.Windows;
using System.Windows.Data;

namespace EarthRangerDatabase.Views
{
    class FishingGroundInputEditor:ITypeEditor
    {
        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            var editor = new FishingGroundSelectControl();
            editor.HorizontalAlignment = HorizontalAlignment.Left;

            var binding = new Binding("Value")
            {
                Source = propertyItem,
                Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay
            };

            BindingOperations.SetBinding(editor, FishingGroundSelectControl.ValueProperty, binding);
            return editor;
        }
    }
}
