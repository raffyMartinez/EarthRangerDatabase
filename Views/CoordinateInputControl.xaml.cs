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
using EarthRangerDatabase.Mapping;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for CoordinateInputControl.xaml
    /// </summary>
    public partial class CoordinateInputControl : UserControl
    {
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(Coordinate), typeof(CoordinateInputControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public Coordinate Value
        {
            get => (Coordinate)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        public CoordinateInputControl()
        {
            InitializeComponent();

            //if(MapWindowManager.MappingWindow!=null)
            //{
            //    MapWindowManager.MappingWindow.MapWindowStateChanged += OnMappingWindow_MapWindowStateChanged;
            //    buttonPick.Content = "Get location from map";
            //}
        }

        //private void OnMappingWindow_MapWindowStateChanged(MappingWindowStateEventArg e)
        //{
        //    buttonPick.Content = "Get location from map";
        //    if(e.MappingWindowIsOpen)
        //    {
        //        buttonPick.Content = "Open map";
        //    }
        //}

        public MapInterActionHandler MapInterActionHandler { get; private set; }

        private void OpenMap_Click(object sender, RoutedEventArgs e)
        {

            Database.Globals.MainWindow.ShowMap(pickPointForEventLocation:true);
            MapInterActionHandler = MapWindowManager.MappingWindow.MapInterActionHandler;
            MapInterActionHandler.PointPicked += OnMapInteractionHandler_PointPicked;
            //MapWindowManager.MappingWindow.MapWindowStateChanged += OnMappingWindow_MapWindowStateChanged;
            //MappingWindow mw = new MappingWindow();
            //mw.ShowDialog();
        }
        public void Reset()
        {
            txtXCoord.Text = string.Empty;
            txtYCoord.Text = string.Empty;
        }
        private void OnMapInteractionHandler_PointPicked(LayerEventArg e)
        {
            double projX = 0;
            double projY = 0;
            MapInterActionHandler.MapControl.PixelToProj(e.Point.x, e.Point.y, ref projX, ref projY);

            
            Coordinate c = new Coordinate();
            c.Latitude = (float)projY;
            c.Longitude = (float)projX;
            Value = c;

            txtXCoord.Text = c.Longitude.ToString();
            txtYCoord.Text = c.Latitude.ToString();

            MapInterActionHandler.PointPicked -= OnMapInteractionHandler_PointPicked;

        }
    }
}
