using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using AxMapWinGIS;
using MapWinGIS;
using EarthRangerDatabase.Mapping;
using EarthRangerDatabase.Database;
using EarthRangerDatabase.Entities;
using System.IO;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for MappingWindow.xaml
    /// </summary>
    public partial class MappingWindow : Window
    {
        private static MappingWindow _hInstance;
        private Window _parent;
        private NamedExtent _namedExtent;
        private tkCursorMode _cursorMode;
        private bool _pickPointForEventLocation;

        //public delegate void MapWindowStateHandler( MappingWindowStateEventArg e);
        //public event MapWindowStateHandler MapWindowStateChanged;

        public static MappingWindow GetInstance(Window parent)
        {
            if (_hInstance == null)
            {
                _hInstance = new MappingWindow(parent);
            }

            
            return _hInstance;
        }

        public static bool HasInstance()
        {
            return _hInstance != null;
        }
        public static MappingWindow GetInstance()
        {
            if (_hInstance == null)
            {
                _hInstance = new MappingWindow();
            }
            return _hInstance;
        }
        public double SelectedLongitude { get; private set; }
        public double SelectedLatitude { get; private set; }

        public MapInterActionHandler MapInterActionHandler { get; private set; }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            this.ApplyPlacement();

        }

        private void MappingWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeMap();
            //MapWindowStateChanged?.Invoke(new MappingWindowStateEventArg(true));

        }

        private void MappingWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _hInstance = null;
            this.SavePlacement();
        }

        public MapLayersHandler MapLayersHandler { get; private set; }
        public MappingWindow()
        {
            InitializeComponent();
            Loaded += MappingWindow_Loaded;
            Closing += MappingWindow_Closing;
            //InitializeMap();
        }

        public MappingWindow(Window parent)
        {
            _parent = parent;
            InitializeComponent();
            Loaded += MappingWindow_Loaded;
            Closing += MappingWindow_Closing;
            //InitializeMap();
        }
        public Window ParentWindow { get; set; }
        public AxMap MapControl { get; private set; }


        private int SetESRISatelliteAsTileProvider(AxMap mapControl)
        {
            int providerId = (int)tkTileProvider.ProviderCustom + 1; // Unique ID >= 1025
            string esriUrl = "https://services.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{zoom}/{y}/{x}";

            mapControl.Tiles.Providers.Add(
                providerId,
                "Esri World Imagery",
                esriUrl,
                tkTileProjection.SphericalMercator,
                0,
                19
            );

            return providerId;

            //axMap1.Tiles.ProviderId = providerId;
            //axMap1.Redraw3(tkRedrawType.RedrawSkipAllLayers, true);
        }

        public void SetTile(string tileName)
        {
            MapControl.Tiles.Visible = true;
            if(tileName=="None")
            {
                MapControl.Tiles.Provider = tkTileProvider.ProviderNone;
                MapControl.Tiles.Visible = false;
            }
            else if(tileName == "OpenStreetMap")
            {
                MapControl.Tiles.Provider = tkTileProvider.OpenStreetMap;
            }
            else
            {
                var providerID = CustomTileProviders.CustomTileProvidersDictionary.FirstOrDefault(x => x.Value == tileName).Key;
                MapControl.Tiles.ProviderId = providerID;
            }
            MapControl.Redraw();
        }
        public string MapTileProvider
        {
            get
            {
                string tileName = "";
                if (MapControl.Tiles.Provider == tkTileProvider.ProviderNone ||
                !MapControl.Tiles.Visible)
                {
                    tileName = "None";
                }
                else if (MapControl.Tiles.Provider == tkTileProvider.OpenStreetMap)
                {
                    tileName = "OpenStreetMap";
                }
                else
                {
                    switch (MapControl.Tiles.ProviderId)
                    {
                        case (int)tkTileProvider.ProviderCustom + 1:
                            tileName = "ESRI World Imagery";
                            break;
                        case (int)tkTileProvider.ProviderCustom + 2:
                            tileName = "ESRI World Street Map";
                            break;
                        case (int)tkTileProvider.ProviderCustom + 3:
                            tileName = "ESRI World Topographic Map";
                            break;
                    }
                }
                return tileName;
            }
        }
        private void InitializeMap()
        {
            System.Windows.Forms.Integration.WindowsFormsHost host = new System.Windows.Forms.Integration.WindowsFormsHost();

            MapControl = new AxMap();
            host.Child = MapControl;
            MapGrid.Children.Add(host);
            MapLayersHandler = new MapLayersHandler(MapControl);
            MapInterActionHandler = new MapInterActionHandler(MapControl, MapLayersHandler);
            MapLayersHandler.MapInterActionHandler = MapInterActionHandler;
            MapControl.ZoomBehavior = tkZoomBehavior.zbDefault;
            MapControl.AnimationOnZooming = tkCustomState.csFalse;
            MapControl.Projection = tkMapProjection.PROJECTION_WGS84;
            //MapControl.Projection = tkMapProjection.PROJECTION_GOOGLE_MERCATOR;
            //int esriTileProvider = SetESRISatelliteAsTileProvider(MapControl);
            //MapControl.TileProvider = tkTileProvider.OpenStreetMap;
            CustomTileProviders.SetTileProviders(MapControl);
            var providerID = CustomTileProviders.CustomTileProvidersDictionary.FirstOrDefault(x => x.Value == "ESRI World Imagery").Key;
            MapControl.Tiles.ProviderId = providerID;
            //MapControl.Tiles.ProviderId = CustomTileProviders.CustomTileProvidersDictionary.FirstOrDefault(x=>x.Value=="Esri World Imagery").Key;

            
            if (Database.Globals.NamedExtentViewModel == null)
            {
                Database.Globals.NamedExtentViewModel = new Entities.NamedExtentViewModel();
            }

            MapControl.SetGeographicExtents(Database.Globals.NamedExtentViewModel.GetPhilippinesEEZExtent().Extents);

            if (PickPointForEventLocation)
            {
                MapControl.CursorMode = tkCursorMode.cmSelection;
                MapControl.MapCursor = tkCursor.crsrCross;
                MapInterActionHandler.PickPointLocation = true;
                //MapInterActionHandler.PointPicked += OnMapInterActionHandler_PointPicked;
            }
            CommonLayersManager.MapLayersHandler = MapLayersHandler;
            if (
                Database.Globals.FishingGroundViewModel.FishingGroundCatalog == null ||
                Database.Globals.FishingGroundViewModel.FishingGroundCatalog.Count == 0)
            {
                Database.Globals.FishingGroundViewModel.BuildFishingGroundCatalog(
                    CommonLayersManager.LoadWPSFishingGrounds(),
                    nameField: "FGName",
                    idField: "ID");
            }

        }

        //private void OnMapInterActionHandler_PointPicked(LayerEventArg e)
        //{
        //    double projX = 0;
        //    double projY = 0;
        //    MapControl.PixelToProj(e.Point.x, e.Point.y, ref projX, ref projY);
        //    SelectedLongitude = projX;
        //    SelectedLatitude = projY;
        //}

        private void OnToolbarButtonClick(object sender, RoutedEventArgs e)
        {
            MapInterActionHandler.IdentifyUnderCursor = false;
            MapInterActionHandler.PointPicked -= MapInterActionHandler_PointPicked;

            bool toBeImplemented = false;
            var buttonName = ((Button)sender).Name;
            switch (buttonName)
            {

                case "buttonSaveMapState":
                case "buttonSettings":
                case "buttonSelectByAttribute":
                case "buttonSearch":
                case "buttonClearSelection":
                    toBeImplemented = true;
                    break;
                case "buttonSelectTileProvider":
                    SelectTilesWindow stw = new SelectTilesWindow();
                    stw.Owner = this;
                    stw.ShowDialog();
                    break;
                case "buttonAddLayer":
                    OpenFileDialog ofd = new OpenFileDialog();
                    ofd.Title = "Open shapefile";
                    ofd.Filter = "Shapefile (*.shp)|*.shp";
                    ofd.DefaultExt = "*.shp";
                    bool? dr = ofd.ShowDialog();
                    if ((bool)dr &&
                        ofd.FileName.Length > 0 &&
                        File.Exists(ofd.FileName))
                    {
                        string feedBack = "";
                        if (!MapWindowManager.AddShapefileLayer(ofd.FileName, out feedBack))
                        {
                            System.Windows.MessageBox.Show(feedBack, "GPX Manager",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    break;

                case "buttonLayers":
                    var mlw = MapLayersWindow.GetInstance();

                    if (mlw.Visibility == Visibility.Visible)
                    {
                        mlw.BringIntoView();
                        mlw.Focus();
                    }
                    else
                    {
                        mlw.ParentForm = this;
                        mlw.Owner = this;
                        mlw.MapLayersHandler = MapWindowManager.MapLayersHandler;
                        mlw.Show();
                    }
                    break;
                case "buttonSelectFromLayerList":
                    SelectFromCommonLayersWindow sclw = new SelectFromCommonLayersWindow();
                    sclw.Owner = this;
                    sclw.ShowDialog();
                    break;


                case "buttonZoomPHExtent":
                    NamedExtent = Database.Globals.NamedExtentViewModel.GetPhilippinesEEZExtent();
                    break;
                case "buttonSelectFromSavedExtents":
                    //_cursorMode = tkCursorMode.cmSelection;
                    //cursor = tkCursor.crsrCross;
                    ShowExtentsList();
                    break;
                case "buttonExit":
                    Close();
                    break;
                case "buttonAttributes":
                    if (MapLayersHandler.CurrentMapLayer != null)
                    {
                        ShapefileAttributesWindow sfw = ShapefileAttributesWindow.GetInstance(MapInterActionHandler);

                        if (sfw.Visibility == Visibility.Visible)
                        {
                            sfw.BringIntoView();
                        }
                        else
                        {
                            sfw.Owner = this;
                            sfw.ShapeFile = MapLayersHandler.CurrentMapLayer.LayerObject as Shapefile;
                            sfw.ShowShapeFileAttribute();
                            sfw.Show();
                        }
                        MapWindowManager.ShapeFileAttributesWindow = sfw;
                    }
                    break;
            }


            if (toBeImplemented)
            {
                MessageBox.Show(
                    "This is to be implemented",
                    Database.Globals.MessageBoxCaption,
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                    );
            }
        }

        public NamedExtent NamedExtent
        {
            get { return _namedExtent; }
            set
            {
                _namedExtent = value;
                MapControl.Extents = _namedExtent.Extents;
                MapControl.Redraw();
            }
        }
        private void ShowExtentsList()
        {

            NamedExtentsWindow nexw = new NamedExtentsWindow();
            nexw.Owner = this;
            nexw.Show();

        }

        public bool PickPointForEventLocation { get { return _pickPointForEventLocation; }
            set 
            {
                _pickPointForEventLocation = value;
                MapInterActionHandler.PickPointLocation = _pickPointForEventLocation;
                if(_pickPointForEventLocation)
                {
                    MapControl.CursorMode = tkCursorMode.cmSelection;
                    MapControl.MapCursor = tkCursor.crsrCross;
                }
            } 
        }
        public void AddCommonlyUsedLayer(string layer)
        {
            bool success = false;
            bool toBeImplemented = false;
            string feedfBack = "";
            switch (layer)
            {
                case "wps fishing grounds":
                    success = CommonLayersManager.AddWPSFishingGrounds(out feedfBack, true, true);
                    if (success)
                    {
                        MapControl.Redraw();
                    }
                    break;
                case "scs features":
                    success = CommonLayersManager.AddSCSFeatures(out feedfBack, true, true);
                    if (success)
                    {
                        MapControl.Redraw();
                    }
                    break;
                case "fma boundary":
                    success = CommonLayersManager.AddFMABoundaryLines(out feedfBack, true);
                    break;
                case "municipal waters":
                    success = CommonLayersManager.AddMunicipalWaterLines(out feedfBack, true);
                    break;
                case "reef area":
                    success = CommonLayersManager.AddReefArea(out feedfBack, true);
                    break;
                case "scs features minimal":
                    toBeImplemented = true;
                    break;
                case "lgu poblacion":
                    toBeImplemented = true;
                    break;
                case "depth contours":
                    toBeImplemented = true;
                    break;
            }
            if (feedfBack.Length > 0)
            {
                MessageBox.Show(feedfBack, Database.Globals.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            }
            if (toBeImplemented)
            {
                MainWindow.ShowTimedMessageBox("To be implemented");
            }
            MapWindowManager.MapLayersHandler.CurrentMapLayer.IsCommonlyUsedLayer = success;
            MapWindowManager.MapLayersHandler.CurrentMapLayer.LayerKey = layer;
        }
        private void onMenuItemClick(object sender, RoutedEventArgs e)
        {

            switch (((MenuItem)sender).Name)
            {
                case "menuAddSCSFeatures":
                    AddCommonlyUsedLayer("scs features");
                    break;
                case "menuAddFMABoundary":
                    AddCommonlyUsedLayer("fma boundary");
                    break;
                case "menuAddMunicipalWaters":
                    AddCommonlyUsedLayer("municipal waters");
                    break;
                case "menuAddReefArea":
                    AddCommonlyUsedLayer("reef area");
                    break;
                case "menuExtentsList":
                    ShowExtentsList();
                    break;
            }

        }

        private void OnWindowClosed(object sender, EventArgs e)
        {
            //MapWindowStateChanged?.Invoke(new MappingWindowStateEventArg(false));
            Owner.Focus();
        }

        private void OnToolbarCursorButtonClick(object sender, RoutedEventArgs e)
        {
            _cursorMode = tkCursorMode.cmNone;
            tkCursor cursor = tkCursor.crsrArrow;
            MapInterActionHandler.IdentifyUnderCursor = false;
            MapInterActionHandler.PointPicked -= MapInterActionHandler_PointPicked;

            switch (((Button)sender).Name)
            {
                case "buttonIdentify":
                    _cursorMode = tkCursorMode.cmIdentify;
                    cursor = tkCursor.crsrCross;
                    MapInterActionHandler.PointPicked += MapInterActionHandler_PointPicked;
                    MapInterActionHandler.IdentifyUnderCursor = true;
                    break;
                case "buttonSelectByPolygon":
                    _cursorMode = tkCursorMode.cmSelectByPolygon;
                    if (MapLayersHandler.CurrentMapLayer != null)
                    {
                        MapLayersHandler.CurrentMapLayer.LayerIsSelectable = true;
                    }
                    break;
                case "buttonArrowSelect":
                    _cursorMode = tkCursorMode.cmSelection;
                    if (MapLayersHandler.CurrentMapLayer != null)
                    {
                        MapLayersHandler.CurrentMapLayer.LayerIsSelectable = true;
                    }
                    break;
                case "buttonZoomIn":
                    _cursorMode = tkCursorMode.cmZoomIn;
                    cursor = tkCursor.crsrCross;
                    break;
                case "buttonZoomOut":
                    _cursorMode = tkCursorMode.cmZoomOut;
                    cursor = tkCursor.crsrCross;
                    break;
                case "buttonPan":
                    _cursorMode = tkCursorMode.cmPan;
                    cursor = tkCursor.crsrSizeAll;
                    break;
                case "buttonMeasure":
                    _cursorMode = tkCursorMode.cmMeasure;
                    cursor = tkCursor.crsrCross;
                    MapControl.Measuring.ShowBearing = true;
                    MapControl.Measuring.BearingType = tkBearingType.btAbsolute; // or btQuadrant, etc.
                    MapControl.Measuring.AngleFormat = tkAngleFormat.afDegrees;
                    MapControl.Measuring.AnglePrecision = 2;
                    break;
                //case "buttonSelectFromSavedExtents":
                //    _cursorMode = tkCursorMode.cmSelection;
                //    cursor = tkCursor.crsrCross;
                //    ShowExtentsList();
                //    break;
            }
            MapControl.CursorMode = _cursorMode;
            MapControl.MapCursor = cursor;
        }

        private  void MapInterActionHandler_PointPicked(LayerEventArg e)
        {
            if (MapInterActionHandler.IdentifyUnderCursor)
            {
                double projX = 0;
                double projY = 0;
                MapControl.PixelToProj(e.Point.x, e.Point.y, ref projX, ref projY);

                ReverseGeocodingWindow rgw = new ReverseGeocodingWindow(projY, projX);
                rgw.Owner = this;
                rgw.ShowDialog();

            }
        }
    }
}
