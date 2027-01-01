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
using System.Windows.Threading;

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
        private DispatcherTimer _timer;

        //public delegate void MapWindowStateHandler( MappingWindowStateEventArg e);
        //public event MapWindowStateHandler MapWindowStateChanged;

        private void OnTimerTick(object sender, EventArgs e)
        {
            _timer.Stop();
            panelStatus.Visibility = Visibility.Collapsed;

        }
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
            _timer = new DispatcherTimer();
            _timer.Tick += OnTimerTick;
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
            if (tileName == "None")
            {
                MapControl.Tiles.Provider = tkTileProvider.ProviderNone;
                MapControl.Tiles.Visible = false;
            }
            else if (tileName == "OpenStreetMap")
            {
                MapControl.Tiles.Provider = tkTileProvider.OpenStreetMap;
            }
            else
            {
                var providerID = CustomTileProviders.CustomTileProvidersDictionary.FirstOrDefault(x => x.Value == tileName).Key;
                MapControl.Tiles.ProviderId = providerID;

            }
            menuImageryDate.IsEnabled = MapControl.Tiles.ProviderName == "ESRI World Imagery";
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

        public void HighlightLocationOnMap(int locationId)
        {
            var ml = MapLayersHandler.get_MapLayerByKey("wps_fg");
            if (ml == null) return;

            Shapefile fg_shapefile = ml.LayerObject as Shapefile;

            // Always clear previous selection first so an unmapped selection doesn't leave stale highlights
            //fg_shapefile.SelectNone();
            fg_shapefile.VisibilityExpression = "[Index]= -1";


            Entities.FishingGroundCatalogItem match = Database.Globals.FishingGroundViewModel.FishingGroundCatalog.FirstOrDefault(a => a.FishingGroundId == locationId);
            FishingGroundViewModel.NameOfSelectedFishingGroundInMap = match.FishingGroundNameClean;
            if (match == null || !match.HasShape || match.ShapeIndex < 0 || match.ShapeIndex >= fg_shapefile.NumShapes)
            {
                if (locationId != 0) //when OTHER is selected as fishing ground name (when name is not in the combo dropdown)
                {
                    
                    MapControl.Redraw();
                    MessageBox.Show(
                        $"Shape not found. \r\n\r\n No matching polygon shape was found in the shapefile layer for Location ID {locationId}.",
                        Database.Globals.MessageBoxCaption,
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }
            }

            //fg_shapefile.ShapeSelected[match.ShapeIndex] = true;
            fg_shapefile.VisibilityExpression = $"[Index] = {match.ShapeIndex + 1}";

            //int fieldIndex = fg_shapefile.get_FieldIndexByName("FGName");
            //object val = fg_shapefile.get_CellValue(fieldIndex, match.ShapeIndex);
            //if(val!=null)
            //{
            //    FishingGroundViewModel.NameOfSelectedFishingGroundInMap = val as string;
            //}
            //else
            //{
            //    FishingGroundViewModel.NameOfSelectedFishingGroundInMap = string.Empty;
            //}
       


            if (ml.Handle >= 0)
            {
                MapControl.set_LayerVisible(ml.Handle, true);
            }

            MapWinGIS.Shape shp = fg_shapefile.get_Shape(match.ShapeIndex);
            if (shp != null && shp.Extents != null)
            {
                PanToMakeShpVisible(fg_shapefile, match.ShapeIndex);
            }

            MapControl.Redraw();
        }

        private void PanToMakeShpVisible(Shapefile sf, int shapeIndex)
        {
            MapWinGIS.Shape shp = sf.Shape[shapeIndex];
            Extents shpExt = shp.Extents;
            Extents mapExt = (Extents)MapControl.Extents;

            bool isOutside = shpExt.xMin < mapExt.xMin ||
                            shpExt.xMax > mapExt.xMax ||
                            shpExt.yMin < mapExt.yMin ||
                            shpExt.yMax > mapExt.yMax;

            if (isOutside)
            {
                // Calculate the center of the shape
                double centerX = (shpExt.xMin + shpExt.xMax) / 2.0;
                double centerY = (shpExt.yMin + shpExt.yMax) / 2.0;

                // Move the map extents to center on the shape while keeping current width/height
                mapExt.MoveTo(centerX, centerY);
                MapControl.Extents = mapExt;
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
                    idField: "Index");
            }
            else
            {
                CommonLayersManager.LoadWPSFishingGrounds();
            }
            MapLayersHandler.ToBuildOverview += MapLayersHandler_ToBuildOverview;

        }

        private void MapLayersHandler_ToBuildOverview(MapLayersHandler s, LayerEventArg e)
        {

            if (e.BuildingLayerOverview)
            {
                panelStatus.Dispatcher.BeginInvoke(
                    DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                   {
                       panelStatus.Visibility = Visibility.Visible;
                       return null;
                   }), null);

                progressBarMapwindow.Dispatcher.BeginInvoke(
                  DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                  {
                      progressBarMapwindow.IsIndeterminate = true;
                      //do what you need to do on UI Thread
                      return null;
                  }), null);

                labelStatus.Dispatcher.BeginInvoke(
                    DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                    {
                        labelStatus.Content = $"Building overview for {e.LayerName}";
                        //do what you need to do on UI Thread
                        return null;
                    }), null);

            }
            else
            {

                progressBarMapwindow.Dispatcher.BeginInvoke(
                  DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                  {
                      progressBarMapwindow.IsIndeterminate = false;
                          //do what you need to do on UI Thread
                          return null;
                  }), null);

                labelStatus.Dispatcher.BeginInvoke(
                    DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                    {
                        labelStatus.Content = $"Finished building overview for {e.LayerName}";
                            //do what you need to do on UI Thread
                            return null;
                    }), null);


                if (!e.OverviewExists)
                {
                    _timer.Interval = TimeSpan.FromSeconds(3);
                    _timer.Start();
                }
                else
                {

                    panelStatus.Dispatcher.BeginInvoke(
                        DispatcherPriority.Normal, new DispatcherOperationCallback(delegate
                       {
                           panelStatus.Visibility = Visibility.Collapsed;
                           return null;
                       }), null);
                }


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
                case "buttonFilterVisibility":
                case "buttonSearch":
                    toBeImplemented = true;
                    break;
                case "buttonClearSelection":
                    MapLayersHandler.ClearAllSelections();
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
                case "buttonZomToLayer":
                    if (MapLayersHandler.CurrentMapLayer != null)
                    {
                        Extents layerExtents = MapControl.get_layerExtents(MapLayersHandler.CurrentMapLayer.Handle);
                        MapControl.Extents = layerExtents;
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
                    Shapefile sf = null;
                    if (MapLayersHandler.CurrentMapLayer != null)
                    {
                        sf = MapLayersHandler.CurrentMapLayer.LayerObject as Shapefile;
                    }
                    if (sf == null) return;

                    var attrWindow = new AttributeTableWindow(MapControl, sf, MapLayersHandler.CurrentMapLayer.Handle)
                    {
                        Owner = this
                    };
                    attrWindow.Show();
                    break;
                case "buttonAttributesEx":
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

        public bool PickPointForEventLocation
        {
            get { return _pickPointForEventLocation; }
            set
            {
                _pickPointForEventLocation = value;
                MapInterActionHandler.PickPointLocation = _pickPointForEventLocation;
                if (_pickPointForEventLocation)
                {
                    MapControl.CursorMode = tkCursorMode.cmSelection;
                    MapControl.MapCursor = tkCursor.crsrCross;
                }
            }
        }
        public async void AddCommonlyUsedLayer(string layer)
        {
            bool success = false;
            bool toBeImplemented = false;
            string feedfBack = "";
            switch (layer)
            {
                case "payaos":
                    success = CommonLayersManager.AddPayaos(out feedfBack, true, true);
                    break;
                case "chart 4723AHC":
                    string chartName = layer.Split(' ')[1];
                    success = await CommonLayersManager.AddChart(chartName, true);
                    break;
                case "coast guard":
                    success = CommonLayersManager.AddCGStationsPoints(out feedfBack, true, true);
                    break;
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
                    success = CommonLayersManager.AddLGUPoblacion(out feedfBack, true, true);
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


        private async void onMenuItemClick(object sender, RoutedEventArgs e)
        {

            switch (((MenuItem)sender).Name)

            {
                case "menuImageryDate":
                    var center_pt = MapControl.Extents.Center;
                    EsriImageryMetadataService eims = new EsriImageryMetadataService();
                    MessageBox.Show(
                        await eims.GetTileCaptureDateAsync(MapControl, center_pt.x, center_pt.y),
                        Database.Globals.MessageBoxCaption,
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    break;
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
            MapLayersHandler.ToBuildOverview -= MapLayersHandler_ToBuildOverview;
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

        private void MapInterActionHandler_PointPicked(LayerEventArg e)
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
