using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Data;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;
using EarthRangerDatabase.Entities;

namespace EarthRangerDatabase.Views
{
    class FishingGroundSelectEditor:ITypeEditor
    {
        public System.Windows.FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            var comboBox = new ComboBox
            {
                ItemsSource = Database.Globals.FishingGroundViewModel.FishingGroundCatalog,
                DisplayMemberPath = nameof(FishingGroundCatalogItem.FishingGroundName),
                SelectedValuePath = nameof(FishingGroundCatalogItem.FishingGroundId),
                IsEditable = false
            };

            var binding = new Binding(nameof(PropertyItem.Value))
            {
                Source = propertyItem,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };

            comboBox.SetBinding(ComboBox.SelectedValueProperty, binding);
            return comboBox;
        }
    }
}
