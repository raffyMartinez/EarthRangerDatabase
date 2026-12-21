using System;
using MapWinGIS;

public class RandomPointGenerator
{
    private readonly Random _rand = new Random();

    /// <summary>
    /// Creates one random point inside every selected polygon and adds it to the target point shapefile.
    /// </summary>
    /// <param name="polygonSf">The source polygon Shapefile with selected shapes.</param>
    /// <param name="pointSf">The destination point Shapefile (must be opened and in editing mode, or newly created).</param>
    /// <returns>The number of points created.</returns>
    public int GenerateRandomPointsInSelectedPolygons(Shapefile polygonSf, Shapefile pointSf)
    {
        if (polygonSf == null || pointSf == null)
            throw new ArgumentNullException("Shapefiles cannot be null.");

        if (polygonSf.NumSelected == 0)
            return 0;

        // Ensure the destination point shapefile is in editing mode
        bool wasEditing = pointSf.EditingShapes;
        if (!wasEditing)
        {
            pointSf.StartEditingShapes(true);
        }

        int createdCount = 0;

        try
        {
            for (int i = 0; i < polygonSf.NumShapes; i++)
            {
                // Skip unselected shapes
                if (!polygonSf.ShapeSelected[i])
                    continue;

                Shape polyShape = polygonSf.Shape[i];
                if (polyShape == null || polyShape.IsEmpty)
                    continue;

                // Get a valid random coordinate inside this specific polygon
                Point randomPt = GetRandomPointInsidePolygon(polygonSf, i, polyShape.Extents);

                if (randomPt != null)
                {
                    // Create a new point shape
                    Shape newPointShape = new Shape();
                    newPointShape.Create(ShpfileType.SHP_POINT);
                    newPointShape.AddPoint(randomPt.x, randomPt.y);

                    // Add the new shape to the point shapefile
                    int newShapeIndex = pointSf.NumShapes;
                    if (pointSf.EditInsertShape(newPointShape, ref newShapeIndex))
                    {
                        createdCount++;
                    }
                }
            }
        }
        finally
        {
            // Save edits if we started the edit session inside this method
            if (!wasEditing)
            {
                pointSf.StopEditingShapes(true, true);
            }
        }

        return createdCount;
    }

    private Point GetRandomPointInsidePolygon(Shapefile polygonSf, int shapeIndex, Extents bounds)
    {
        // Safety cap to prevent infinite loops on "degenerate!"/zero-area polygons
        const int maxAttempts = 10000;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            double rx = bounds.xMin + (_rand.NextDouble() * (bounds.xMax - bounds.xMin));
            double ry = bounds.yMin + (_rand.NextDouble() * (bounds.yMax - bounds.yMin));

            // PointInShape checks against the actual polygon geometry, including holes and multi-parts
            if (polygonSf.PointInShape(shapeIndex, rx, ry))
            {
                Point pt = new Point();
                pt.x = rx;
                pt.y = ry;
                return pt;
            }
        }

        // Fallback: If the polygon is extremely thin/sliver-like and random sampling misses,
        // use InteriorPoint (guaranteed to lie inside the polygon).
        return polygonSf.Shape[shapeIndex].InteriorPoint;
    }
}
