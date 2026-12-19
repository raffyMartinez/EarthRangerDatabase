using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using EarthRangerDatabase.Mapping;
using EarthRangerDatabase.Database;
using System.Data;
using MapWinGIS;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for ShapefileAttributesWindow.xaml
    /// </summary>
    public partial class ShapefileAttributesWindow : Window
    {
        private MapInterActionHandler _mapInterActionHandler;
        private static ShapefileAttributesWindow _instance;
            private bool _gridWaslClicked = false;
        public ShapefileAttributesWindow(MapInterActionHandler mapInterActionHandler)
        {
            InitializeComponent();
            Closing += OnWindowClosing;
            Closed += OnWindowClosed;
            Loaded += ShapeFileAttributesWindow_Loaded;

            _mapInterActionHandler = mapInterActionHandler;
            _mapInterActionHandler.ShapesSelected += _mapInterActionHandler_ShapesSelected;
            _mapInterActionHandler.SelectionCleared += _mapInterActionHandler_SelectionCleared;
            _mapInterActionHandler.MapLayersHandler.CurrentLayer += MapLayersHandler_CurrentLayer;
            _mapInterActionHandler.MapLayersHandler.OnVisibilityExpressionSet += MapLayersHandler_OnVisibilityExpressionSet;
            _mapInterActionHandler.MapLayersHandler.AllSelectionsCleared += MapLayersHandler_AllSelectionsCleared;
        }
        public Shapefile ShapeFile { get; set; }
        private void MapLayersHandler_AllSelectionsCleared(object sender, EventArgs e)
        {
            dataGridAttributes.SelectedItems.Clear();
            ShowShapeFileAttribute();
        }
        private void MapLayersHandler_OnVisibilityExpressionSet(MapLayersHandler s, LayerEventArg e)
        {
            //ShowShapeFileAttribute();
            dataGridAttributes.SelectedItems.Clear();
            //dataGridAttributes.ItemsSource = null;
            //ShapeFile = (Shapefile)MapWindowManager.MapLayersHandler[e.LayerHandle].LayerObject;
            ShapeFile = e.Shapefile;
            ShowShapeFileAttribute();
        }
        private void MapLayersHandler_CurrentLayer(MapLayersHandler s, LayerEventArg e)
        {
            ShapeFile = s.CurrentMapLayer.LayerObject as Shapefile;
            ShowShapeFileAttribute();
        }

        private void _mapInterActionHandler_SelectionCleared(object sender, EventArgs e)
        {
            dataGridAttributes.SelectedItems.Clear();
            ShowShapeFileAttribute();

        }
        public void ShowShapeFileAttribute()
        {
            if(ShapefileAttributeTableManager.MapInterActionHandler==null)
            {
                ShapefileAttributeTableManager.MapInterActionHandler = _mapInterActionHandler;
            }
            dataGridAttributes.DataContext = ShapefileAttributeTableManager.SetupAttributeTable(ShapeFile);
            labelTitle.Content = ShapefileAttributeTableManager.DataCaption;

        }
        private void _mapInterActionHandler_ShapesSelected(MapInterActionHandler s, LayerEventArg e)
        {
            if (((Shapefile)MapWindowManager.MapLayersHandler[e.LayerHandle].LayerObject).FieldIndexByName["MWShapeID"] >= 0)
            {
                _gridWaslClicked = false;
                if (e.SelectedIndexes.Count() == 1)
                {
                    _gridWaslClicked = true;
                    if (dataGridAttributes.Items.Count == 1)
                    {

                        dataGridAttributes.DataContext = ShapefileAttributeTableManager.SetupAttributeTable(ShapeFile, true);
                        for (int x = 0; x < e.SelectedIndexes.Count(); x++)
                        {
                            foreach (DataRowView item in dataGridAttributes.Items)
                            {
                                if (item.Row.Field<int>("MWShapeID") == e.SelectedIndexes[0])
                                {
                                    //dataGridAttributes.SelectedItem = item;
                                    dataGridAttributes.SelectedItems.Add(item);
                                    //break;
                                }
                            }
                        }
                        var t = dataGridAttributes.LayoutTransform;

                    }
                    else
                    {
                        foreach (DataRowView item in dataGridAttributes.Items)
                        {

                            if (item.Row.Field<int>("MWShapeID") == e.SelectedIndexes[0])
                            {
                                dataGridAttributes.SelectedItem = item;
                                dataGridAttributes.ScrollIntoView(dataGridAttributes.SelectedItem);
                            }
                        }
                    }
                }
                else
                {
                    //dataGridAttributes.DataContext = ShapefileAttributeTableManager.SetupAttributeTable(ShapeFile,true);
                    ShowShapeFileAttribute();
                    for (int x = 0; x < e.SelectedIndexes.Count(); x++)
                    {
                        foreach (DataRowView item in dataGridAttributes.Items)
                        {
                            if (item.Row.Field<int>("MWShapeID") == e.SelectedIndexes[0])
                            {
                                //dataGridAttributes.SelectedItem = item;
                                dataGridAttributes.SelectedItems.Add(item);
                                //break;
                            }
                        }
                    }
                }
            }

        }

        private void ShapeFileAttributesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            MapWindowManager.ShapeFileAttributesWindow = this;
        }
        public static ShapefileAttributesWindow GetInstance(MapInterActionHandler mapInterActionHandler)
        {
            if (_instance == null) _instance = new ShapefileAttributesWindow(mapInterActionHandler);
            return _instance;
        }
        private void OnWindowClosed(object sender, EventArgs e)
        {
            _instance = null;
        }
        private void CleanUp()
        {
            _mapInterActionHandler.ShapesSelected -= _mapInterActionHandler_ShapesSelected;
            _mapInterActionHandler.SelectionCleared -= _mapInterActionHandler_SelectionCleared;
            _mapInterActionHandler.MapLayersHandler.CurrentLayer -= MapLayersHandler_CurrentLayer;
            _mapInterActionHandler.MapLayersHandler.AllSelectionsCleared -= MapLayersHandler_AllSelectionsCleared;
            _mapInterActionHandler = null;


        }
        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CleanUp();
            this.SavePlacement();
            MapWindowManager.ShapeFileAttributesWindow = null;
            MapWindowManager.MappingWindow.Focus();
        }
        private void OnDataGridPreivewNouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _gridWaslClicked = true;
            }
        }

        private void OnDataGridNouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _gridWaslClicked = true;
            }
        }
        private void OnDataGridSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridAttributes.SelectedItems.Count >= 1)
            {

            }
        }
        private void OnDataGridSelectionChangedEx(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridAttributes.SelectedItems.Count >= 1)
            {

                try
                {
                    DataColumn col = ((DataRowView)e.AddedItems[0]).Row.Table.Columns["MWShapeID"];
                    if (col == null)
                    {
                        return;
                        //Global.Settings.
                    }
                    if (col != null)
                    {
                        List<int> selectedIDs = new List<int>();
                        foreach (DataRowView row in ((DataGrid)sender).SelectedItems)
                        {
                            selectedIDs.Add(row.Row.Field<int>(col));
                        }

                        if (_gridWaslClicked)
                        {
                            MapWindowManager.SelectedAttributeRows = selectedIDs;
                            _gridWaslClicked = false;
                        }

                        if (dataGridAttributes.SelectedItems.Count == 1)
                        {
                            SelectedGridRowsSummaryWindow.Instance()?.Close();
                        }
                        else
                        {
                            var summaryWindow = SelectedGridRowsSummaryWindow.GetInstance();
                            summaryWindow.Owner = this;
                            if (summaryWindow.Visibility == Visibility.Visible)
                            {
                                summaryWindow.BringIntoView();
                            }
                            else
                            {
                                summaryWindow.Show();
                                summaryWindow.GetSelectedShapes();
                            }

                        }

                        if (dataGridAttributes.SelectedItems.Count == 1 &&
                            ShapeFile.Key == "points of fishing ground grid")
                        {
                            col = ((DataRowView)e.AddedItems[0]).Row.Table.Columns["Identifier"];
                            int unloadID = (int)((DataRowView)e.AddedItems[0]).Row.ItemArray[col.Ordinal];
                            //var pids = NSAP_ODK.Entities.Database.VesselUnloadRepository.GetParentIDs(unloadID);
                            //VesselUnload = pids.VesselUnload;
                        }
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    //ignore
                }
                catch (Exception ex)
                {
                    Logger.Log(ex);
                }
            }

        }

        private void OnDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void OnButtonCLick(object sender, RoutedEventArgs e)
        {

        }
    }
}
