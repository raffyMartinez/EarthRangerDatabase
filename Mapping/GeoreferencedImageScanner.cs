using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MapWinGIS;

public static class GeoreferencedImageScanner
{
    private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".tif", ".tiff", ".png"
    };

    private static readonly string[] WorldFileExtensions = { ".jgw", ".tfw", ".pgw", ".wld", ".jpgw", ".tifw", ".pngw" };

    public static List<string> FindGeoreferencedImages(string rootFolder)
    {
        var validFiles = new List<string>();

        if (string.IsNullOrWhiteSpace(rootFolder) || !Directory.Exists(rootFolder))
            return validFiles;

        // Recursively scan all files matching the image extensions
        var candidateFiles = Directory.EnumerateFiles(rootFolder, "*.*", SearchOption.AllDirectories)
                                      .Where(f => SupportedExtensions.Contains(Path.GetExtension(f)));

        foreach (var file in candidateFiles)
        {
            if (IsGeoreferencedForMapWinGIS(file))
            {
                validFiles.Add(file);
            }
        }

        return validFiles;
    }

    private static bool IsGeoreferencedForMapWinGIS(string filePath)
    {
        // Fast check: look for standard GIS sidecar files (.prj or world files)
        string dir = Path.GetDirectoryName(filePath);
        string nameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
        string basePath = Path.Combine(dir, nameWithoutExt);

        bool hasPrjFile = File.Exists(basePath + ".prj") || File.Exists(filePath + ".aux.xml");
        bool hasWorldFile = WorldFileExtensions.Any(ext => File.Exists(basePath + ext));

        // Open header/metadata in MapWinGIS (InRam = false avoids loading full pixels into memory)
        var img = new Image();
        if (!img.Open(filePath, ImageType.USE_FILE_EXTENSION, false, null))
            return false;

        try
        {
            // 1. Check if MapWinGIS/GDAL detected an embedded CRS (e.g., GeoTIFF) or .prj
            bool hasProjection = (img.GeoProjection != null && !img.GeoProjection.IsEmpty)
                                 || !string.IsNullOrWhiteSpace(img.GetProjection());

            // 2. Check if image extents differ from raw pixel dimensions (origin 0,0 and 1 unit/pixel)
            bool hasNonPixelExtents = img.Extents != null &&
                (Math.Abs(img.Extents.xMin) > 1e-6 ||
                 Math.Abs(img.Extents.yMax) > 1e-6 ||
                 Math.Abs(img.OriginalDX - 1.0) > 1e-6 ||
                 Math.Abs(Math.Abs(img.OriginalDY) - 1.0) > 1e-6);

            return hasProjection || hasPrjFile || (hasWorldFile && hasNonPixelExtents);
        }
        finally
        {
            img.Close();
        }
    }
}

