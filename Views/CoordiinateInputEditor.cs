using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using System.Windows;
using System.Windows.Data;

namespace EarthRangerDatabase.Views
{
    public class CoordiinateInputEditor:ITypeEditor
    {
        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            var editor = new CoordinateInputControl();
            editor.HorizontalAlignment = HorizontalAlignment.Left;

            var binding = new Binding("Value")
            {
                Source = propertyItem,
                Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay
            };

            BindingOperations.SetBinding(editor, CoordinateInputControl.ValueProperty, binding);
            return editor;
        }
    }
}
