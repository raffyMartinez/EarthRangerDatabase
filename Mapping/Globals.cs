using MapWinGIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Media.Imaging;
using System.IO;


namespace EarthRangerDatabase.Mapping
{
    public static class Globals
    {
        private static string _appPath = "";
        static Globals()
        {

            GeoProjection = new GeoProjection();
            GeoProjection.SetWgs84();
            //_appPath = System.Windows.Forms.Application.StartupPath;
            _appPath = AppDomain.CurrentDomain.BaseDirectory;

        }
        public static string ApplicationPath
        {
            get { return _appPath; }
        }
        public static uint ColorToUInt(Color color)
        {
            return (uint)((color.A << 24) | (color.R << 16) |
                          (color.G << 8) | (color.B << 0));
        }
        public static uint GetRandomColorUint()
        {
            return ColorToUInt(GetRandomColor());
        }
        public static BitmapImage BitmapToBitmapImage(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapimage = new BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();

                return bitmapimage;
            }
        }

        public static fad3MappingMode MappingMode { get; set; }
        public static Color GetRandomColor()
        {
            var random = new Random();
            return Color.FromArgb(255, Color.FromArgb(Convert.ToInt32(random.Next(0x1000000))));
        }
        public static GeoProjection GeoProjection { get; set; }
    }
}
