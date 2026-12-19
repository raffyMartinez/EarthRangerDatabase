using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using AxMapWinGIS;
using MapWinGIS;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for AttributeTableWindow.xaml
    /// </summary>
    public partial class AttributeTableWindow : Window
    {
        private readonly AxMap _axMap;
        private readonly Shapefile _shapefile;
        private readonly int _layerHandle;
        private const string ShapeIndexColumn = "__ShapeIndex";

        // Guard flag to prevent infinite feedback loops between map and DataGrid
        private bool _isSyncing = false;

        public AttributeTableWindow(AxMap axMap, Shapefile shapefile, int layerHandle)
        {
            InitializeComponent();
            _axMap = axMap ?? throw new ArgumentNullException(nameof(axMap));
            _shapefile = shapefile ?? throw new ArgumentNullException(nameof(shapefile));
            _layerHandle = layerHandle;

            ConfigureSelectionStyle();
            LoadAttributeData();

            // 1. Enable interactive selection on the map and listen for map selection events
            _shapefile.Selectable = true;
            _axMap.CursorMode = tkCursorMode.cmSelection;
            _axMap.SelectionChanged += AxMap_SelectionChanged;

            // 2. Sync any shapes that were already selected before opening this window
            SyncMapToGrid();

            // 3. Clean up map event subscription when the window closes
            this.Closed += AttributeTableWindow_Closed;
        }

        private void ConfigureSelectionStyle()
        {
            _shapefile.SelectionAppearance = tkSelectionAppearance.saSelectionColor;
            _shapefile.SelectionColor = Convert.ToUInt32(
                System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow));
            _shapefile.SelectionTransparency = 180;
        }

        private void LoadAttributeData()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add(ShapeIndexColumn, typeof(int));

            //for (int f = 0; f < _shapefile.NumFields; f++)
            //{
            //    Field field = _shapefile.Field[f];
            //    Type colType = field.Type switch
            //    {
            //        FieldType.INTEGER_FIELD => typeof(int),
            //        FieldType.DOUBLE_FIELD => typeof(double),
            //        FieldType.BOOLEAN_FIELD => typeof(bool),
            //        FieldType.DATE_FIELD => typeof(DateTime),
            //        FieldType.STRING_FIELD => throw new NotImplementedException(),
            //        _ => typeof(string)
            //    };

            //    string colName = dataTable.Columns.Contains(field.Name)
            //        ? $"{field.Name}_{f}"
            //        : field.Name;

            //    dataTable.Columns.Add(colName, colType);
            //}

            for (int f = 0; f < _shapefile.NumFields; f++)
            {
                Field field = _shapefile.Field[f];
                Type coltype = typeof(string);

                switch (field.Type)
                {
                    case FieldType.INTEGER_FIELD:
                        coltype = typeof(int);
                        break;
                    case FieldType.DOUBLE_FIELD:
                        coltype = typeof(double);
                        break;
                    case FieldType.BOOLEAN_FIELD:
                        coltype = typeof(bool);
                        break;
                    case FieldType.DATE_FIELD:
                        coltype = typeof(DateTime);
                        break;
                    case FieldType.STRING_FIELD:
                        //default and assigned already
                        break;
                }

                string colName = dataTable.Columns.Contains(field.Name)
                ? $"{field.Name}_{f}"
                : field.Name;

                dataTable.Columns.Add(colName, coltype);
            }

            dataTable.BeginLoadData();
            for (int s = 0; s < _shapefile.NumShapes; s++)
            {
                DataRow row = dataTable.NewRow();
                row[ShapeIndexColumn] = s;

                for (int f = 0; f < _shapefile.NumFields; f++)
                {
                    object val = _shapefile.CellValue[f, s];
                    row[f + 1] = val ?? DBNull.Value;
                }

                dataTable.Rows.Add(row);
            }
            dataTable.EndLoadData();

            AttributeGrid.ItemsSource = dataTable.DefaultView;
        }

        private void AttributeGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == ShapeIndexColumn)
            {
                e.Cancel = true;
            }
        }

        // --- GRID -> MAP SYNCHRONIZATION ---
        private void AttributeGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing) return;

            try
            {
                _isSyncing = true;

                _shapefile.SelectNone();
                List<int> selectedIndices = new List<int>();

                foreach (var item in AttributeGrid.SelectedItems)
                {
                    if (item is DataRowView rowView)
                    {
                        int shapeIndex = Convert.ToInt32(rowView[ShapeIndexColumn]);
                        _shapefile.set_ShapeSelected(shapeIndex, true);
                        selectedIndices.Add(shapeIndex);
                    }
                }

                if (selectedIndices.Count > 0)
                {
                    PanToSelectionIfOutsideExtent(selectedIndices);
                }

                _axMap.Redraw();
                UpdateStatus(AttributeGrid.SelectedItems.Count);
            }
            finally
            {
                _isSyncing = false;
            }
        }

        // --- MAP -> GRID SYNCHRONIZATION ---

        private void PanToSelectionIfOutsideExtent(List<int> shapeIndices)
        {
            double selMinX = double.MaxValue;
            double selMinY = double.MaxValue;
            double selMaxX = double.MinValue;
            double selMaxY = double.MinValue;
            bool hasValidBounds = false;

            // Compute combined bounding box of all selected shapes
            for (int i = 0; i < shapeIndices.Count; i++)
            {
                Shape shp = _shapefile.get_Shape(shapeIndices[i]);
                if (shp == null) continue;

                Extents shpExt = shp.Extents;
                if (shpExt == null) continue;

                if (shpExt.xMin < selMinX) selMinX = shpExt.xMin;
                if (shpExt.yMin < selMinY) selMinY = shpExt.yMin;
                if (shpExt.xMax > selMaxX) selMaxX = shpExt.xMax;
                if (shpExt.yMax > selMaxY) selMaxY = shpExt.yMax;
                hasValidBounds = true;
            }

            if (!hasValidBounds) return;

            Extents mapExt = _axMap.Extents as Extents;
            if (mapExt == null) return;

            // Check if the selection bounding box is completely outside the current map view
            bool isOutside = selMaxX < mapExt.xMin ||
                             selMinX > mapExt.xMax ||
                             selMaxY < mapExt.yMin ||
                             selMinY > mapExt.yMax;

            if (isOutside)
            {
                double centerX = (selMinX + selMaxX) / 2.0;
                double centerY = (selMinY + selMaxY) / 2.0;

                // Shift map center without altering zoom level (Width and Height remain unchanged)
                mapExt.MoveTo(centerX, centerY);
                _axMap.Extents = mapExt;
            }
        }
        private void AxMap_SelectionChanged(object sender, _DMapEvents_SelectionChangedEvent e)
        {
            // Ignore selection events belonging to other layers
            if (e.layerHandle != _layerHandle || _isSyncing) return;

            SyncMapToGrid();
        }

        private void SyncMapToGrid()
        {
            try
            {
                _isSyncing = true;

                HashSet<int> selectedIndices = new HashSet<int>();
                for (int i = 0; i < _shapefile.NumShapes; i++)
                {
                    if (_shapefile.get_ShapeSelected(i))
                    {
                        selectedIndices.Add(i);
                    }
                }

                AttributeGrid.SelectedItems.Clear();
                DataRowView firstSelectedRow = null;

                DataView dataView = AttributeGrid.ItemsSource as DataView;
                if (dataView != null)
                {
                    foreach (DataRowView rowView in dataView)
                    {
                        int shapeIndex = Convert.ToInt32(rowView[ShapeIndexColumn]);
                        if (selectedIndices.Contains(shapeIndex))
                        {
                            AttributeGrid.SelectedItems.Add(rowView);

                            // Standard null check instead of C# 8.0 '??='
                            if (firstSelectedRow == null)
                            {
                                firstSelectedRow = rowView;
                            }
                        }
                    }
                }

                if (firstSelectedRow != null)
                {
                    AttributeGrid.ScrollIntoView(firstSelectedRow);
                }

                UpdateStatus(selectedIndices.Count);
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void BtnClearSelection_Click(object sender, RoutedEventArgs e)
        {
            // Clearing the grid triggers AttributeGrid_SelectionChanged, which also clears the map
            AttributeGrid.UnselectAll();
        }

        private void UpdateStatus(int selectedCount)
        {
            TxtStatus.Text = $"{selectedCount} of {_shapefile.NumShapes} features selected";
        }

        private void AttributeTableWindow_Closed(object sender, EventArgs e)
        {
            _axMap.SelectionChanged -= AxMap_SelectionChanged;
        }
    }

}
