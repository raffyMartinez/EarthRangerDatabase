using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using EarthRangerDatabase.Entities;
using EarthRangerDatabase.Mapping;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for FishingGroundSelectControl.xaml
    /// </summary>
    public partial class FishingGroundSelectControl : UserControl
    {
        public static readonly DependencyProperty ValueProperty =
    DependencyProperty.Register(nameof(Value), typeof(int), typeof(FishingGroundSelectControl),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        private void PopulateFishingGroundsCombo()
        {
            var items = new Entities.ItemsSources.FishingGroundItemsSource().GetValues();
            foreach (var item in items)
            {
                cboFishingGrounds.Items.Add(new KeyValuePair<int, string>((int)item.Value, item.DisplayName));
            }
        }
        public FishingGroundSelectControl()
        {
            InitializeComponent();
            string feedBack = string.Empty;
            
            
            MapLayersHandler = MapWindowManager.MappingWindow.MapLayersHandler;
            MapLayersHandler.CurrentLayer += MapLayersHandler_CurrentLayer;

            CommonLayersManager.AddWPSFishingGrounds(out feedBack, false, false);
            PopulateFishingGroundsCombo();
        }

        public MapLayersHandler MapLayersHandler { get; private set; }
        private void onButtonClick(object sender, RoutedEventArgs e)
        {
            
            
            
        }

        private void MapLayersHandler_CurrentLayer(MapLayersHandler s, LayerEventArg e)
        {
            throw new NotImplementedException();
        }

        private void onCBOSelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
