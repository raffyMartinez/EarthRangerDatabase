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
using System.Windows.Navigation;
using System.Windows.Shapes;
using EarthRangerDatabase.Database;

namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for DataGraphicSummaryPage.xaml
    /// </summary>
    public partial class DataGraphicSummaryPage : Page
    {
        private DateTime _basedOnDate;
        public DataGraphicSummaryPage()
        {
            InitializeComponent();
            dataGridFisherPOStats.AutoGeneratingColumn += OnDataGridFisherPOStats_AutoGeneratingColumn;
        }
        public static string SplitCamelCaseLinq(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            return new string(input.SelectMany((c, i) =>
                i > 0 && char.IsUpper(c)
                    ? new[] { ' ', char.ToLower(c) }
                    : new[] { i == 0 ? char.ToLower(c) : c }
            ).ToArray());
        }
        private void OnDataGridFisherPOStats_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.Column is DataGridTextColumn textColumn && textColumn.Binding is Binding binding)
            {
                binding.Converter = new ZeroToBlankConverter();
            }

            if (e.Column.Header.ToString() == "IUUFEvents")
            {
                e.Column.Header = "IUUF events";
            }
            else if (e.Column.Header.ToString() == "MalignEvents")
            {
                e.Column.Header = "Malign events";
            }
            else
            {
                var h = SplitCamelCaseLinq(e.Column.Header.ToString());
                e.Column.Header = char.ToUpper(h[0]) + h.Substring(1);
            }
        }

        public void SetSummaryPageContent(DateTime basedOnDate)
        {
            _basedOnDate = basedOnDate;
            labelDateAsOf.Content = $"as of {basedOnDate.ToString("MMMM dd, yyyy")}";
            labelTotalCatch.Content = Database.Globals.ER_monitoring_event_VM.GetTotalCatchAllSpecies(basedOnDate).ToString("N1");
            labelNumberOfBoatsAtSeaCount.Content = Database.Globals.ER_monitoring_event_VM.GetNumberOfBoatsAtSea(basedOnDate);
            labelIUUIncidentCount.Content = Database.Globals.ER_monitoring_event_VM.GetNumberOfIUUIncidents(basedOnDate);
            labelOverdueCount.Content = Database.Globals.ER_monitoring_event_VM.GetNumberOfOverdueBoats(basedOnDate);

            List<string> orgs = Database.Globals.ER_monitoring_event_VM.FisherPONames;
            var stats = Database.Globals.ER_monitoring_event_VM.GetFisherOrgStats(basedOnDate);
            dataGridFisherPOStats.AutoGenerateColumns = true;
            dataGridFisherPOStats.ItemsSource = stats;

        }

        private void OnDataGridCellChanged(object sender, EventArgs e)
        {
            Globals.SelectedCellFromDataGrid = null;
            var dg = (DataGrid)sender;
            var currentCell = dg.CurrentCell;
            var dr = dg.ItemContainerGenerator.ContainerFromItem(currentCell.Item);
            if (dr != null)
            {
                Globals.SelectedCellFromDataGrid = new SelectedCellFromDataGrid
                {
                    DataGrid = dg,
                    RowHeader = ((DataGridRow)dr).Item.GetType().GetProperty("OrgName")?.GetValue(((DataGridRow)dr).Item, null).ToString(),
                    SelectedDate = _basedOnDate,
                    ColumnHeader = currentCell.Column.Header.ToString().Replace(" ", "").ToLower(),
                    CellContent = ((TextBlock)currentCell.Column.GetCellContent(currentCell.Item)).Text,
                    Context = "fisherorg_summary"
                };

                if (Views.EventDetailsWindow.WindowIsLoaded)
                {
                    Views.EventDetailsWindow.Instance.SelectedCellFromDataGrid = Database.Globals.SelectedCellFromDataGrid;
                }
            }
        }

        private void OnGridMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Globals.SelectedCellFromDataGrid != null)
            {
                Window parentWindow = Window.GetWindow(this);

                if (parentWindow != null)
                {
                    // You can now interact with the window or check its type
                    if (parentWindow is MainWindow mainWindow)
                    {
                        //EventDetailsWindow edw = new EventDetailsWindow();
                        //edw.Owner = parentWindow;
                        //edw.Show();
                        EventDetailsWindow edw = Views.EventDetailsWindow.GetInstance(parentWindow);
                        //edw.Owner = this;
                        if (edw.IsVisible)
                        {
                            edw.BringIntoView();

                        }
                        else
                        {
                            edw.Show();
                        }
                        edw.SelectedCellFromDataGrid = Database.Globals.SelectedCellFromDataGrid;
                    }
                }
            }
        }
        private void OnContextMenuClicked(object sender, RoutedEventArgs e)
        {
            MenuItem mi = (MenuItem)sender;
            string itemName = mi.Name;
            switch (itemName)
            {
                case "menuCopyText":
                    break;
                case "menuShowArrivals":
                    break;
            }
        }
        private void OnCreateContextMenu(object sender, MouseButtonEventArgs e)
        {
            var contextMenuSender = sender.GetType().Name;
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = null;

            switch (contextMenuSender)
            {
                case "DataGrid":
                    menuItem = new MenuItem { Header = "Copy text", Name = "menuCopyText" };
                    menuItem.Click += OnContextMenuClicked; ;
                    contextMenu.Items.Add(menuItem);

                    menuItem = new MenuItem { Header = "Show arrivals on this date", Name = "menuShowArrivals" };
                    menuItem.Click += OnContextMenuClicked; ;
                    contextMenu.Items.Add(menuItem);
                    break;
            }

            contextMenu.IsOpen = true;
        }
    }
}
