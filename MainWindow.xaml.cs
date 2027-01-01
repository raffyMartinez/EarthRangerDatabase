using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
using AxMapWinGIS;
using EarthRangerDatabase.Database;
using EarthRangerDatabase.Mapping;
using MapWinGIS;
using EarthRangerDatabase.Views;
using System.Diagnostics;

namespace EarthRangerDatabase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //private MapLegendManager _legendManager;
        private string _contextMenuSender;
        private bool _mappingFromDataGridSelection;

        private ComboBox _toolbarCombobox;
        private TreeViewItem _selectedTreeViewItem;
        private Entities.ER_monitoring_event _selectedTripNoReturnDate;


        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
            MapWindowManager.MainWindow = this;
        }
        //public MapInterActionHandler MapInterActionHandler { get; private set; }

        //public MapLayersHandler MapLayersHandler { get; private set; }

        //public AxMapWinGIS.AxMap MapControl { get; set; }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //System.Windows.Forms.Integration.WindowsFormsHost host = new System.Windows.Forms.Integration.WindowsFormsHost();
            //MapControl = new AxMap();
            //host.Child = MapControl;
            //gridContainerForMapControl.Children.Add(host);
            //MapLayersHandler = new MapLayersHandler(MapControl);
            //MapInterActionHandler = new MapInterActionHandler(MapControl, MapLayersHandler);
            //MapLayersHandler.MapInterActionHandler = MapInterActionHandler;
            //MapControl.ZoomBehavior = tkZoomBehavior.zbDefault;

            ////MapControl.TileProvider=(tkTileProvider)Enum.Parse(typeof(tkTileProvider), "0");
            //MapControl.TileProvider = (tkTileProvider)Enum.Parse(typeof(tkTileProvider), "6");

            calendarTreeView.SelectedItemChanged += OnCalendarTreeView_SelectedItemChanged;

            //_legendManager = new MapLegendManager();
            //_legendManager.MapLayers = MapLayersHandler;

            await ShowStats(startUp: true);
            SetSummaryPageContent();
            //labelForMap.Content = string.Empty;
            PopulateTreeViewProgrammatically(Database.SummaryStatRepository.getMonthEventCounts());

            Database.Globals.MainWindow = this;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            //_legendManager.Dispose();
            //_legendManager = null;
            Database.Globals.Cleanup();
        }

        private async Task SetUpGlobalEntitiesAsync()
        {
            await Task.Run(() => SetUpGlobalEntities());
            //if (Database.Globals.ER_monitoring_event_VM == null)
            //{
            //    Database.Globals.InstantiateGlobalEntities();
            //    DatabaseUtilitites.GetMDBColumnInfo();
            //}
        }
        private void SetUpGlobalEntities()
        {
            if (Database.Globals.ER_monitoring_event_VM == null)
            {
                Database.Globals.InstantiateGlobalEntities();
                DatabaseUtilitites.GetMDBColumnInfo();
            }
        }

        private void SetGridVisibility(string gridPurpose)
        {
            gridForMap.Visibility = Visibility.Collapsed;
            gridForCalendar.Visibility = Visibility.Collapsed;
            gridForStats.Visibility = Visibility.Collapsed;
            gridForUsers.Visibility = Visibility.Collapsed;
            rowCalendar.Height = new GridLength(0);
            rowMap.Height = new GridLength(0);
            rowStats.Height = new GridLength(0);
            rowUsers.Height = new GridLength(0);
            switch (gridPurpose)
            {
                case "mapping":
                    gridForMap.Visibility = Visibility.Visible;
                    rowMap.Height = new GridLength(1, type: GridUnitType.Star);
                    break;
                case "calendar":
                    gridForCalendar.Visibility = Visibility.Visible;
                    rowCalendar.Height = new GridLength(1, type: GridUnitType.Star);
                    break;
                case "stats":
                    gridForStats.Visibility = Visibility.Visible;
                    rowStats.Height = new GridLength(1, type: GridUnitType.Star);
                    break;
                case "users":
                    gridForUsers.Visibility = Visibility.Visible;
                    rowUsers.Height = new GridLength(1, type: GridUnitType.Star);
                    break;
            }
        }

        private void SetToolbarIcons(string intent)
        {
            toolbar.Items.Clear();
            switch (intent)
            {
                case "mapping":
                    //List<KeyValuePair<string, string>> dropDownItems = new List<KeyValuePair<string, string>>();
                    //dropDownItems.Add(new KeyValuePair<string, string>("mapWhoIsAtSeaToday", "Who is at sea today"));
                    //dropDownItems.Add(new KeyValuePair<string, string>("mapWhoIsAtSeaSinceYesterday", "Who is at sea since yesterday"));
                    //dropDownItems.Add(new KeyValuePair<string, string>("mapWhoIsAtSeaThisWeek", "Who is at sea this week"));
                    //dropDownItems.Add(new KeyValuePair<string, string>("mapFromSummarySelection", "Map using selection from summary"));
                    //dropDownItems.Add(new KeyValuePair<string, string>("mapFromCalendarSelection", "Map using selection from calendar"));


                    //toolbar.Items.Add(CreateButtonForToolbar("stats", "buttonStats"));
                    //toolbar.Items.Add(CreateButtonForToolbar("calendar", "buttonCalendar"));
                    //toolbar.Items.Add(new System.Windows.Controls.Separator());
                    //toolbar.Items.Add(CreateButtonForToolbar("layers", "buttonLayers"));
                    //toolbar.Items.Add(CreateButtonForToolbar("addLayers", "buttonAddLayers"));
                    //toolbar.Items.Add(CreateButtonForToolbar("attributes", "buttonAttributes"));
                    //toolbar.Items.Add(CreateButtonForToolbar("zoom_plus", "buttonZoomPlus"));
                    //toolbar.Items.Add(CreateButtonForToolbar("zoom_minus", "buttonZoomMinus"));
                    //toolbar.Items.Add(CreateButtonForToolbar("measure", "buttonMeasure"));
                    //CreateDropDownComboForToolbar(toolbar, "What to map", "buttonMappingOption", dropDownItems);

                    //toolbar.Items.Add(new System.Windows.Controls.Separator());
                    //toolbar.Items.Add(CreateButtonForToolbar("exit", "buttonExit"));
                    break;
                case "calendar":
                    toolbar.Items.Add(CreateButtonForToolbar("stats", "buttonStats"));
                    toolbar.Items.Add(CreateButtonForToolbar("map", "buttonMap"));
                    toolbar.Items.Add(new System.Windows.Controls.Separator());
                    toolbar.Items.Add(CreateButtonForToolbar("exit", "buttonExit"));
                    break;
                case "stats":
                    toolbar.Items.Add(CreateButtonForToolbar("calendar", "buttonCalendar"));
                    toolbar.Items.Add(CreateButtonForToolbar("map", "buttonMap"));
                    toolbar.Items.Add(new System.Windows.Controls.Separator());
                    toolbar.Items.Add(CreateButtonForToolbar("exit", "buttonExit"));
                    break;
            }
        }

        private void CreateDropDownComboForToolbar(ToolBar tb, string caption, string buttonName, List<KeyValuePair<string, string>> dropdownListItems)
        {
            System.Windows.Controls.Label cboLabel = new System.Windows.Controls.Label
            {
                Content = "What to map:",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(left: 10, top: 0, right: 0, bottom: 0),
            };


            _toolbarCombobox = new ComboBox
            {
                Width = 200,
                Margin = new Thickness(5, 0, 5, 0),
                //SelectedIndex = 2,
                DisplayMemberPath = "Value",
                SelectedValuePath = "Key",
                Name = "comboToolbar"
            };

            foreach (var item in dropdownListItems)
            {
                _toolbarCombobox.Items.Add(item);
            }

            _toolbarCombobox.SelectionChanged += onToolbarComboSelectionChanged;

            tb.Items.Add(cboLabel);
            tb.Items.Add(_toolbarCombobox);

        }
        private Button CreateButtonForToolbar(string buttonImage, string buttonName)
        {
            Button b = new Button();

            b.Width = 45;
            b.Height = 45;
            b.Click += OnToolbarButtonClick;

            System.Windows.Controls.Image img = new System.Windows.Controls.Image();
            img.Width = 40;
            img.Height = 40;

            switch (buttonImage)
            {
                //    case "attributes":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/attributes.png", UriKind.Absolute));
                //        b.ToolTip = "Show attribute table";
                //        break;
                //    case "zoom_plus":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/zoom+.png", UriKind.Absolute));
                //        b.ToolTip = "Zoom closer to the map";
                //        break;
                //    case "zoom_minus":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/zoom-.png", UriKind.Absolute));
                //        b.ToolTip = "Zoom away from the map";
                //        break;
                //    case "layers":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/lyers.png", UriKind.Absolute));
                //        b.ToolTip = "Show map layers";
                //        break;
                //    case "addLayers":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/addLayers.png", UriKind.Absolute));
                //        b.ToolTip = "Add map layer";
                //        break;
                //    case "measure":
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/measure.png", UriKind.Absolute));
                //        b.ToolTip = "Measure area and distances on the map";
                //        break;
                case "calendar":
                    img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/calendar2.png", UriKind.Absolute));
                    b.ToolTip = "Calendar of fishing operations by date of departure";
                    break;
                case "map":
                    img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/map3.png", UriKind.Absolute));
                    b.ToolTip = "Map of fishing operations by date of departure";
                    break;
                case "stats":
                    img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/table1.png", UriKind.Absolute));
                    b.ToolTip = "Summary statistics of fishing operations by date of departure";
                    break;
                case "exit":
                    img.Source = new BitmapImage(new Uri("pack://application:,,,/EarthRangerDatabase;component/Resources/exit.png", UriKind.Absolute));
                    b.ToolTip = "Close this application";
                    break;
            }

            b.Style = (Style)FindResource(ToolBar.ButtonStyleKey);
            b.Name = buttonName;
            b.Content = img;

            return b;
        }

        private void onToolbarComboSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Console.WriteLine("in onToolbarComboSelectionChanged");
            //_mappingFromDataGridSelection = false;
            if (_toolbarCombobox.SelectedItem != null)
            {
                _mappingFromDataGridSelection = false;
                switch (((KeyValuePair<string, string>)(((ComboBox)sender).SelectedItem)).Key)
                {
                    case "mapFromSummarySelection":
                        //_mappingFromDataGridSelection = true;
                        //SetGridVisibility("stats");
                        //labelForMap.Content = "Mapping who is at sea from database summary";
                        break;
                    case "mapWhoIsAtSeaToday":
                        //    SetGridVisibility("mapping");
                        //    MapInterActionHandler.MapLayersHandler.AddLayer(Mapping.ShapefileFactory.WhoIsAtSeaToday(), "Who is at sea today");
                        //labelForMap.Content = "Mapping who is at sea today";
                        break;
                        //case "mapWhoIsAtSeaSinceYesterday":
                        //    SetGridVisibility("mapping");
                        //    MapInterActionHandler.MapLayersHandler.AddLayer(Mapping.ShapefileFactory.WhoIsAtSeaSinceYesterday(), "Who is at sea since yesterday");
                        //    labelForMap.Content = "Mapping who is at sea since yesterday";
                        //    break;
                        //case "mapWhoIsAtSeaThisWeek":
                        //    SetGridVisibility("mapping");
                        //    MapInterActionHandler.MapLayersHandler.AddLayer(Mapping.ShapefileFactory.WhoIsAtSeaThisWeek(), "Who is at sea this week");
                        //    labelForMap.Content = "Mapping who is at sea this week";
                        //    break;
                        //case "mapFromCalendarSelection":
                        //    _mappingFromDataGridSelection = true;
                        //    SetGridVisibility("calendar");
                        //    //PopulateTreeViewProgrammatically(SummaryStatRepository.getMonthEventCounts());
                        //    labelForMap.Content = "Mapping who is at sea from calendar";
                        //    break;
                }
            }
            _toolbarCombobox.SelectedItem = null;

        }

        private void SetTreeSelectedItem()
        {
            if (_selectedTreeViewItem == null)
            {
                var latestDateWithData = Database.Globals.ER_monitoring_event_VM.LatestMonthWithEventData();
                _selectedTreeViewItem = new TreeViewItem();
                _selectedTreeViewItem.Tag = new DateTime(latestDateWithData.Year, latestDateWithData.Month, 1);
            }


            //_selectedTreeViewItem.IsSelected = true;
            foreach (TreeViewItem tvi in calendarTreeView.Items)
            {
                if (tvi.Tag == null)
                {
                    foreach (TreeViewItem monthNode in tvi.Items)
                    {
                        if ((DateTime)monthNode.Tag == (DateTime)_selectedTreeViewItem.Tag)
                        {
                            monthNode.IsSelected = true;
                        }
                    }
                }
            }
        }

        private void SetSummaryPageContent()
        {
            pageSummary.SetSummaryPageContent(DateTime.Now);
            //pageSummary.SetSummaryPageContent(DateTime.Now.AddDays(-1));
            //var basedOnDate= DateTime.Now.AddDays(-1);
            //pageSummary.labelDateAsOf.Content = $"as of {basedOnDate.ToString("MMMM dd, yyyy")}";
            //pageSummary.labelTotalCatch.Content = Database.Globals.ER_monitoring_event_VM.GetTotalCatchAllSpecies(basedOnDate);
            //pageSummary.labelNumberOfBoatsAtSeaCount.Content = Database.Globals.ER_monitoring_event_VM.GetNumberOfBoatsAtSea(basedOnDate);
            //pageSummary.labelIUUIncidentCount.Content = Database.Globals.ER_monitoring_event_VM.GetNumberOfIUUIncidents(basedOnDate);
        }

        public void ShowMap(bool pickPointForEventLocation)
        {
            MapWindowManager.OpenMapWindow(ownerWindow: this, pickEventLocationPoint: pickPointForEventLocation);
        }

        public void ShowMap()
        {
            MapWindowManager.OpenMapWindow(ownerWindow: this);
        }
        private void OnToolbarButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonExit":
                    Close();
                    break;
                case "buttonMap":
                    ShowMap();
                    //SetGridVisibility("mapping");
                    //SetToolbarIcons("mapping");
                    break;
                case "buttonStats":
                    SetGridVisibility("stats");
                    SetToolbarIcons("stats");
                    SetSummaryPageContent();

                    break;
                case "buttonCalendar":
                    SetGridVisibility("calendar");
                    SetToolbarIcons("calendar");
                    //PopulateTreeViewProgrammatically(SummaryStatRepository.getMonthEventCounts());
                    SetTreeSelectedItem();
                    //CreateEventCalendar(calendarDataGrid, SummaryStatRepository.getDayEventCounts(), new DateTime(2026, 9, 1));
                    //CreateEventCalendar(calendarDataGrid, SummaryStatRepository.getDayEventCounts(), 2026, 5);
                    break;
                    //case "buttonMeasure":
                    //    break;
                    //case "buttonLayers":
                    //    break;
                    //case "buttonAddLayers":
                    //    break;
                    //case "buttonAttributes":
                    //    break;
            }
        }

        private void OnCalendarTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            TreeViewItem tvi = (TreeViewItem)calendarTreeView.SelectedItem;
            if (tvi == null && _selectedTreeViewItem != null)
            {

            }

            if (tvi != null && tvi.Tag != null)
            {
                //CreateEventCalendar(calendarDataGrid, SummaryStatRepository.getDayEventCounts(), (DateTime)tvi.Tag);
                CreateEventCalendar(calendarDataGrid, Database.Globals.ER_monitoring_event_VM.GetDayEventCounts(), (DateTime)tvi.Tag);
                labelForCalendar.Content = $"{((DateTime)tvi.Tag).ToString("MMM-yyyy")} calendar of events";
                _selectedTreeViewItem = tvi;
            }
            else
            {
                labelForCalendar.Content = "Select a month with event data";
            }

            //throw new NotImplementedException();
        }

        private void CreateGridOfEventSummaryByMonth(DataGrid dataGrid, List<MonthEventCounts> source)
        {
            

            // Clear existing columns
            dataGrid.Columns.Clear();
            dataGrid.ItemsSource = null;
            dataGrid.Items.Clear();
            dataGrid.RowStyle = null;

            if (source == null || !source.Any()) return;

            // Get distinct event types
            var eventTypes = source
                .Select(x => x.EventType)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            // Create row objects
            //var rows = source
            //    .GroupBy(x => x.MonthOfEvent)
            //    .OrderBy(x => x.Key)
            //    .Select(g => new
            //    {
            //        // Format date to string here so the Total row can share the same type
            //        MonthDisplay = g.Key.ToString("MMM-yyyy"),

            //        EventCounts = g
            //            .GroupBy(x => x.EventType)
            //            .ToDictionary(
            //                x => x.Key,
            //                x => x.Sum(y => y.EventCount)),

            //        // Sum the count of all events for this specific month
            //        TotalCount = g.Sum(x => x.EventCount)
            //    })
            //    .ToList();


            var rows = source
                .GroupBy(x => x.MonthOfEvent)
                .OrderBy(x => x.Key)
                .Select(g =>
                {
                    // Group counts for this month first
                    var monthLookup = g
                        .GroupBy(x => x.EventType)
                        .ToDictionary(x => x.Key, x => x.Sum(y => y.EventCount));

                    // Ensure EVERY eventType exists in the dictionary (0 if missing)
                    var fullEventCounts = eventTypes.ToDictionary(
                        et => et,
                        et => monthLookup.TryGetValue(et, out int count) ? count : 0);

                    return new
                    {
                        MonthDisplay = g.Key.ToString("MMM-yyyy"),
                        EventCounts = fullEventCounts,
                        TotalCount = g.Sum(x => x.EventCount)
                    };
                })
                .ToList();

            // Create the bottom Total row (property names and types must match the anonymous type above exactly)
            var totalRow = new
            {
                MonthDisplay = "Total",
                EventCounts = eventTypes.ToDictionary(
                    et => et,
                    et => source.Where(x => x.EventType == et).Sum(x => x.EventCount)),
                TotalCount = source.Sum(x => x.EventCount)
            };

            // Append the total row to the bottom of the grid
            rows.Add(totalRow);

            var rowStyle = new Style(typeof(DataGridRow));
            var totalRowTrigger = new DataTrigger
            {
                Binding = new Binding("MonthDisplay"),
                Value = "Total"
            };
            totalRowTrigger.Setters.Add(new Setter(FontWeightProperty, FontWeights.Bold));
            rowStyle.Triggers.Add(totalRowTrigger);

            // Apply style to the grid
            dataGrid.RowStyle = rowStyle;


            // Right - Aligned Header Style for Number Columns

            var rightAlignedHeaderStyle = new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader));
            rightAlignedHeaderStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Right));

            // Right-Aligned Cell Style for Number Columns
            var rightAlignedCellStyle = new Style(typeof(TextBlock));
            rightAlignedCellStyle.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));

            // -------------------------
            // Month column
            // -------------------------
            var monthColumn = new DataGridTextColumn
            {
                Header = "Month",
                // Removed StringFormat since the string is now pre-formatted in the LINQ projection
                Binding = new Binding("MonthDisplay")
            };

            dataGrid.Columns.Add(monthColumn);

            // -------------------------
            // Event type columns
            // -------------------------
            foreach (var eventType in eventTypes)
            {
                var column = new DataGridTextColumn
                {
                    Header = eventType,
                    Binding = new Binding($"EventCounts[{eventType}]")
                    {
                        //TargetNullValue = "0",
                        //FallbackValue = "0"
                        StringFormat = "#,##0;-#,##0;''",
                        TargetNullValue = string.Empty,
                        FallbackValue = string.Empty
                    },
                    HeaderStyle = rightAlignedHeaderStyle,
                    ElementStyle = rightAlignedCellStyle
                };

                dataGrid.Columns.Add(column);
            }

            var boldTextStyle = new Style(typeof(TextBlock));
            boldTextStyle.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.Bold));

            // -------------------------
            // Total Column (Right side)
            // -------------------------

            var boldRightAlignedCellStyle = new Style(typeof(TextBlock));
            boldRightAlignedCellStyle.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
            boldRightAlignedCellStyle.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.Bold));

            var totalColumn = new DataGridTextColumn
            {
                Header = "Total",
                Binding = new Binding("TotalCount")
                {
                    StringFormat = "#,##0;-#,##0;''",
                },
                ElementStyle = boldRightAlignedCellStyle,
                HeaderStyle = rightAlignedHeaderStyle,

            };

            dataGrid.Columns.Add(totalColumn);

            // Set the rows
            dataGrid.ItemsSource = rows;
        }


        private void CreateGridOfEventSummaryByMonthEx(DataGrid dataGrid, List<MonthEventCounts> source)
        {
            // Clear existing columns
            dataGrid.Columns.Clear();
            dataGrid.Items.Clear();

            // Get distinct event types
            var eventTypes = source
                .Select(x => x.EventType)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            // Create row objects
            var rows = source
                .GroupBy(x => x.MonthOfEvent)
                .OrderBy(x => x.Key)
                .Select(g => new
                {
                    MonthOfEvent = g.Key,
                    EventCounts = g
                        .GroupBy(x => x.EventType)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Sum(y => y.EventCount))


                })
                .ToList();

            // -------------------------
            // Month column
            // -------------------------

            var monthColumn = new DataGridTextColumn
            {
                Header = "Month",
                Binding = new Binding("MonthOfEvent")
                {
                    StringFormat = "MMM-yyyy"
                }
            };

            dataGrid.Columns.Add(monthColumn);

            // -------------------------
            // Event type columns
            // -------------------------

            foreach (var eventType in eventTypes)
            {
                var column = new DataGridTextColumn
                {
                    Header = eventType,
                    Binding = new Binding(
                        $"EventCounts[{eventType}]")
                    {
                        TargetNullValue = 0,
                        FallbackValue = 0
                    }
                };

                dataGrid.Columns.Add(column);
            }

            // Set the rows
            dataGrid.ItemsSource = rows;
        }

        private void PopulateTreeViewProgrammatically(List<MonthEventCounts> data)
        {
            // Clear existing tree items
            calendarTreeView.Items.Clear();

            // Process data
            List<YearNode> treeData = TreeViewDataService.BuildYearMonthTree(data);

            // Build TreeView items dynamically
            foreach (var yearNode in treeData)
            {
                // Root Node: Year
                TreeViewItem yearItem = new TreeViewItem
                {
                    Header = yearNode.DisplayText,
                    IsExpanded = true // Optional: expand year nodes by default
                };

                // Child Nodes: All 12 Months
                foreach (var monthNode in yearNode.Months)
                {
                    TreeViewItem monthItem = new TreeViewItem
                    {
                        Header = monthNode.DisplayText,
                        Tag = new DateTime(yearNode.Year, monthNode.MonthNumber, 1)
                    };

                    yearItem.Items.Add(monthItem);
                }

                calendarTreeView.Items.Add(yearItem);
            }
        }
        private void CreateEventCalendar(DataGrid dataGrid, List<DayEventCounts> source, DateTime selectedMonth)
        {
            dataGrid.Columns.Clear();
            dataGrid.ItemsSource = null;
            //dataGrid.Items.Clear();

            dataGrid.AutoGenerateColumns = false;
            dataGrid.IsReadOnly = true;
            dataGrid.CanUserAddRows = false;
            dataGrid.CanUserDeleteRows = false;

            int year = selectedMonth.Year;
            int month = selectedMonth.Month;

            // Determine number of days in selected month
            int daysInMonth = DateTime.DaysInMonth(year, month);

            // Filter source data to selected month
            var monthData = source
                .Where(x =>
                    x.DayOfEvent.Year == year &&
                    x.DayOfEvent.Month == month)
                .ToList();

            // Get event types for this month
            var eventTypes = monthData
                .Select(x => x.EventType)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            // Create rows
            var rows = eventTypes
                .Select(eventType =>
                {
                    var row = new EventCalendarRow
                    {
                        EventType = eventType
                    };

                    // Create one value for every day
                    for (int day = 1; day <= daysInMonth; day++)
                    {
                        int count = monthData
                            .Where(x =>
                                x.EventType == eventType &&
                                x.DayOfEvent.Day == day)
                            .Sum(x => x.EventCount);

                        row.DailyCounts[day] = count;
                    }

                    return row;
                })
                .ToList();

            // Event Type column
            dataGrid.Columns.Add(
                new DataGridTextColumn
                {
                    Header = "Event Type",
                    Binding = new Binding("EventType")
                });


            var converter = new ZeroToBlankConverter();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var binding = new Binding($"DailyCounts[{day}]")
                {
                    Converter = converter
                };

                var column = new DataGridTextColumn
                {
                    Header = day.ToString(),
                    Binding = binding
                };

                dataGrid.Columns.Add(column);
            }



            dataGrid.ItemsSource = rows;
        }
        private System.Windows.Style AlignRightStyle
        {
            get
            {
                System.Windows.Style alignRightCellStype = new System.Windows.Style(typeof(DataGridCell));

                // Create a Setter object to set (get it? Setter) horizontal alignment.
                Setter setAlign = new
                    Setter(HorizontalAlignmentProperty,
                    HorizontalAlignment.Right);

                // Bind the Setter object above to the Style object
                alignRightCellStype.Setters.Add(setAlign);
                return alignRightCellStype;
            }
        }
        private void FillDataGridWithNoReturnDateTrips()
        {
            unresolvedReturnDateDataGrid.AutoGenerateColumns = false;
            unresolvedReturnDateDataGrid.Columns.Clear();
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Serial #", Binding = new Binding("SerialNumber") });

            DataGridTextColumn col = new DataGridTextColumn()
            {
                Binding = new Binding("Time"),
                Header = "Event time",
                CellStyle = AlignRightStyle
            };
            col.Binding.StringFormat = "MMM-dd-yyyy hh:mm";
            unresolvedReturnDateDataGrid.Columns.Add(col);

            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Event location longitude", Binding = new Binding("LocationX") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Event location latitude", Binding = new Binding("LocationY") });

            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Reported by", Binding = new Binding("ReporterName") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Boat name", Binding = new Binding("BoatName") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Organization", Binding = new Binding("OrganizationEx") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Target location", Binding = new Binding("TargetLocationName") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Target location longitude", Binding = new Binding("TargetLocationX") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Target location latitude", Binding = new Binding("TargetLocationY") });



            col = new DataGridTextColumn()
            {
                Binding = new Binding("DepartureDate"),
                Header = "Departure date",
                CellStyle = AlignRightStyle
            };
            col.Binding.StringFormat = "MMM-dd-yyyy hh:mm";
            unresolvedReturnDateDataGrid.Columns.Add(col);


            col = new DataGridTextColumn()
            {
                Binding = new Binding("TargetReturnDate"),
                Header = "Target return date",
                CellStyle = AlignRightStyle
            };
            col.Binding.StringFormat = "MMM-dd-yyyy hh:mm";
            unresolvedReturnDateDataGrid.Columns.Add(col);

            col = new DataGridTextColumn()
            {
                Binding = new Binding("ArrivalDate"),
                Header = "Actual arrival date",
                CellStyle = AlignRightStyle
            };
            col.Binding.StringFormat = "MMM-dd-yyyy hh:mm";
            unresolvedReturnDateDataGrid.Columns.Add(col);


            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new Binding("State") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Priority", Binding = new Binding("Priority_label") });
            unresolvedReturnDateDataGrid.Columns.Add(new DataGridTextColumn { Header = "Remarks/Notes", Binding = new Binding("Remarks") });
            unresolvedReturnDateDataGrid.ItemsSource = null;
            unresolvedReturnDateDataGrid.Items.Clear();
            unresolvedReturnDateDataGrid.ItemsSource = Database.Globals.ER_monitoring_event_VM.EventsWithoutActualReturnDate();
        }

        private void ShowStatsAfterDownloadingNewData()
        {
            CreateGridOfEventSummaryByMonth(summaryDataGrid, SummaryStatRepository.getMonthEventCounts());
            FillDataGridWithNoReturnDateTrips();
            SetGridVisibility("stats");
        }
        private async Task ShowStats(bool startUp = false)
        {

            Views.SplashWindow sw = null;
            SetToolbarIcons("stats");
            if (startUp)
            {
                sw = new Views.SplashWindow();
                sw.Owner = this;
                sw.Show();
            }
            await SetUpGlobalEntitiesAsync();
            //SetUpGlobalEntities();

            if (sw != null)
                sw.Close();

            if (Database.Globals.ER_monitoring_event_VM.Count == 0)
            {
                await DownloadFromEarthRangerWebTask();
                await Entities.ERUserViewModel.GetFromServer();
            }

            CreateGridOfEventSummaryByMonth(summaryDataGrid, SummaryStatRepository.getMonthEventCounts());
            FillDataGridWithNoReturnDateTrips();
            
            labelTripsNotReturned.Content = $"Overdue boats as of {DateTime.Now.ToString("MMMM dd, yyyy")}";
            SetGridVisibility("stats");
        }

        private async Task DownloadFromEarthRangerWebTask()
        {

            var sw = new Views.SplashWindow();
            sw.Context = "download events from earthranger";
            sw.Owner = this;
            sw.Show();
            await SetUpGlobalEntitiesAsync();
            //SetUpGlobalEntities();

            await GetJSONFromEarthRanger.Main();
            PopulateTreeViewProgrammatically(Database.SummaryStatRepository.getMonthEventCounts());
            sw.Close();

        }

        static async Task AddUsers()
        {
            // Configuration values (replace with your actual EarthRanger site URL and Admin Bearer Token)
            string apiBaseUrl = "https://fishrightph.pamdas.org";
            string adminAccessToken = "QyeU6267WYUhnHKE4hA7SgE3TZypNUNyUH77LtB7";
            string csvFilePath = $@"{AppDomain.CurrentDomain.BaseDirectory}\EarthRangerAccountsFinal.csv";

            using (HttpClient client = new HttpClient())
            {
                var provisioner = new EarthRangerUserProvisioner(client, apiBaseUrl, adminAccessToken);

                Console.WriteLine("Starting user provisioning from CSV...");
                await provisioner.ProvisionUsersFromCsvAsync(csvFilePath);
                Console.WriteLine("Provisioning process finished.");
            }
        }
        public string NewEventType
        {
            get;
            private set;
        }

        private async Task DoEarthRangerLogin()
        {
            bool timedMsg = false;
            string msg = "";
            Views.LoginWindow lw = new Views.LoginWindow();
            lw.Owner = this;
            if ((bool)lw.ShowDialog())
            {
                if (string.IsNullOrEmpty(lw.PassWord) || string.IsNullOrEmpty(lw.UserName))
                {
                    msg = "Username or password is missing";
                }
                else
                {
                    EarthRangerLogin.PassWord = lw.PassWord;
                    EarthRangerLogin.UserName = lw.UserName;

                    await EarthRangerLogin.ProcessLogin();
                }
            }
            if (EarthRangerLogin.LoginSuccess)
            {
                Database.Globals.LoggedInUserName = lw.UserName;
                msg = "Log-in succeeded";
                timedMsg = true;
                menuItemLogIn.Header = "Log-out";
            }
            else
            {
                //if (EarthRangerLogin.LogInErrorResponse != null)
                //{
                //    switch (EarthRangerLogin.LogInErrorResponse.error_description)
                //    {
                //        case "Request is missing username parameter.":
                //        case "Request is missing password parameter.":
                //            msg = "Username or password is missing";
                //            break;
                //        case "Invalid credentials given.":
                //            msg = "Bad user name or password";
                //            break;
                //    }
                //}

                if (Database.Globals.HasInternetConnection())
                {
                    if (EarthRangerLogin.LogInErrorResponse != null)
                    {
                        switch (EarthRangerLogin.LogInErrorResponse.error_description)
                        {
                            case "Request is missing username parameter.":
                            case "Request is missing password parameter.":
                                msg = "Username or password is missing";
                                break;
                            case "Invalid credentials given.":
                                msg = "Bad user name or password";
                                break;
                        }
                    }
                }
                else
                {
                    msg = "No internet connection";
                }


            }

            if (!string.IsNullOrEmpty(msg))
            {
                if (timedMsg)
                {
                    ShowTimedMessageBox(msg);
                }
                else
                {
                    MessageBox.Show
                              (
                                  msg,
                                  Database.Globals.MessageBoxCaption,
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Exclamation
                              );
                }
            }
        }


        public static void ShowTimedMessageBox(string msg)
        {
            TimedMessageBox.Show(
                    text: msg,
                    caption: Database.Globals.MessageBoxCaption,
                    timeout: 2000,
                    buttons: System.Windows.Forms.MessageBoxButtons.OK
                );
        }

        private void ShowNewEventWindow()
        {
            Views.SelectNewEventTypeWindow nevw = new Views.SelectNewEventTypeWindow();
            nevw.Owner = this;
            if ((bool)nevw.ShowDialog())
            {
                NewEventType = nevw.NewEventType;
                var edw = Views.EventDetailsWindow.GetInstance(this);
                edw.IsNew = true;
                if (edw.IsVisible)
                {
                    edw.BringIntoView();
                }
                else
                {
                    edw.Show();
                }
                edw.NewEventType = NewEventType;

            }
        }
        private async void OnMenuItemClick(object sender, RoutedEventArgs e)
        {
            string menuItem = ((MenuItem)sender).Name;
            switch (menuItem)
            {
                case "menuItemLogIn":
                    if (((MenuItem)sender).Header.ToString() == "Log-out")
                    {
                        EarthRangerLogin.LogOut();
                    }
                    else
                    {
                        await DoEarthRangerLogin();
                    }
                    break;
                case "menuItemNewEvent":
                    if (Debugger.IsAttached)
                    {
                        ShowNewEventWindow();
                    }
                    else
                    {
                        if (!EarthRangerLogin.LoginSuccess)
                        {
                            await DoEarthRangerLogin();
                        }

                        if (EarthRangerLogin.LoginSuccess && EarthRangerLogin.UserProfile.data.permissions.@event.Contains("add"))
                        {
                            ShowNewEventWindow();
                        }
                        else
                        {
                            if (EarthRangerLogin.LoginSuccess)
                            {
                                MessageBox.Show(
                                    "No permission to add event",
                                    Database.Globals.MessageBoxCaption,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information
                                    );
                            }
                        }
                    }
                    break;
                case "menuBuildTrips":
                    Database.Globals.FishingTripViewModel.BuildFishingTrips();
                    break;
                case "menuDownloadUsers":
                    if (!EarthRangerLogin.LoginSuccess)
                    {
                        await DoEarthRangerLogin();
                    }

                    if (await Entities.ERUserViewModel.GetFromServer())
                    {
                        int addUserCount = Database.Globals.ERUserViewModel.AddUserCount;
                        string msg = "";
                        if (addUserCount == 0)
                        {
                            msg = "No users were added to the database";
                        }
                        else
                        {

                            if (addUserCount == 1)
                            {
                                msg = $"There was {addUserCount} user added to the database";
                            }
                            else
                            {
                                msg = $"There were {addUserCount} users added to the database";
                            }
                        }
                        MessageBox.Show(msg, Database.Globals.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    break;
                case "menuItemDownload":
                    if (!EarthRangerLogin.LoginSuccess)
                    {
                        await DoEarthRangerLogin();
                    }
                    if (EarthRangerLogin.LoginSuccess)
                    {
                        await DownloadEventsFromEarthRanger();
                    }

                    break;
                case "menuItemExport":
                    SetUpGlobalEntities();
                    break;
                case "menuItemClose":
                    Close();
                    break;
                case "menuItemUsers":
                    SetGridVisibility("users");
                    SetToolbarIcons("users");
                    break;
                case "menuItemMap":
                    SetUpGlobalEntities();
                    SetGridVisibility("mapping");
                    SetToolbarIcons("mapping");
                    break;
                case "menuItemCalendar":
                    SetUpGlobalEntities();
                    SetGridVisibility("calendar");
                    SetToolbarIcons("calendar");
                    break;
                case "menuStats":
                    await ShowStats();
                    ShowStatsAfterDownloadingNewData();
                    break;
            }
        }

        private async Task DownloadEventsFromEarthRanger()
        {
            await DownloadFromEarthRangerWebTask();
            await Entities.ERUserViewModel.GetFromServer();
            MessageBox.Show("Finished downloading from database", Database.Globals.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void OnDataGridCellChanged(object sender, EventArgs e)
        {
            Database.Globals.SelectedCellFromDataGrid = null;
            var dg = (DataGrid)sender;
            var currentCell = dg.CurrentCell;
            var dr = dg.ItemContainerGenerator.ContainerFromItem(currentCell.Item);

            if (dr != null)
            {
                switch (dg.Name)
                {
                    case "unresolvedReturnDateDataGrid":
                        Database.Globals.SelectedCellFromDataGrid = new SelectedCellFromDataGrid
                        {
                            Context = "trips_no_return_date",
                            MonitoringEvent = _selectedTripNoReturnDate
                        };

                        _selectedTripNoReturnDate = (Entities.ER_monitoring_event)currentCell.Item;
                        if (Views.EventDetailsWindow.WindowIsLoaded)
                        {
                            Views.EventDetailsWindow.Instance.TripWithNoReturnDate = _selectedTripNoReturnDate;
                            Views.EventDetailsWindow.Instance.SelectedCellFromDataGrid = Database.Globals.SelectedCellFromDataGrid;
                        }
                        break;
                    case "summaryDataGrid":
                        Database.Globals.SelectedCellFromDataGrid = new SelectedCellFromDataGrid
                        {
                            DataGrid = dg,
                            RowHeader = null,
                            SelectedMonth = (DateTime)((DataGridRow)dr).Item.GetType().GetProperty("MonthOfEvent")?.GetValue(((DataGridRow)dr).Item, null),
                            ColumnHeader = currentCell.Column.Header.ToString(),
                            CellContent = ((TextBlock)currentCell.Column.GetCellContent(currentCell.Item)).Text,
                            Context = "summary"
                        };
                        break;
                    case "calendarDataGrid":
                        if (calendarTreeView.SelectedItem != null)
                        {
                            Database.Globals.SelectedCellFromDataGrid = new SelectedCellFromDataGrid
                            {
                                DataGrid = dg,
                                SelectedMonth = (DateTime)((TreeViewItem)calendarTreeView.SelectedItem).Tag,
                                RowHeader = ((DataGridRow)dr).Item.GetType().GetProperty("EventType")?.GetValue(((DataGridRow)dr).Item, null).ToString(),
                                ColumnHeader = currentCell.Column.Header.ToString(),
                                CellContent = ((TextBlock)currentCell.Column.GetCellContent(currentCell.Item)).Text,
                                Context = "calendar"
                            };

                            if (Views.EventDetailsWindow.WindowIsLoaded)
                            {
                                Views.EventDetailsWindow.Instance.SelectedCellFromDataGrid = Database.Globals.SelectedCellFromDataGrid;
                            }

                            var scgd = Database.Globals.SelectedCellFromDataGrid;
                            DateTime month = (DateTime)scgd.SelectedMonth;
                            if (scgd.RowHeader == "Trip info"
                                && scgd.CellContent != null)
                            {
                                if (int.TryParse(scgd.ColumnHeader, out int v))
                                {
                                    //DateTime baseOnDate = new DateTime(month.Year, month.Month, int.Parse(scgd.ColumnHeader));
                                    DateTime baseOnDate = new DateTime(month.Year, month.Month, v);

                                    //var pageSummaryCalendar= new Views.DataGraphicSummaryPage();
                                    pageSummaryCalendar.SetSummaryPageContent(baseOnDate);
                                }
                                //frameSummaryCalendar.Content = pageSummaryCalendar;
                            }

                        }
                        break;
                }
            }
        }


        private void OnCreateContextMenu(object sender, MouseButtonEventArgs e)
        {
            _contextMenuSender = sender.GetType().Name;
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = null;

            switch (_contextMenuSender)
            {
                case "DataGrid":
                    menuItem = new MenuItem { Header = "Copy text", Name = "menuCopyText" };
                    menuItem.Click += OnContextMenuClicked; ;
                    contextMenu.Items.Add(menuItem);


                    if (_mappingFromDataGridSelection)
                    {
                        var selectedMonth = ((DateTime)Database.Globals.SelectedCellFromDataGrid.SelectedMonth).ToString("MMM-yyyy");
                        var monthDate = (DateTime)Database.Globals.SelectedCellFromDataGrid.SelectedMonth;
                        switch (Database.Globals.SelectedCellFromDataGrid.Context)
                        {
                            case "calendar":
                                int calendarDay = int.Parse(Database.Globals.SelectedCellFromDataGrid.ColumnHeader);
                                menuItem = new MenuItem { Header = $"Map all {Database.Globals.SelectedCellFromDataGrid.RowHeader} events on {selectedMonth}", Name = "menuMapSelectedEventOnCalendar" };
                                menuItem.Click += OnContextMenuClicked; ;
                                contextMenu.Items.Add(menuItem);

                                menuItem = new MenuItem { Header = $"Map all events on {monthDate.AddDays(calendarDay - 1).ToString("MMM-dd-yyyy")} ", Name = "menuMapSelectedDayOnCalendar" };
                                menuItem.Click += OnContextMenuClicked; ;
                                contextMenu.Items.Add(menuItem);

                                menuItem = new MenuItem { Header = $"Map {Database.Globals.SelectedCellFromDataGrid.RowHeader} event on {monthDate.AddDays(calendarDay - 1).ToString("MMM-dd-yyyy")}", Name = "menuMapSelectedEventAndDayOnCalendar" };
                                menuItem.Click += OnContextMenuClicked; ;
                                contextMenu.Items.Add(menuItem);

                                break;
                            case "summary":
                                break;
                        }
                    }
                    else if (Database.Globals.SelectedCellFromDataGrid?.RowHeader == "Trip info")
                    {
                        menuItem = new MenuItem { Header = "Show arrivals on this day", Name = "menuShowArrivalsOnDay" };
                        menuItem.Click += OnContextMenuClicked; ;
                        contextMenu.Items.Add(menuItem);
                    }
                    break;
                case "TreeView":
                    break;
            }

            contextMenu.IsOpen = true;
        }

        private void OnContextMenuClicked(object sender, RoutedEventArgs e)
        {
            MenuItem mi = (MenuItem)sender;
            string itemName = mi.Name;
            _mappingFromDataGridSelection = false;
            switch (itemName)
            {
                case "menuShowArrivalsOnDay":
                    break;
                case "menuCopyText":
                    break;
                case "menuMapSelectedEventOnCalendar":
                case "menuMapSelectedDayOnCalendar":
                case "menuMapSelectedEventAndDayOnCalendar":
                    SetGridVisibility("mapping");
                    break;
            }
        }

        private void OnGridMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //List<Entities.ER_monitoring_event> linked_events;
            //List<Entities.ER_monitoring_event> patrol_infos= Database.Globals.ER_monitoring_event_VM.GetPatrolInfoFromAttachedEventsFromCalendar(out linked_events);
            Views.EventDetailsWindow edw = null;
            if (Database.Globals.SelectedCellFromDataGrid != null)
            {
                switch (Database.Globals.SelectedCellFromDataGrid.Context)
                {
                    case "calendar":
                        //edw = new Views.EventDetailsWindow();
                        edw = Views.EventDetailsWindow.GetInstance(this);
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
                        break;
                    case "trips_no_return_date":
                        if (_selectedTripNoReturnDate != null)
                        {
                            var scdg = Database.Globals.SelectedCellFromDataGrid = new Database.SelectedCellFromDataGrid
                            {
                                Context = "trips_no_return_date",
                                MonitoringEvent = _selectedTripNoReturnDate
                            };

                            edw = Views.EventDetailsWindow.GetInstance(this);
                            //edw.Owner = this;
                            if (edw.IsVisible)
                            {
                                edw.BringIntoView();

                            }
                            else
                            {
                                edw.Show();
                            }
                            //edw = new Views.EventDetailsWindow();
                            edw.TripWithNoReturnDate = _selectedTripNoReturnDate;
                            edw.SelectedCellFromDataGrid = scdg;
                            //edw.Owner = this;
                            //edw.Show();
                        }
                        break;
                }
            }


        }

        private void OnScrollViewerPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scrollViewer = (ScrollViewer)sender;

            // Calculate the target offset based on the mouse wheel rotation delta
            double targetOffset = scrollViewer.VerticalOffset - e.Delta;

            // Bound the scrolling limits
            if (targetOffset < 0)
            {
                scrollViewer.ScrollToTop();
            }
            else if (targetOffset > scrollViewer.ScrollableHeight)
            {
                scrollViewer.ScrollToBottom();
            }
            else
            {
                scrollViewer.ScrollToVerticalOffset(targetOffset);
            }

            // Mark the event as handled so child controls don't trigger internal scrolling
            e.Handled = true;
        }

        private void OnGridLoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
