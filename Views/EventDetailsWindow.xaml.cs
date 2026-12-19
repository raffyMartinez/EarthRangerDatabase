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
using Xceed.Wpf.Toolkit.PropertyGrid;
using EarthRangerDatabase.Database;
using EarthRangerDatabase.Entities;
using EarthRangerDatabase.Mapping;


namespace EarthRangerDatabase.Views
{
    /// <summary>
    /// Interaction logic for EventsLinkedToPatrol_infoWindow.xaml
    /// </summary>
    public partial class EventDetailsWindow : Window
    {
        List<Entities.ER_monitoring_event> linked_events;
        List<Entities.ER_monitoring_event> patrol_infos;
        private Entities.ER_monitoring_event _tripWithNoReturnDate;
        private Entities.ER_monitoring_event _erm;
        private static EventDetailsWindow _instance;
        private SelectedCellFromDataGrid _selectedCellFromDataGrid;
        private string _newEventType;
        private bool _userCanEdit = false;

        public EventDetailsWindow()
        {
            InitializeComponent();
            Loaded += OnEventsLinkedToPatrol_infoWindow_Loaded;
            Closing += OnEventDetailsWindow_Closing;
            Closed += OnEventDetailsWindow_Closed;
            treeViewPatrolInfos.SelectedItemChanged += OnTreeViewPatrolInfos_SelectedItemChanged;
            propertyGridSelectedEvent.PropertyValueChanged += PropertyGrid_PropertyValueChanged;
            eventPropertyGrid.PropertyValueChanged += PropertyGrid_PropertyValueChanged;

            eventPropertyGrid.PreparePropertyItem += OnGridPreparePropertyItem;
            propertyGridSelectedEvent.PreparePropertyItem += OnGridPreparePropertyItem;

            if(Mapping.MapWindowManager.MappingWindow==null)
            {
                Mapping.MapWindowManager.MappingWindow = Mapping.MapWindowManager.OpenMapWindow(Mapping.MapWindowManager.MainWindow);
            }


        }
        private void OnComboSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }
        private PropertyItem PropertyItemFromPropertyName(PropertyGrid pg, string propertyName)
        {
            var prp = pg.Properties
                .OfType<PropertyItem>()
                .FirstOrDefault(p => p.PropertyName == propertyName);

            return prp;
        }
        private void PropertyGrid_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            TextBox txt = new TextBox();

            ComboBox cbo = new ComboBox();
            cbo.Items.Clear();
            cbo.SelectionChanged += OnComboSelectionChanged;
            cbo.SelectedValuePath = "Value";
            cbo.DisplayMemberPath = "DisplayName";

            var pg = (Xceed.Wpf.Toolkit.PropertyGrid.PropertyGrid)sender;
            var propertyItem = e.OriginalSource as PropertyItem;

            switch (propertyItem?.PropertyName)
            {
                case "FisherOrgID":
                    UpdatePropertyVisibility(PropertyItemFromPropertyName(pg, "OtherOrganization"), ((ER_monitoring_event)pg.SelectedObject).FisherOrgID == 0);

                    foreach (PropertyItem prp in pg.Properties)
                    {
                        if (prp.PropertyName == "BoatID")
                        {
                            if (Entities.ER_monitoring_event.CurrentOrgID == 0)
                            {
                                prp.Editor = txt;
                            }
                            else
                            {
                                var itemSource = new Entities.ItemsSources.BoatNamesItemSource();
                                foreach (var item in itemSource.GetValues())
                                {
                                    cbo.Items.Add(item);
                                }
                                prp.Editor = cbo;
                            }
                            break;
                        }
                    }

                    break;
                case "TargetLocationID":
                    //UpdatePropertyVisibility(PropertyItemFromPropertyName(pg, "OtherTargetLocationName"), ((ER_monitoring_event)pg.SelectedObject).TargetLocationID == 0);
                    if(MapWindowManager.MappingWindow==null)
                    {
                        MapWindowManager.OpenMapWindow(Owner);
                    }
                    MapWindowManager.MappingWindow.BringIntoView();
                    MapWindowManager.MappingWindow.HighlightLocationOnMap(((ER_monitoring_event)pg.SelectedObject).TargetLocationID );
                    break;
            }
        }



        public SelectedCellFromDataGrid SelectedCellFromDataGrid
        {
            get
            { return _selectedCellFromDataGrid; }

            set
            {
                _selectedCellFromDataGrid = value;
                Setup();

                switch (_selectedCellFromDataGrid.Context)
                {
                    case "calendar":
                        labelEventsTitle.Content = $"{_selectedCellFromDataGrid.RowHeader} events as of {new DateTime(((DateTime)_selectedCellFromDataGrid.SelectedMonth).Year, ((DateTime)_selectedCellFromDataGrid.SelectedMonth).Month, int.Parse(_selectedCellFromDataGrid.ColumnHeader)).ToString("MMMM, dd, yyyy")}";

                        break;
                    case "fisherorg_summary":
                        string parameter = "";
                        switch (_selectedCellFromDataGrid.ColumnHeader)
                        {
                            case "totalcatch":
                                parameter = "Total catch";
                                break;
                            case "iuufevents":
                                parameter = "IUUF events";
                                break;
                            case "malignevents":
                                parameter = "Malign events";
                                break;
                            case "otherboatsout":
                                parameter = "Other boats out";
                                break;
                            case "boatsoverdue":
                                parameter = "Boats overdue";
                                break;
                            case "boatssoontoreturn":
                                parameter = "Boats soon to return";
                                break;
                            case "returnedtoday":
                                parameter = "Boats to return today";
                                break;
                            case "totalboatsout":
                                parameter = "Total boats out";
                                break;
                        }
                        labelEventsTitle.Content = $"{parameter} for {_selectedCellFromDataGrid.RowHeader} on {((DateTime)_selectedCellFromDataGrid.SelectedDate).ToString("MMMM dd,yyyy")} ";
                        break;
                    case "trips_no_return_date":
                        labelEventsTitle.Content = $"Details of overdue boat Name:{_selectedCellFromDataGrid.MonitoringEvent.BoatName} Organization:{_selectedCellFromDataGrid.MonitoringEvent.OrganizationEx}";
                        break;
                }
                Title = labelEventsTitle.Content.ToString();
            }
        }

        public static EventDetailsWindow GetInstance(Window owner)
        {
            if (_instance == null)
            {
                _instance = new EventDetailsWindow();

            }
            _instance.Owner = owner;
            return _instance;
        }
        private void OnEventDetailsWindow_Closed(object sender, EventArgs e)
        {

            if (_instance != null)
            {
                _instance.Owner.Focus();
                _instance.Focus();
                _instance = null;
            }
            else if (Owner != null)
            {
                Owner.Focus();
            }
        }

        private void OnEventDetailsWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.SavePlacement();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            this.ApplyPlacement();
        }
        private void OnTreeViewPatrolInfos_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            //Entities.ER_monitoring_event erm = null;
            if (treeViewPatrolInfos.SelectedItem != null)
            {
                if (treeViewPatrolInfos.SelectedItem.GetType().Name == "ER_monitoring_event")
                {
                    _erm = (Entities.ER_monitoring_event)treeViewPatrolInfos.SelectedItem;
                }
                else
                {
                    _erm = (Entities.ER_monitoring_event)((TreeViewItem)treeViewPatrolInfos.SelectedItem).Tag;
                }
                DatabaseUtilitites.SetViewModelsOfERMonitoringEvent(_erm);
                eventPropertyGrid.SelectedObject = _erm;
                SetCommonProperties(eventPropertyGrid);

                SetEventTypeProperties(eventPropertyGrid, _erm.Event_type);
                tabControlEventsSF.Visibility = Visibility.Visible;




                PopulateEventUpdatesGrid(_erm);
                if (_erm.Event_type == "patrol_info" || _erm.Event_type == "return_log-in")
                {
                    tabCatchComposition.Visibility = Visibility.Visible;
                    PopulateCatchCompositionGrid(_erm);
                    ((TabItem)tabControlEventsSF.Items[0]).IsSelected = true;
                }
                else
                {
                    tabCatchComposition.Visibility = Visibility.Collapsed;
                    ((TabItem)tabControlEventsSF.Items[1]).IsSelected = true;
                }

            }
        }
        public Entities.ER_monitoring_event TripWithNoReturnDate
        {
            get { return _tripWithNoReturnDate; }
            set
            {
                _tripWithNoReturnDate = value;
                Database.DatabaseUtilitites.SetViewModelsOfERMonitoringEvent(_tripWithNoReturnDate);


            }
        }

        private Style TextWrapStyleForColumn
        {
            get
            {
                Style textBlockStyle = new Style(typeof(TextBlock));
                textBlockStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));

                // Optional: Center vertically to improve readability with multi-line rows
                textBlockStyle.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));

                return textBlockStyle;
            }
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

        private void PopulateEventUpdatesGrid(Entities.ER_monitoring_event erm)
        {
            dataGridEventUpdates.ItemsSource = null;
            dataGridEventUpdates.Columns.Clear();
            dataGridEventUpdates.ItemsSource = erm.ER_EventUpdates.OrderByDescending(t => t.UpdateTime).ToList();
            dataGridEventUpdates.Columns.Add(new DataGridTextColumn { Header = "Type", Binding = new Binding("UpdateType") });
            dataGridEventUpdates.Columns.Add(new DataGridTextColumn { Header = "Message", Binding = new Binding("UpdateMessageCleaned"), ElementStyle = TextWrapStyleForColumn, Width = 300 });
            dataGridEventUpdates.Columns.Add(new DataGridTextColumn { Header = "Text", Binding = new Binding("UpdateText") });
            dataGridEventUpdates.Columns.Add(new DataGridTextColumn { Header = "Update by", Binding = new Binding("UpdateUser") });

            var col = new DataGridTextColumn()
            {
                Binding = new Binding("UpdateTime"),
                Header = "Time updated",
                CellStyle = AlignRightStyle
            };
            col.Binding.StringFormat = "MMM-dd-yyyy HH:mm:ss";
            dataGridEventUpdates.Columns.Add(col);
        }
        private void PopulateCatchCompositionGrid(Entities.ER_monitoring_event erm)
        {
            dataGridCatchComposition.ItemsSource = null;
            dataGridCatchComposition.Columns.Clear();
            dataGridCatchComposition.ItemsSource = erm.SpeciesCatches.OrderBy(t => t.Sequence).ToList();
            dataGridCatchComposition.Columns.Add(new DataGridTextColumn { Header = "Catch", Binding = new Binding("SpeciesName") });
            dataGridCatchComposition.Columns.Add(new DataGridTextColumn { Header = "Weight", Binding = new Binding("CatchWeightKg"), CellStyle = AlignRightStyle });
        }

        private Grid AddGridHeaderForEventTreeViewItem(Entities.ER_monitoring_event erm)
        {
            Grid myGrid = new Grid();
            myGrid.Margin = new Thickness(0, 0, 0, 2);

            // Add 2 RowDefinitions
            myGrid.RowDefinitions.Add(new RowDefinition());
            myGrid.RowDefinitions.Add(new RowDefinition());

            // Add 2 ColumnDefinitions
            myGrid.ColumnDefinitions.Add(new ColumnDefinition());
            myGrid.ColumnDefinitions.Add(new ColumnDefinition());
            //myGrid.ColumnDefinitions[1].Width = new GridLength(150);

            // 2. First Row: TextBlock spanning 2 columns
            TextBlock tbHeader = new TextBlock();
            tbHeader.FontWeight = FontWeights.Bold;
            tbHeader.Margin = new Thickness(2, 0, 2, 1);
            if (erm.Event_type == "patrol_info")
            {
                tbHeader.Text = erm.BoatName;
            }
            else
            {
                tbHeader.Text = erm.EventName;
            }
            Grid.SetRow(tbHeader, 0);
            Grid.SetColumn(tbHeader, 0);
            Grid.SetColumnSpan(tbHeader, 2);
            myGrid.Children.Add(tbHeader);

            // 3. Second Row: TextBlock in each grid cell
            TextBlock tbRow1Col0 = new TextBlock();
            tbRow1Col0.Text = DatabaseUtilitites.StringToUpperCase(erm.State);
            tbRow1Col0.Margin = new Thickness(2, 0, 2, 1);
            Grid.SetRow(tbRow1Col0, 1);
            Grid.SetColumn(tbRow1Col0, 0);
            myGrid.Children.Add(tbRow1Col0);

            TextBlock tbRow1Col1 = new TextBlock();
            if (erm.Event_type == "patrol_info")
            {
                string returnStatus = string.Empty;
                if (erm.ArrivalDate == null)
                {
                    if (erm.TargetReturnDate != null)
                    {
                        DateTime sc_date = DateTime.Now;
                        var scd = Database.Globals.SelectedCellFromDataGrid;
                        switch (scd.Context)
                        {
                            case "calendar":
                                sc_date = ((DateTime)scd.SelectedMonth).AddDays(int.Parse(scd.ColumnHeader) - 1);
                                break;
                            case "fisherorg_summary":
                                sc_date = (DateTime)scd.SelectedDate;
                                break;
                        }
                        if (((DateTime)erm.TargetReturnDate).Date > sc_date.Date)
                        {
                            if (((DateTime)erm.DepartureDate).Date > DateTime.Now.Date)
                            {
                                TimeSpan ts = ((DateTime)erm.DepartureDate).Date - DateTime.Now.Date;
                                string day_days = "day";
                                if (ts.Days > 1)
                                {
                                    day_days = "days";
                                }
                                returnStatus = $"Departs in {ts.Days} {day_days}";
                            }
                            else
                            {
                                returnStatus = "At sea";
                            }
                        }
                        else if (((DateTime)erm.TargetReturnDate).Date == sc_date.Date.AddDays(-1))

                        //else
                        {
                            returnStatus = "OVERDUE";
                        }
                        else
                        {
                            returnStatus = "UNKNOWN";
                        }
                    }
                    else
                    {
                        returnStatus = "NTRD";
                    }
                }
                else
                {
                    returnStatus = "Returned";
                }
                tbRow1Col1.Text = returnStatus;


                tbRow1Col1.Margin = new Thickness(2, 0, 2, 1);
                switch (returnStatus)
                {
                    case "OVERDUE":
                        tbRow1Col1.Background = Brushes.Red;
                        break;
                    case "NTRD":
                        tbRow1Col1.Background = Brushes.Yellow;
                        break;
                    case "At sea":
                        tbRow1Col1.Background = Brushes.SkyBlue;
                        break;
                    default:
                        if (returnStatus.Contains("Departs in"))
                        {
                            tbRow1Col1.Background = Brushes.LightGreen;
                        }
                        break;
                }
            }

            Grid.SetRow(tbRow1Col1, 1);
            Grid.SetColumn(tbRow1Col1, 1);
            myGrid.Children.Add(tbRow1Col1);

            return myGrid;
        }


        public static bool WindowIsLoaded
        {
            get
            {
                return _instance != null;
            }
        }

        public static EventDetailsWindow Instance
        {
            get
            {
                return _instance;
            }
        }
        private void OnEventsLinkedToPatrol_infoWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SetTitleLable(setToBlank: true);
            Entities.ER_monitoring_event.CurrentOrgID = 0;
            SetButtonVisibility();
        }
        //private void OnEventsLinkedToPatrol_infoWindow_Loaded(object sender, RoutedEventArgs e)

        private void ShowPropertiesNoTreeView()
        {
            rowLinkedEvents.Height = new GridLength(0);
            rowSelectedEvent.Height = new GridLength(2, GridUnitType.Star);
            gridForSelectedEvent.Visibility = Visibility.Visible;

            SetCommonProperties(propertyGridSelectedEvent);
            if (IsNew)
            {
                propertyGridSelectedEvent.SelectedObject = _erm;
                SetEventTypeProperties(propertyGridSelectedEvent, _newEventType);
            }
            else
            {
                propertyGridSelectedEvent.SelectedObject = TripWithNoReturnDate;
                SetEventTypeProperties(propertyGridSelectedEvent, TripWithNoReturnDate.Event_type);
            }

            SetPropertiesForPatrolInfoEvent();
            tabControlEventsSF.Visibility = Visibility.Visible;
            if (IsNew)
            {

            }
            else
            {
                PopulateCatchCompositionGrid(TripWithNoReturnDate);
                PopulateEventUpdatesGrid(TripWithNoReturnDate);
            }
        }
        private void Setup()
        {

            List<Entities.ER_monitoring_event> linked_events = null;
            List<Entities.ER_monitoring_event> unLinked_events = null;
            List<Entities.ER_monitoring_event> patrol_infos = null;
            //Database.SelectedCellFromDataGrid scfd = Database.Globals.SelectedCellFromDataGrid;
            switch (_selectedCellFromDataGrid.Context)

            {

                case "trips_no_return_date":

                    ShowPropertiesNoTreeView();
                    break;

                case "calendar":
                case "fisherorg_summary":
                    rowSelectedEvent.Height = new GridLength(0);
                    rowLinkedEvents.Height = new GridLength(2, GridUnitType.Star);
                    gridForLinkedEvents.Visibility = Visibility.Visible;

                    if (_selectedCellFromDataGrid.Context == "fisherorg_summary")
                    {
                        string columnHeader = _selectedCellFromDataGrid.ColumnHeader;
                        if (columnHeader == "iuufevents")
                        {

                           Database.Globals.ER_monitoring_event_VM.GetIUUCountByDateByOrganization(_selectedCellFromDataGrid.RowHeader, ((DateTime)_selectedCellFromDataGrid.SelectedDate).Date, out patrol_infos);
                        }
                        else if (columnHeader == "malignevents")
                        {
                            Database.Globals.ER_monitoring_event_VM.GetMalignActivitiesCountByDateByOrganization(_selectedCellFromDataGrid.RowHeader, ((DateTime)_selectedCellFromDataGrid.SelectedDate).Date, out patrol_infos);
                        }
                        else
                        {
                            patrol_infos = Database.Globals.ER_monitoring_event_VM.GetPatrolInfoFromFisherOrgSummary(_selectedCellFromDataGrid.RowHeader, _selectedCellFromDataGrid.ColumnHeader, (DateTime)_selectedCellFromDataGrid.SelectedDate);
                        }

                    }
                    else if (_selectedCellFromDataGrid.RowHeader == "Trip info")
                    {
                        patrol_infos = Database.Globals.ER_monitoring_event_VM.GetPatrolInfoFromCalendarDay();
                    }
                    else
                    {
                        patrol_infos = Database.Globals.ER_monitoring_event_VM.GetPatrolInfoFromAttachedEventsFromCalendar(out linked_events);
                    }


                    treeViewPatrolInfos.Items.Clear();
                    foreach (Entities.ER_monitoring_event item in patrol_infos)
                    {

                        TreeViewItem tvi = new TreeViewItem
                        {
                            //Header = $"{item.BoatName} SN:{item.SerialNumber}",
                            Header = AddGridHeaderForEventTreeViewItem(item),
                            Tag = item
                        };

                        if (linked_events != null)
                        {
                            foreach (Entities.ER_monitoring_event subItem in linked_events.Where(t => t.TripInfoNumber == item.SerialNumber))
                            {
                                TreeViewItem tv_sub = new TreeViewItem
                                {
                                    Header = $"{_selectedCellFromDataGrid.RowHeader}",
                                    Tag = subItem
                                };
                                tvi.Items.Add(tv_sub);
                            }
                        }
                        else if (item.ChildEvents != null)
                        {
                            foreach (var child in item.ChildEvents)
                            {

                                TreeViewItem tv_sub = new TreeViewItem
                                {
                                    Header = $"{child.EventName}",
                                    Tag = child
                                };
                                tvi.Items.Add(tv_sub);
                            }
                        }

                        treeViewPatrolInfos.Items.Add(tvi);
                    }

                    if (patrol_infos.Count == 0)
                    {
                        var unattachedEvents = Database.Globals.ER_monitoring_event_VM.GetUnattachedEventsFromCalendar();
                        foreach (var item in unattachedEvents)
                        {
                            TreeViewItem tviUnlinkedEvent = new TreeViewItem
                            {
                                Header = AddGridHeaderForEventTreeViewItem(item),
                                Tag = item
                            };
                            treeViewPatrolInfos.Items.Add(tviUnlinkedEvent);
                        }



                    }

                    if (treeViewPatrolInfos.Items.Count > 0)
                    {
                        ((TreeViewItem)treeViewPatrolInfos.Items[0]).IsSelected = true;
                    }
                    else
                    {
                        //Visibility = Visibility.Collapsed;
                        MessageBox.Show("No patrol info events for this date", Database.Globals.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        //Owner.Focus();
                        //Close();
                    }
                    //}
                    break;
            }

        }



        private PropertyDefinition CreatePropertyDefinition(string targetField, string displayName, int displayOrder)
        {
            PropertyDefinition def = new PropertyDefinition();
            def.TargetProperties.Add(targetField);
            def.DisplayName = displayName;
            def.DisplayOrder = displayOrder;
            return def;
        }


        public bool IsNew
        {
            get; set;
        }

        public string NewEventType
        {
            get { return _newEventType; }
            set
            {
                _newEventType = value;
                //SetEventTypeProperties(eventPropertyGrid, _newEventType);
                //Entities.ER_monitoring_event erm = new Entities.ER_monitoring_event();
                _erm = new Entities.ER_monitoring_event();
                _erm.Event_type = _newEventType;
                _erm.ReporterUserName = Database.Globals.LoggedInUserName;
                _erm.isNew = true;
                _erm.ID = Guid.NewGuid();
                _erm.State = "active";
                switch (_erm.Event_type)
                {
                    case "harrassment":
                        _erm.Priority_label = "Red";
                        break;
                    default:
                        _erm.Priority_label = "Gray";
                        break;
                }
                //SetTitleLable();
                DatabaseUtilitites.SetViewModelsOfERMonitoringEvent(_erm);
                eventPropertyGrid.SelectedObject = _erm;
                ShowPropertiesNoTreeView();
            }
        }

        private void SetTitleLable(bool setToBlank = false)
        {
            if (setToBlank)
            {
                labelEventsTitle.Content = string.Empty;
            }
            else
            {

                string eventName = Database.Globals.SummaryStatVM.GetEventNameFromCode(_erm.Event_type);
                if (IsNew)
                {

                    labelEventsTitle.Content = $"New {eventName} event";
                }
                else
                {
                    if (EarthRangerLogin.LoginSuccess)
                    {
                        labelEventsTitle.Content = $"{eventName} event for updating";
                    }
                    else
                    {
                        labelEventsTitle.Content = $"{eventName} event";
                    }
                }

            }
        }


        private void SetEventTypeProperties(PropertyGrid prpGrid, string event_type)
        {
            int n = prpGrid.PropertyDefinitions.Count;
            SetTitleLable();
            switch (event_type)
            {
                case "return_log-in":
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("DepartureDateString", "Departure date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("ArrivalDateString", "Actual return date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("HasCatch", "Has catch", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TotalCatchAllSpecies", "Total catch weight", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("SeaStateFromSeaStateCode", "Sea state", n++));
                    break;
                case "departure":
                    if (IsNew)
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("FisherOrgID", "Organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OtherOrganization", "Other organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("BoatID", "Name of boat", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetLocationID", "Target location name", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OtherTargetLocationName", "Other target location name", n++));
                    }
                    else
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OrganizationEx", "Organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("BoatName", "Name of boat", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetLocationName", "Target location name", n++));
                    }
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("NumberCrew", "Crew", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("CoordinateAtTargetLocation", "Target location coordinate", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("DepartureDateString", "Departure date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetReturnDateString", "Target return date", n++));
                    break;
                case "patrol_info":
                    //prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("BoatName", "Name of boat", n++));
                    if (IsNew)
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("FisherOrgID", "Organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OtherOrganization", "Other organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("BoatID", "Name of boat", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetLocationID", "Target location name", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OtherTargetLocationName", "Other target location name", n++));
                    }
                    else
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("OrganizationEx", "Organization", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("BoatName", "Name of boat", n++));
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetLocationName", "Target location name", n++));
                    }


                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("NumberCrew", "Crew", n++));
                    if (IsNew)
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetLocation", "Target location coordinate", n++));
                    }
                    else
                    {
                        prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("CoordinateAtTargetLocation", "Target location coordinate", n++));
                    }
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("DepartureDateString", "Departure date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TargetReturnDateString", "Target return date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("ArrivalDateString", "Actual return date", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("HasCatch", "Has catch", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TotalCatchAllSpecies", "Total catch weight", n++));
                    break;

                case "clear":
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TripInfoNumber", "Trip info number", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("ReporterCodeName", "Reporter code name", n++));
                    break;
                case "harassment":
                case "help":
                case "illegal_fishing":
                case "others":
                case "safety_notice":
                case "radio_test":
                case "vessel_of_interest":
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("TripInfoNumber", "Trip info number", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("ReporterCodeName", "Reporter code name", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Vessel_NameMarkings", "Vessel name/markings", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Vessel_flag_expanded", "Flag", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("VesselBehaviorExpanded", "Behavior", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Distance_in_nm", "Distance in NM", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Bearing_0_to_360_degrees", "Bearing", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Volume", "Volume", n++));
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Clarity", "Clarity", n++));
                    break;
            }
        }

        private void SetButtonVisibility()
        {
            foreach (Control c in panelButtons.Children)
            {
                c.Visibility = Visibility.Collapsed;
            }

            if (IsNew)
            {
                buttonOK.Visibility = Visibility.Visible;
                buttonCancel.Visibility = Visibility.Visible;
                _userCanEdit = true;
            }
            else
            {

                buttonEarthRangerWeb.Visibility = Visibility.Visible;
                if (EarthRangerLogin.LoginSuccess)
                {
                    _userCanEdit = true;
                    if (EarthRangerLogin.UserProfile.data.permissions.@event.Contains("change"))
                    {
                        buttonUpdate.Visibility = Visibility.Visible;
                    }
                    else if (EarthRangerLogin.UserProfile.data.permissions.@event.Contains("delete"))
                    {
                        buttonDelete.Visibility = Visibility.Visible;
                    }
                    buttonCancel.Visibility = Visibility.Visible;
                }
                else
                {
                    buttonClose.Visibility = Visibility.Visible;
                }
            }
        }
        private void SetCommonProperties(PropertyGrid prpGrid)
        {
            int n = 0;
            prpGrid.PropertyDefinitions.Clear();

            try
            {
                if (!IsNew)
                {
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("SerialNumber", "Serial #", n++));
                }
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("State", "State", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("ReporterUserName", "Reported by", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("EventTimeString", "Event time", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Priority", "Priority", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Priority_label", "Priority label", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Created_atString", "Created on", n++));
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Updated_atString", "Updated on", n++));
                if (IsNew)
                {
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Location", "Location coordinates", n++));
                }
                else
                {
                    prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("CoordinateAtLocation", "Location coordinates", n++));
                }
                prpGrid.PropertyDefinitions.Add(CreatePropertyDefinition("Remarks", "Remarks", n++));
            }
            catch (Exception ex)
            {
                Database.Logger.Log(ex);
            }
            prpGrid.IsReadOnly = !_userCanEdit;
        }
        private void SetPropertiesForPatrolInfoEvent()
        {

        }
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "buttonDelete":
                    if (Database.Globals.ER_monitoring_event_VM.DeleteRecordFromRepo(_erm))
                    {
                        MessageBox.Show(
                            "Record deleted from database",
                            Database.Globals.MessageBoxCaption,
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                            );
                        Close();
                    }
                    break;
                case "buttonClose":
                    Close();
                    break;
                case "buttonEarthRangerWeb":
                    string event_url = $@"https://fishrightph.pamdas.org/events/{_erm.ID}";
                    System.Diagnostics.Process.Start(event_url);
                    break;
            }
        }

        private void OnTabControlSelectionChanged(object sender, SelectionChangedEventArgs e)
        {


            if (e.OriginalSource.GetType().Name == "TabControl")
            {
                dataGridCatchComposition.Visibility = Visibility.Collapsed;
                dataGridEventUpdates.Visibility = Visibility.Collapsed;
                switch (((TabItem)((TabControl)e.OriginalSource).SelectedItem).Name)
                {
                    case "tabCatchComposition":
                        dataGridCatchComposition.Visibility = Visibility.Visible;
                        break;
                    case "tabEventUpdates":
                        dataGridEventUpdates.Visibility = Visibility.Visible;
                        break;
                }
            }
        }

        private void OnGridPreparePropertyItem(object sender, PropertyItemEventArgs e)
        {
            PropertyGrid pg = (PropertyGrid)sender;
            ER_monitoring_event erm = pg.SelectedObject as ER_monitoring_event;
            PropertyItem prp = (PropertyItem)e.Item;

            switch (prp.PropertyName)
            {
                case "OtherTargetLocationName":
                    UpdatePropertyVisibility(prp, erm.TargetLocationID == 0);
                    break;
                case "OtherOrganization":
                    UpdatePropertyVisibility(prp, erm.FisherOrgID == 0);
                    break;
            }



        }

        private void UpdatePropertyVisibility(PropertyItem item, bool isVisible)
        {
            item.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
