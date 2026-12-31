using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapWinGIS;
using System.Windows;
using EarthRangerDatabase.Views;

namespace EarthRangerDatabase.Mapping
{
    public static class MapWindowManager
    {
        private static MappingWindow _mappingWindow;
        private static MapLayersHandler _mapLayersHandler;

        public static bool FilterBySelectedFishingGround(int fg_id, string fg_name, out string feedback)
        {
            feedback = string.Empty;
            bool success = false;
            object result = null;
            string err = "";



            var ml = MapLayersHandler.get_MapLayerByKey("wps_fg");
            if (ml != null)
            {
                string expression = $"[ID] = {fg_id}";
                Shapefile sf_fg = ml.LayerObject as Shapefile;
                if (sf_fg.Table.Query(expression, ref result, ref err))
                {
                    int[] matchingIndices = result as int[];
                    if (matchingIndices != null && matchingIndices.Length > 0)
                    {
                        sf_fg.VisibilityExpression = expression;
                        MapLayersHandler.MapControl.Redraw();
                        success = true;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(err))
                    {
                        feedback = $"Query error: {err}";
                    }
                    else
                    {
                        feedback = $"Fishing ground {fg_name} not found";
                        // Optional: Clear any previous filter so all shapes remain visible
                        sf_fg.VisibilityExpression = "";
                        MapLayersHandler.MapControl.Redraw();
                    }
                }
            }
            else
            {
                feedback = "Fishing ground map layer is not loaded";
            }

            return success;
        }
        public static MappingWindow MappingWindow
        {
            get { return _mappingWindow; }
            set
            {
                _mappingWindow = value;

            }
        }
        private static List<int> _selectedShapedIDs;
        //public static AxMapWinGIS.AxMap MapControl { get; set; }
        public static string LayersFolder = $@"{AppDomain.CurrentDomain.BaseDirectory}\Layers";
        public static MapLayersHandler MapLayersHandler
        {
            get { return _mapLayersHandler; }
            set
            {
                _mapLayersHandler = value;
                MapLayersViewModel = new MapLayersViewModel(_mapLayersHandler);

            }
        }



        public static Window OwnerWindow { get; set; }

        public static Window MainWindow { get; set; }

        public static string MapTitle { get; set; }

        private static void MapWindowForm_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {


            MappingWindow = null;
            

        }
        public static MappingWindow OpenMapWindow(Window ownerWindow, bool pickEventLocationPoint = false, bool hidden = false)
        {

            OwnerWindow = ownerWindow;
            MappingWindow mwf = MappingWindow.GetInstance();
            if (mwf.Visibility == Visibility.Visible)
            {
                MappingWindow.BringIntoView();
            }
            else
            {
                MappingWindow = mwf;
                MappingWindow.Title = MapTitle == null ? string.Empty : MapTitle;
                MappingWindow.Closing += MapWindowForm_Closing;
                MappingWindow.Owner = ownerWindow;
                MappingWindow.ParentWindow = ownerWindow;

                //if (OpenMapAsDialog)
                //{
                //    MapWindowForm.ShowDialog();
                //}
                //else
                //{

                //}
                if (!hidden)
                {
                    MappingWindow.Show();
                }

                MapLayersHandler = MappingWindow.MapLayersHandler;
                //MapInterActionHandler = MappingWindow.MapInterActionHandler;
                //ShapefileAttributeTableManager.MapInterActionHandler = MapInterActionHandler;

                //MapControl = MappingWindow.MapControl;
            }
            MappingWindow.PickPointForEventLocation = pickEventLocationPoint;

            if (MapLayersWindow != null)
            {
                try
                {
                    MapLayersWindow.Visibility = Visibility.Visible;
                }
                catch
                {
                    //ignore
                }


                MapLayersWindow.BringIntoView();

            }

            if (ShapeFileAttributesWindow != null)
            {
                ShapeFileAttributesWindow.Visibility = Visibility.Visible;
                ShapeFileAttributesWindow.BringIntoView();
            }
            MapLayersViewModel = new MapLayersViewModel(MapLayersHandler);

            return mwf;
        }
        public static bool AddShapefileLayer(string sf, out string feedBack)
        {
            if (File.Exists(sf))
            {

                FileInfo fi = new FileInfo(sf);
                if (fi.Extension == ".shp")
                {
                    DirectoryInfo dirInfo;
                    dirInfo = new DirectoryInfo(Path.GetDirectoryName(sf));
                    var listFiles = Directory.GetFiles(dirInfo.FullName, $"{Path.GetFileNameWithoutExtension(fi.Name)}.*");
                    var proposedPath = $@"{LayersFolder}\{Path.GetFileNameWithoutExtension(fi.Name)}";
                    if (!Directory.Exists(proposedPath))
                    {
                        dirInfo = Directory.CreateDirectory(proposedPath);
                    }
                    else
                    {
                        dirInfo = new DirectoryInfo(proposedPath);
                    }
                    var files = Directory.GetFiles(dirInfo.FullName, "*.shp");
                    if (files.Length == 0)
                    {
                        foreach (var item in listFiles)
                        {
                            File.Copy(item, $@"{dirInfo.FullName}\{Path.GetFileName(item)}");
                        }
                    }
                    files = Directory.GetFiles(dirInfo.FullName, "*.shp");
                    var result = MapLayersHandler.FileOpenHandler(files[0], $"{fi.Name}", layerkey: $"{fi.Name}");
                    feedBack = result.errMsg;
                    return result.success;


                }
            }

            feedBack = "Folder for LGU boundary not found";
            return false;
        }
        //public static MapInterActionHandler MapInterActionHandler { get; set; }
        public static List<int> SelectedAttributeRows
        {
            get { return _selectedShapedIDs; }
            set
            {
                if (MapLayersHandler.CurrentMapLayer != null)
                {
                    _selectedShapedIDs = value;
                    var sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;
                    if (sf.ShapefileType != ShpfileType.SHP_POINT)
                    {
                        sf.SelectionDrawingOptions.LineWidth = 4f;
                    }
                    sf.SelectNone();
                    foreach (var h in _selectedShapedIDs)
                    {
                        sf.ShapeSelected[h] = true;
                    }
                    MapLayersHandler.MapControl.Redraw();
                }
            }
        }
        public static ShapefileAttributesWindow ShapeFileAttributesWindow { get; set; }
        public static MapLayersViewModel MapLayersViewModel { get; set; }

        public static MapLayersWindow MapLayersWindow { get; set; }
    }
}
