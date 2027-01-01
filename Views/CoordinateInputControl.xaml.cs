using System;
using System.Collections.Generic;
using System.Drawing;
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
using MapWinGIS;
using Xceed.Wpf.Toolkit.PropertyGrid;
using Xceed.Wpf.Toolkit.PropertyGrid.Editors;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for CoordinateInputControl.xaml
    /// </summary>
    public partial class CoordinateInputControl : UserControl//,ITypeEditor
    {
        private PropertyItem _propertyItem;

        private static Shapefile _locationSF;
        private MapInterActionHandler _mapInterActionHandler;
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(Coordinate), typeof(CoordinateInputControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public Coordinate Value
        {
            get => (Coordinate)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        //public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        //{
        //    // Save the PropertyItem reference for later use (e.g., inside button clicks)
        //    _propertyItem = propertyItem;

        //    // Useful properties on _propertyItem:
        //    // _propertyItem.PropertyName  -> actual C# property name (e.g., "TargetLocation")
        //    // _propertyItem.DisplayName   -> label shown in the grid
        //    // _propertyItem.Instance      -> the SelectedObject instance owning this property
        //    // _propertyItem.PropertyType  -> System.Type of the property

        //    Binding binding = new Binding("Value")
        //    {
        //        Source = propertyItem,
        //        Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay
        //    };
        //    BindingOperations.SetBinding(this, ValueProperty, binding);

        //    return this;
        //}

        public string PropertyName { get; set; }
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
        private void CreatePointShapefile()
        {
            if (_locationSF != null) return;

            _locationSF = new Shapefile();
            if (_locationSF.CreateNewWithShapeID("", ShpfileType.SHP_POINT))
            {
                if (_locationSF.StartEditingShapes())
                {
                    int f = _locationSF.EditAddField("Location", FieldType.STRING_FIELD, 1, 1);
                    _locationSF.Field[f].Alias = "Location type";

                    _locationSF.Key = "coordinates of picked locations";
                    _locationSF.GeoProjection = Globals.GeoProjection;
                    _locationSF.CollisionMode = tkCollisionMode.AllowCollisions;

                    _locationSF.Categories.Clear();

                    // Category 1: String field match (e.g., [Status] = "Active")
                    ShapefileCategory catLocation = _locationSF.Categories.Add("Active");
                    catLocation.Expression = "[Location] = \"Event location\"";
                    catLocation.DrawingOptions.PointType = tkPointSymbolType.ptSymbolFontCharacter;
                    catLocation.DrawingOptions.FontName = "Wingdings 2";
                    catLocation.DrawingOptions.PointCharacter = 201; // medium + symbol
                    catLocation.DrawingOptions.PointSize = 14;
                    catLocation.DrawingOptions.LineVisible = false;
                    catLocation.DrawingOptions.FillColor = new Utils().ColorByName(tkMapColor.HotPink);

                    // Category 2: Another value with a different shape and color
                    ShapefileCategory catTarget = _locationSF.Categories.Add("Alert");
                    catTarget.Expression = "[Location] = \"Target location\"";
                    catTarget.DrawingOptions.PointType = tkPointSymbolType.ptSymbolFontCharacter;
                    catTarget.DrawingOptions.FontName = "Wingdings 2";
                    catTarget.DrawingOptions.PointCharacter = 221; // medium * symbol
                    catTarget.DrawingOptions.PointSize = 14;
                    catTarget.DrawingOptions.LineVisible = false;
                    catTarget.DrawingOptions.FillColor = new Utils().ColorByName(tkMapColor.Orange);
                }
            }
        }
        public MapInterActionHandler MapInterActionHandler
        {
            get { return _mapInterActionHandler; }
            private set
            {
                _mapInterActionHandler = value;
                CreatePointShapefile();
                //_mapInterActionHandler.MapControl.AddLayer(PointLocation, true);
                string key = "locations from map";
                if (MapWindowManager.MapLayersHandler.get_MapLayerByKey(key) == null)
                {
                    MapWindowManager.MapLayersHandler.AddLayer(PointLocation, "Locations from map", layerKey: key);
                }
            }
        }
        public static Shapefile PointLocation { get { return _locationSF; } }
        private void OpenMap_Click(object sender, RoutedEventArgs e)
        {

            Database.Globals.MainWindow.ShowMap(pickPointForEventLocation: true);
            MapInterActionHandler = MapWindowManager.MappingWindow.MapInterActionHandler;
            MapInterActionHandler.InteractionData = PropertyName;
            MapInterActionHandler.PointPicked += OnMapInteractionHandler_PointPicked;
            //MapWindowManager.MappingWindow.MapWindowStateChanged += OnMappingWindow_MapWindowStateChanged;
            //MappingWindow mw = new MappingWindow();
            //mw.ShowDialog();
        }
        public static void Clear()
        {
            _locationSF = null;
            MapWindowManager.MapLayersHandler.RemoveLayerByKey("locations from map");
        }
        public void Reset()
        {
            txtXCoord.Text = string.Empty;
            txtYCoord.Text = string.Empty;
            Clear();
        }

        private void RemoveOtherLocation(string location)
        {
            int fieldIndex = _locationSF.get_FieldIndexByName("Location");

            if (_locationSF.EditingShapes)
            {
                for (int n = 0; n < _locationSF.NumShapes; n++)
                {
                    object val = _locationSF.get_CellValue(fieldIndex, n);
                    if (val != null && string.Equals(val.ToString().Trim(), location, StringComparison.OrdinalIgnoreCase))
                    {
                        _locationSF.EditDeleteShape(n);
                        break;
                    }
                }
            }
        }
        private void OnMapInteractionHandler_PointPicked(LayerEventArg e)
        {
            double projX = 0;
            double projY = 0;
            MapInterActionHandler.MapControl.PixelToProj(e.Point.x, e.Point.y, ref projX, ref projY);

            if (_locationSF.EditingShapes)
            {
                string locationType = "Event location";
                if (PropertyName == "TargetLocation")
                {
                    locationType = "Target location";
                }
                RemoveOtherLocation(locationType);
                MapWinGIS.Shape shp = new MapWinGIS.Shape();
                if (shp.Create(ShpfileType.SHP_POINT))
                {
                    if (shp.AddPoint(projX, projY) >= 0)
                    {
                        var shpIndex = _locationSF.EditAddShape(shp);
                        if (shpIndex >= 0)
                        {
                            _locationSF.EditCellValue(_locationSF.FieldIndexByName["Location"], shpIndex, locationType);
                        }
                        _locationSF.Categories.ApplyExpressions();
                        MapInterActionHandler.MapControl.Redraw();
                    }
                }
            }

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
