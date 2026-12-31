using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using MapWinGIS;
namespace EarthRangerDatabase.Mapping
{
    public static class CommonLayersManager
    {
         
        private static MapLayersHandler _mapLayersHandler;
        public static string LayersFolder = $@"{AppDomain.CurrentDomain.BaseDirectory}\Layers";

        public static MapLayer GetMapLayer(out string feedback, string key)
        {
            feedback = string.Empty;
            var ml = MapLayersHandler.get_MapLayerByKey(key);
            if (ml == null)
            {
                feedback = "Layer not found";
            }
            return ml;
        }
        public static MapLayersHandler MapLayersHandler
        {
            get { return _mapLayersHandler; }
            set
            {
                _mapLayersHandler = value;
                //MapLayersViewModel = new MapLayersViewModel(_mapLayersHandler);
            }
        }

        public static Shapefile LoadWPSFishingGrounds()
        {
            if (Directory.Exists($@"{LayersFolder}\wps fishing grounds"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\wps fishing grounds", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        if (MapLayersHandler.FileOpenHandler(
                            fileName: files[0],
                            layerName: "WPS fishing grounds",
                            layerkey: "wps_fg",
                            isVisible: false,
                            showInLayersUI: false
                            ).success)
                        {
                            var ml = MapLayersHandler.get_MapLayerByKey("wps_fg");
                            var sf = ml.LayerObject as Shapefile;
                            sf.Labels.Generate("[FGName]", tkLabelPositioning.lpCentroid, false);
                            sf.Labels.FontName = "Arial";
                            sf.Labels.FontSize = 10;
                            sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                            sf.Labels.HaloVisible = true; // Adds a halo for readability
                            sf.Labels.FrameVisible = false;

                            sf.DefaultDrawingOptions.FillVisible = false;
                            sf.DefaultDrawingOptions.LineVisible = true;

                            sf.SelectionAppearance = tkSelectionAppearance.saDrawingOptions;
                            sf.SelectionDrawingOptions.FillVisible = false;
                            sf.SelectionDrawingOptions.LineColor = new Utils().ColorByName(tkMapColor.Yellow);
                            sf.SelectionDrawingOptions.LineWidth = 2;

                            // 5. Make sure labels are visible and redraw the map
                            sf.Labels.Visible = true;
                            return sf;
                        }

                    }
                }
            }
            return null;
        }


        public static bool AddWPSFishingGroundsEx(out string feedBack, bool isVisible, bool isLabelled = false)
        {
            feedBack = string.Empty;
            var sf = LoadWPSFishingGrounds();
            if (sf != null)
            {
                if (isVisible)
                {
                    //MapLayersHandler.
                }
                if (isLabelled)
                {
                    sf.Labels.Generate("[FGName]", tkLabelPositioning.lpCentroid, false);
                    sf.Labels.FontName = "Arial";
                    sf.Labels.FontSize = 10;
                    sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                    sf.Labels.HaloVisible = true; // Adds a halo for readability
                    sf.Labels.FrameVisible = false;

                    sf.DefaultDrawingOptions.FillVisible = false;
                    sf.DefaultDrawingOptions.LineVisible = true;

                    // 5. Make sure labels are visible and redraw the map
                    sf.Labels.Visible = true;

                }
                return true;
            }
            else
            {
                feedBack = "File not found or folder for WPS fishing grounds not found";
                return false;
            }
        }

        public static string ErrorMessage { get; set; }

        public async static Task<bool> AddChart(string chartName,  bool isVisible)
        {
            ErrorMessage = string.Empty;
            if (Directory.Exists($@"{LayersFolder}\charts"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\charts", $"{chartName}.tif");
                if (files.Length > 0)
                {
                    //var img = new MapWinGIS.Image();
                    //if (img.Open($@"{files[0]}", MapWinGIS.ImageType.USE_FILE_EXTENSION, false, null))
                    //{
                    //    int layerHandle = MapLayersHandler.MapControl.AddLayer(img, true);
                    //    // Optional: set projection/visibility checks if needed
                    //}

                    //var result = MapLayersHandler.FileOpenHandler(files[0], $"Chart {chartName}", layerkey: $"chart_{chartName}", isVisible: isVisible);
                    var success= await MapLayersHandler.FileOpenHandlerForImage(files[0], $"Chart {chartName}", layerkey: $"chart_{chartName}", isVisible: isVisible);
                    ErrorMessage = MapLayersHandler.ErrorMessage;
                    return success;
                }
                else
                {
                    ErrorMessage= "File not found";
                }
            }
            ErrorMessage= "Folder charts not found";
            return false;
        }

        public static bool AddPayaos(out string feedBack, bool isVisible, bool isLabelled = false)
        {
            if (Directory.Exists($@"{LayersFolder}\payaos"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\payaos", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "Payaos", layerkey: "payaos", isVisible: isVisible);

                        MapWinGIS.Shapefile sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;

                        var opts = sf.DefaultDrawingOptions;
                        opts.PointType = MapWinGIS.tkPointSymbolType.ptSymbolFontCharacter;
                        opts.FontName = "Wingdings";
                        opts.PointCharacter = 110; // solid filled square 
                        opts.PointSize = 12;
                        opts.FillColor = new Utils().ColorByName(tkMapColor.Purple);

                        var sel_opts = sf.SelectionDrawingOptions;
                        sel_opts.PointType = opts.PointType;
                        sel_opts.FontName = opts.FontName;
                        sel_opts.PointCharacter = opts.PointCharacter;
                        sel_opts.PointSize = opts.PointSize;
                        sel_opts.FillColor = new Utils().ColorByName(tkMapColor.Yellow);

                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for payaos not found";
            return false;
        }
        public static bool AddCGStationsPoints(out string feedBack, bool isVisible, bool isLabelled = false)
        {
            if (Directory.Exists($@"{LayersFolder}\cg stations"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\cg stations", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "Coast Guard stations", layerkey: "cg_stations", isVisible: isVisible);
                        if (isLabelled)
                        {
                            MapWinGIS.Shapefile sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;

                            int fieldIndex = sf.get_FieldIndexByName("Name of St");
                            if (fieldIndex != -1)
                            {
                                MapWinGIS.Field fld = sf.get_Field(fieldIndex);
                                fld.Alias = "Name of station";
                            }

                            fieldIndex = sf.get_FieldIndexByName("Radio Inst");
                            if (fieldIndex != -1)
                            {
                                MapWinGIS.Field fld = sf.get_Field(fieldIndex);
                                fld.Alias = "Is radio installed";
                            }

                            fieldIndex = sf.get_FieldIndexByName("Type of Ra");
                            if (fieldIndex != -1)
                            {
                                MapWinGIS.Field fld = sf.get_Field(fieldIndex);
                                fld.Alias = "Type of radio";
                            }

                            sf.Labels.Generate("[Name of St]", tkLabelPositioning.lpCentroid, false);
                            sf.Labels.FontName = "Arial";
                            sf.Labels.FontSize = 10;
                            sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                            sf.Labels.HaloVisible = true; // Adds a halo for readability
                            sf.Labels.HaloSize = 2;
                            sf.Labels.FrameVisible = false;

                            var opts = sf.DefaultDrawingOptions;
                            opts.PointType = MapWinGIS.tkPointSymbolType.ptSymbolFontCharacter;
                            opts.FontName = "Wingdings";
                            opts.PointCharacter = 171; // 5-pointed star in Wingdings (172 = outlined star)
                            opts.PointSize = 12;
                            opts.FillColor = new Utils().ColorByName(tkMapColor.OrangeRed);

                            var sel_opts = sf.SelectionDrawingOptions;
                            sel_opts.PointType = opts.PointType;
                            sel_opts.FontName = opts.FontName;
                            sel_opts.PointCharacter = opts.PointCharacter;
                            sel_opts.PointSize = opts.PointSize;
                            sel_opts.FillColor = new Utils().ColorByName(tkMapColor.Yellow);


                            // 5. Make sure labels are visible and redraw the map
                            sf.Labels.Visible = true;

                        }
                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for WPS fishing grounds not found";
            return false;
        }
        public static bool AddWPSFishingGrounds(out string feedBack, bool isVisible, bool isLabelled = false)
        {
            if (Directory.Exists($@"{LayersFolder}\wps fishing grounds"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\wps fishing grounds", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "WPS fishing grounds", layerkey: "wps_fg", isVisible: isVisible);
                        if (isLabelled)
                        {
                            MapWinGIS.Shapefile sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;
                            sf.Labels.Generate("[FGName]", tkLabelPositioning.lpCentroid, false);
                            sf.Labels.FontName = "Arial";
                            sf.Labels.FontSize = 10;
                            sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                            sf.Labels.HaloVisible = true; // Adds a halo for readability
                            sf.Labels.FrameVisible = false;

                            sf.DefaultDrawingOptions.FillVisible = false;
                            sf.DefaultDrawingOptions.LineVisible = true;

                            // 5. Make sure labels are visible and redraw the map
                            sf.Labels.Visible = true;

                        }
                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for WPS fishing grounds not found";
            return false;
        }
        public static bool AddSCSFeatures(out string feedBack, bool isVisible, bool isLabeled = false)
        {
            if (Directory.Exists($@"{LayersFolder}\scs features"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\scs features", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "South China Sea features", layerkey: "scs_features", isVisible: isVisible);
                        if (isLabeled)
                        {
                            MapWinGIS.Shapefile sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;
                            sf.Labels.Generate("[ph_name]", tkLabelPositioning.lpCentroid, false);
                            sf.Labels.FontName = "Arial";
                            sf.Labels.FontSize = 10;
                            sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                            sf.Labels.HaloVisible = true; // Adds a halo for readability
                            sf.Labels.FrameVisible = false;

                            var opts = sf.DefaultDrawingOptions;
                            opts.PointType = MapWinGIS.tkPointSymbolType.ptSymbolFontCharacter;
                            opts.FontName = "Wingdings 2";
                            opts.PointCharacter = 192; // solid pentagon
                            opts.PointSize = 12;
                            opts.FillColor = new Utils().ColorByName(tkMapColor.LimeGreen);

                            var sel_opts = sf.SelectionDrawingOptions;
                            sel_opts.PointType = opts.PointType;
                            sel_opts.FontName = opts.FontName;
                            sel_opts.PointCharacter = opts.PointCharacter;
                            sel_opts.PointSize = opts.PointSize;
                            sel_opts.FillColor = new Utils().ColorByName(tkMapColor.Yellow);

                            // 5. Make sure labels are visible and redraw the map
                            sf.Labels.Visible = true;

                        }
                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for SCS Features not found";
            return false;
        }
        public static bool AddFMABoundaryLines(out string feedBack, bool isVisible)
        {
            if (Directory.Exists($@"{LayersFolder}\fma boundary"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\fma boundary", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "FMA boundaries", layerkey: "fma_boundaries", isVisible: isVisible);
                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for FMA boundaries not found";
            return false;
        }

        //public static bool AddLGUPoblacion(out string feedback, bool isVisible)
        //{
        //}

        public static bool AddLGUPoblacion(out string feedback, bool isVisible, bool isLabeled = false)
        {
            if (Directory.Exists($@"{LayersFolder}\municipal_pt"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\municipal_pt", "*.shp");
                if (files.Length > 0)
                {
                    var result = MapLayersHandler.FileOpenHandler(files[0], "LGU poblacion", layerkey: "lgu_poblacion", isVisible: isVisible);
                    Shapefile sf = (Shapefile)MapLayersHandler.CurrentMapLayer.LayerObject;
                    sf.DefaultDrawingOptions.PointShape = tkPointShapeType.ptShapeCircle;
                    sf.DefaultDrawingOptions.PointSize = 4;
                    sf.DefaultDrawingOptions.FillColor = new Utils().ColorByName(tkMapColor.Chartreuse);
                    sf.DefaultDrawingOptions.LineVisible = true;
                    sf.DefaultDrawingOptions.LineColor = new Utils().ColorByName(tkMapColor.White);

                    if (isLabeled)
                    {
                        sf.Labels.Generate("[MUNICIPALI]", tkLabelPositioning.lpCentroid, false);
                        sf.Labels.FontName = "Arial";
                        sf.Labels.FontSize = 8;
                        sf.Labels.FontBold = true;
                        sf.Labels.FontColor = 0; // RGB integer (0 = Black)
                        sf.Labels.HaloVisible = true; // Adds a halo for readability
                        sf.Labels.FrameVisible = false;

                        // 5. Make sure labels are visible and redraw the map
                        sf.Labels.Visible = true;

                    }
                    feedback = result.errMsg;
                    return result.success;
                }
                else
                {
                    feedback = "File not found";
                    return false;
                }
            }
            feedback = "Folder of reef area not found";
            return false;


        }
        public static bool AddReefArea(out string feedback, bool isVisible)
        {
            if (Directory.Exists($@"{LayersFolder}\reef area"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\reef area", "*.shp");
                if (files.Length > 0)
                {
                    var result = MapLayersHandler.FileOpenHandler(files[0], "Reef area", layerkey: "reef_area", isVisible: isVisible);
                    var sf = (Shapefile)MapLayersHandler.MapLayers[MapLayersHandler.NumLayers - 1].LayerObject;
                    sf.DefaultDrawingOptions.FillColor = new Utils().ColorByName(tkMapColor.DodgerBlue);
                    sf.DefaultDrawingOptions.LineVisible = false;
                    feedback = result.errMsg;
                    return result.success;
                }
                else
                {
                    feedback = "File not found";
                    return false;
                }
            }
            feedback = "Folder of reef area not found";
            return false;
        }
        public static bool AddMunicipalWaterLines(out string feedBack, bool isVisible)
        {
            if (Directory.Exists($@"{LayersFolder}\municipal waters lines"))
            {
                var files = Directory.GetFiles($@"{LayersFolder}\municipal waters lines", "*.shp");
                {
                    if (files.Length >= 0)
                    {
                        var result = MapLayersHandler.FileOpenHandler(files[0], "Municipal waters", layerkey: "municipal_waters", isVisible: isVisible);
                        feedBack = result.errMsg;
                        return result.success;
                    }
                    else
                    {
                        feedBack = "File not found";
                    }
                }
            }
            feedBack = "Folder for municipal waters not found";
            return false;
        }
    }
}
