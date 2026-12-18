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
using System.Windows.Shapes;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for ReverseGeocodingWindow.xaml
    /// </summary>
    public partial class ReverseGeocodingWindow : Window
    {
        private double _location_y;
        private double _location_x;
        public ReverseGeocodingWindow( double location_y, double location_x)
        {
            InitializeComponent();
            _location_y = location_y;
            _location_x = location_x;
            Loaded += OnReverseGeocodingWindow_Loaded;
        }

        private async void OnReverseGeocodingWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var client = new GeoNamesReverseGeocoder.GeoNamesClient("martinez_raffy");

            // Example 1: Get closest named feature (city, bay, island, peak, etc.) via JSON
            try
            {
                GeoNamesReverseGeocoder.GeoNamesResult feature = await client.FindNearbyFeatureAsync(_location_y, _location_x);
                if (feature != null)
                {
                    propertyGridFeatureDetails.SelectedObject = feature;
                }
            }
            catch { 
                //ignore
                }
        }
    }

    
}
