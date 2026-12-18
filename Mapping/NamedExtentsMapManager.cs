using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EarthRangerDatabase.Mapping;
using MapWinGIS;

namespace EarthRangerDatabase.Mapping
{
    public enum EditMode
    {
        None,
        AddNew,
        Update,
        Delete
    }
    public class NamedExtentsMapManager : IDisposable
    {

        public delegate void NamedExtentCreatedHandler(LayerEventArg e);
        public event NamedExtentCreatedHandler ExtentCreated;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                ExtentShapefile = null;
                _mapInterActionHandler.ExtentCreated -= MapInterActionHandler_ExtentCreated;
                _mapInterActionHandler = null;
            }
            // free native resources if there are any.
        }
        private MapInterActionHandler _mapInterActionHandler;
        public MapInterActionHandler MapInterActionHandler
        {
            get { return _mapInterActionHandler; }
            set
            {
                _mapInterActionHandler = value;
                _mapInterActionHandler.ExtentCreated += MapInterActionHandler_ExtentCreated;
            }
        }
        public Shapefile ExtentShapefile { get; private set; }
        public EditMode EditMode { get; set; }


        public NamedExtentsMapManager()
        {

            //MapWindowManager.MapControl.MapCursor = tkCursor.crsrCross;
            //MapWindowManager.MapControl.CursorMode = tkCursorMode.cmSelection;
            EnableMapInteraction = true;
        }
        public int ExtentShapefileHandle { get; private set; }
        public string ExtentName { get; set; }
        public System.Windows.Window Owner { get; set; }
        public void CleanUp()
        {
            Dispose();
            //MapInterActionHandler.ExtentCreated -= MapInterActionHandler_ExtentCreated;
        }
        private void MapInterActionHandler_ExtentCreated(MapInterActionHandler s, LayerEventArg e)
        {
            switch (EditMode)
            {
                case EditMode.AddNew:
                case EditMode.Update:
                    //string extentName;
                    //if (((Views.NamedExtentsWindow)Owner).AcceptName(  out  extentName))
                    Views.ProvideNameDialogWindow pndw = new Views.ProvideNameDialogWindow();
                    pndw.DialogTitle = "Provide name of new extent";
                    if ((bool)pndw.ShowDialog())
                    {
                        ExtentName = pndw.NameProvided;
                        ExtentShapefile = new Shapefile();
                        if (ExtentShapefile.CreateNewWithShapeID("", ShpfileType.SHP_POLYGON))
                        {
                            var h_fld = ExtentShapefile.EditAddField("Name", FieldType.STRING_FIELD, 1, 1);
                            ExtentShapefile.Field[h_fld].Alias = "Name of extent";
                            ExtentShapefile.Key = "named_extent";
                            ExtentShapefile.GeoProjection = MapInterActionHandler.MapControl.GeoProjection;
                            ExtentShapefile.CollisionMode = tkCollisionMode.AllowCollisions;

                            int h_shp = ExtentShapefile.EditAddShape(e.SelectionExtent.ToShape());
                            if (h_shp >= 0)
                            {
                                ExtentShapefile.EditCellValue(ExtentShapefile.FieldIndexByName["Name"], h_shp, ExtentName);
                                ExtentShapefileHandle = MapWindowManager.MapLayersHandler.AddLayer(ExtentShapefile, ExtentName);
                                if (ExtentShapefileHandle >= 0)
                                {
                                    FormatExtent(ExtentShapefile);
                                }

                                var lyArg = new LayerEventArg(layerName: ExtentName);
                                lyArg.Shapefile = ExtentShapefile;

                                Entities.NamedExtent nex = new Entities.NamedExtent
                                {
                                    ExtentName = ExtentName,
                                    Extents = ExtentShapefile.Extents,
                                    NamedExtentID = Entities.NamedExtentRepository.MaxRecordNumber() + 1
                                };

                                if (Database.Globals.NamedExtentViewModel.AddToRepo(nex))
                                {
                                    ExtentCreated?.Invoke(lyArg);
                                }
                            }
                        }
                    }
                    break;
            }
        }

        public bool EnableMapInteraction { get; set; }
        public static void FormatExtent(Shapefile extentShapeFile)
        {

            extentShapeFile.DefaultDrawingOptions.FillTransparency = 0.25F;

            LinePattern lp = new LinePattern();


            MapWindowManager.MapLayersHandler.ClearAllSelections();
            //MapWindowManager.MapControl.Redraw();
        }
    }
}
