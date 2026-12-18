using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapWinGIS;
using AxMapWinGIS;

namespace EarthRangerDatabase.Mapping
{
    public static class CustomTileProviders
    {
        private static AxMap _mapControl;
        private static bool _isProviderSet;

        public static Dictionary<int, string> CustomTileProvidersDictionary = new Dictionary<int, string>();
        public static void SetTileProviders(AxMap mapControl)
        {
            _mapControl = mapControl;
            SetProviders();
        }
        private static void SetProviders()
        {
            CustomTileProvidersDictionary.Clear();
            if (!_isProviderSet)
            {
                int providerId = (int)tkTileProvider.ProviderCustom + 1;
                string url = "https://services.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{zoom}/{y}/{x}";

                _mapControl.Tiles.Providers.Add(
                    providerId,
                    "ESRI World Imagery",
                    url,
                    tkTileProjection.SphericalMercator,
                    0,
                    19
                );

                CustomTileProvidersDictionary.Add(providerId, "ESRI World Imagery");



                providerId = (int)tkTileProvider.ProviderCustom + 2;
                url = "https://services.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{zoom}/{y}/{x}";

                _mapControl.Tiles.Providers.Add(
                    providerId,
                    "ESRI World Street Map",
                    url,
                    tkTileProjection.SphericalMercator,
                    0,
                    19
                );

                CustomTileProvidersDictionary.Add(providerId, "ESRI World Street Map");



                providerId = (int)tkTileProvider.ProviderCustom + 3;
                url = "https://services.arcgisonline.com/ArcGIS/rest/services/World_Topo_Map/MapServer/tile/{zoom}/{y}/{x}";

                _mapControl.Tiles.Providers.Add(
                    providerId,
                    "ESRI World Topographic Map",
                    url,
                    tkTileProjection.SphericalMercator,
                    0,
                    19
                );

                CustomTileProvidersDictionary.Add(providerId, "ESRI World Topographic Map");


                //providerId = (int)tkTileProvider.ProviderCustom + 4;
                ////url = "https://openseamap.org{zoom}/{x}/{y}.png";
                ////url = "http://t1.openseamap.org/seamark/{z}/{x}/{y}.png";
                //url = "https://tiles.openseamap.org/seamark/{zoom}/{x}/{y}.png";
                //_mapControl.Tiles.Providers.Add(
                //    providerId,
                //    "OpenSeaMap Seamarks",
                //    url,
                //    tkTileProjection.SphericalMercator,
                //    0,
                //    18
                //);

                //CustomTileProvidersDictionary.Add(providerId, "OpenSeaMap");

                //_isProviderSet = true;
            }
        }
    }
}
