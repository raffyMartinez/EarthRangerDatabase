using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using EarthRangerDatabase.Database;
using System.Linq;
using EarthRangerDatabase.Mapping;

namespace EarthRangerDatabase.Entities
{
    public class ER_monitoring_event_view_model : IDisposable
    {
        private bool _editSuccess;
        public ObservableCollection<ER_monitoring_event> ER_monitoring_event_collection { get; set; }
        private ER_monitoring_event_repository ER_monitoring_event_Repository;
        private static StringBuilder _csv = new StringBuilder();
        private List<ER_monitoring_event> _departureAndArrivalEvents = new List<ER_monitoring_event>();


        public ShapefileFactory.DateSpanToUse DateSpanToUse { get; set; }

        public ShapefileFactory.PatrolInfoDateToUse DateToUse { get; set; }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public List<ER_monitoring_event> GetDepartureAndReturnEvents()
        {
            return ER_monitoring_event_collection.Where(t => t.Event_type == "departure" || t.Event_type == "return_log-in").ToList();
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                foreach (var item in ER_monitoring_event_collection)
                {
                    item?.ER_EventUpdate_ViewModel?.Dispose();
                    item?.SpeciesCatch_View_Model?.Dispose();
                }
                ER_monitoring_event_collection.Clear();
                ER_monitoring_event_collection = null;
                ER_monitoring_event_Repository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        public static bool HasCSV
        {
            get
            {
                return _csv.Length > 0;
            }
        }

        public List<ER_monitoring_event> GetEventsFromLatestDay()
        {
            DateTime lastDay = ((DateTime)MaxUpdatedTime()).Date.AddDays(-5);
            var latestEvents = ER_monitoring_event_collection.Where(t => t.Updated_at >= lastDay);
            return latestEvents.ToList();
        }
        public List<ER_monitoring_event> EventsWithoutActualReturnDate()
        {
            return ER_monitoring_event_collection
                .Where(
                    t => (t.Event_type == "patrol_info" || t.Event_type == "return_log-in") &&
                    t.TargetReturnDate != null &&
                    //((DateTime)t.TargetReturnDate).Date < DateTime.Now.Date.AddDays(-1) &&
                    ((DateTime)t.TargetReturnDate).Date < DateTime.Now.Date.AddDays(0) &&
                    t.ArrivalDate == null)
                .OrderByDescending(t => t.TargetReturnDate)
                .ToList();
        }
        public List<ER_monitoring_event> EventsWithUnResolvedReturnDateEx()
        {
            return ER_monitoring_event_collection
                .Where(
                    t => (t.Event_type == "patrol_info" || t.Event_type == "return_log-in") &&
                    t.TargetReturnDate != null &&
                    (DateTime)t.TargetReturnDate <= DateTime.Now &&
                    ((t.ArrivalDate == null && t.State != "resolved") || t.State != "resolved"))
                .OrderByDescending(t => t.TargetReturnDate)
                .ToList();
        }

        public ER_monitoring_event GetEventFromSerialNumber(int sn)
        {
            return ER_monitoring_event_collection.FirstOrDefault(x => x.SerialNumber == sn);
        }
        public ER_monitoring_event GetEventFromGUID(Guid guid)
        {
            return ER_monitoring_event_collection.FirstOrDefault(x => x.ID == guid);
        }

        public List<ER_monitoring_event> GetPatrolInfoEvents()
        {
            return ER_monitoring_event_collection.Where(t => t.Event_type == "patrol_info").ToList();
        }
        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("EREvents")}\r\n{_csv}";
            }
        }
        public int GetTotalBoatsOutCountByDateByOrganization(string orgName, DateTime basedOnDate)
        {
            //return ER_monitoring_event_collection.
            //            Where(t => string.IsNullOrEmpty(t.Organization) == false && t.DepartureDate.HasValue).
            //            Where(t => t.Organization == orgName).
            //            Where(t => ((DateTime)t.DepartureDate).Date <= basedOnDate.Date).
            //            Where(t => t.ArrivalDate == null || t.ArrivalDate != null && ((DateTime)t.ArrivalDate).Date >= basedOnDate.Date).
            //            Count();

            return ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info" || t.Event_type == "departure").
                        Where(t => t.DepartureDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => ((DateTime)t.DepartureDate).Date == basedOnDate.Date).
                        Count();
        }
        public int GetBoatsReturnedCountByDateByOrganization(string orgName, DateTime basedOnDate)
        {
            return ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info" || t.Event_type == "return_log-in").
                        Where(t => t.ArrivalDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => ((DateTime)t.ArrivalDate).Date == basedOnDate.Date).Count();
        }

        public double GetTotalCatchWtByDateByOrganization(string orgName, DateTime basedOnDate)
        {
            return ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info" || t.Event_type == "return_log-in").
                        Where(t => t.TotalCatchAllSpecies.HasValue && t.ArrivalDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => ((DateTime)t.ArrivalDate).Date == basedOnDate.Date).
                        Sum(t => (double)t.TotalCatchAllSpecies);
        }
        public int GetBoatsOverdueCountByDateByOrganization(string orgName, DateTime basedOnDate)
        {
            //return ER_monitoring_event_collection.
            //            Where(t => string.IsNullOrEmpty(t.OrganizationEx) == false && t.TargetReturnDate.HasValue).
            //            Where(t => t.OrganizationEx == orgName).
            //            Where(t => ((DateTime)t.TargetReturnDate).Date == basedOnDate.Date).
            //            Where(t => t.ArrivalDate == null || ((DateTime)t.ArrivalDate).Date > basedOnDate.Date).Count();

            //return ER_monitoring_event_collection.
            //            Where(t => t.TargetReturnDate.HasValue).
            //            Where(t => t.OrganizationEx == orgName).
            //            Where(t => t.ArrivalDate == null || ((DateTime)t.ArrivalDate).Date > basedOnDate.Date).Count();

            return ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info" && t.TargetReturnDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        //Where(t => ((DateTime)t.TargetReturnDate).Date == basedOnDate.Date).
                        Where(t => ((DateTime)t.TargetReturnDate).Date == basedOnDate.Date.AddDays(-1)).
                        Where(t => t.ArrivalDate == null).Count();
        }

        public int GetIUUCountByDateByOrganization(string name, DateTime basedOnDate, out List<ER_monitoring_event> iuuEvents)
        {
            iuuEvents = new List<ER_monitoring_event>();
            int returnCount = 0;
            List<ER_monitoring_event> events = ER_monitoring_event_collection
                .Where(t => t.Event_type == "illegal_fishing")
                .Where(t => t.Time.Date == basedOnDate).ToList();

            foreach (ER_monitoring_event erme in events)
            {
                if (erme.TripInfoNumber.HasValue)
                {
                    erme.ParentEvent = GetEventFromSerialNumber((int)erme.TripInfoNumber);
                    if (erme.ParentEvent.OrganizationEx == name)
                    {
                        if (erme.ParentEvent.ChildEvents.Count == 0 ||
                            erme.ParentEvent.ChildEvents.FirstOrDefault(t => (int)t.SerialNumber == erme.SerialNumber) == null)
                        {
                            erme.ParentEvent.ChildEvents.Add(erme);
                        }
                        iuuEvents.Add(erme.ParentEvent);
                        returnCount++;

                    }
                }
            }
            return returnCount;
        }
        public int GetMalignActivitiesCountByDateByOrganization(string name, DateTime basedOnDate, out List<ER_monitoring_event> malignEvents)
        {
            malignEvents = new List<ER_monitoring_event>();
            int returnCount = 0;
            List<ER_monitoring_event> events = ER_monitoring_event_collection
                .Where(t => t.Event_type == "harassment")
                .Where(t => t.Time.Date == basedOnDate).ToList();

            foreach (ER_monitoring_event erme in events)
            {
                if (erme.TripInfoNumber.HasValue)
                {
                    erme.ParentEvent = GetEventFromSerialNumber((int)erme.TripInfoNumber);
                    if (erme.ParentEvent.OrganizationEx == name)
                    {
                        if (erme.ParentEvent.ChildEvents.Count == 0 ||
                            erme.ParentEvent.ChildEvents.FirstOrDefault(t => (int)t.SerialNumber == erme.SerialNumber) == null)
                        {
                            erme.ParentEvent.ChildEvents.Add(erme);
                        }
                        if (malignEvents.Count == 0 ||
                            malignEvents.FirstOrDefault(t => t.SerialNumber == erme.ParentEvent.SerialNumber) == null
                            )

                        {
                            malignEvents.Add(erme.ParentEvent);
                        }

                        returnCount++;

                    }
                }
            }
            return returnCount;
        }
        public int GetBoatsSoonToReturnCountByDateByOrganization(string orgName, DateTime basedOnDate)
        {
            return ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info").
                        Where(t => t.DepartureDate.HasValue && t.TargetReturnDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => ((DateTime)t.DepartureDate).Date < basedOnDate.Date).
                        Where(t => ((DateTime)t.TargetReturnDate).Date == basedOnDate.Date.AddDays(+1)).
                        //Where(t => ((DateTime)t.TargetReturnDate).AddDays(-1) == basedOnDate.Date.AddDays(-1)).
                        Count();
        }

        public List<FisherOrgStats> GetFisherOrgStats(DateTime basedOnDate)
        {
            List<FisherOrgStats> thisList = new List<FisherOrgStats>();
            foreach (var orgName in FisherPONames)
            {
                FisherOrgStats poStat = new FisherOrgStats
                {
                    OrgName = orgName,
                    ReturnedToday = GetBoatsReturnedCountByDateByOrganization(orgName, basedOnDate),
                    BoatsOverdue = GetBoatsOverdueCountByDateByOrganization(orgName, basedOnDate),
                    TotalBoatsOut = GetTotalBoatsOutCountByDateByOrganization(orgName, basedOnDate),
                    TotalCatch = GetTotalCatchWtByDateByOrganization(orgName, basedOnDate),
                    BoatsSoonToReturn = GetBoatsSoonToReturnCountByDateByOrganization(orgName, basedOnDate),
                    IUUFEvents = GetIUUCountByDateByOrganization(orgName, basedOnDate, out List<ER_monitoring_event> evs),
                    MalignEvents = GetMalignActivitiesCountByDateByOrganization(orgName, basedOnDate, out evs)
                };
                thisList.Add(poStat);
            }
            return thisList;
        }

        public List<DayEventCounts> GetDayEventCounts()
        {
            List<DayEventCounts> results = ER_monitoring_event_collection
                   .GroupBy(e => new
                   {
                       e.CalendarDate,
                       e.EventName
                   })
                   .Select(g => new DayEventCounts
                   {
                       DayOfEvent = g.Key.CalendarDate,
                       EventType = g.Key.EventName,
                       EventCount = g.Count() // or g.Select(x => x.SerialNumber).Count()
                   })
                   .ToList();

            return results;
        }
        private List<string> GetOrganizationsListEx()
        {
            return ER_monitoring_event_collection.
                Where(t => t.Event_type == "patrol_info").
                OrderBy(t => t.OrganizationEx).
                Select(p => p.OrganizationEx).
                ToHashSet<string>().
                ToList();

        }
        private List<string> GetOrganizationsList()
        {
            return ER_monitoring_event_collection.
                OrderBy(t => t.Organization).
                Where(t => string.IsNullOrEmpty(t.Organization) == false).
                Select(p => p.Organization).
                ToHashSet<string>().
                ToList();

        }
        public int GetNumberOfIUUIncidents(DateTime basedOnDate)
        {
            return ER_monitoring_event_collection
                .Where(t => t.Event_type == "illegal_fishing")
                .Where(t => t.Time.Date == basedOnDate).Count();

        }
        public int GetNumberOfBoatsAtSea(DateTime basedOnDate)
        {
            return ER_monitoring_event_collection
                .Where(t => t.Event_type == "patrol_info")
                .Where(t => t.DepartureDate.HasValue)
                .Where(t => ((DateTime)t.DepartureDate).Date == basedOnDate.Date)
                .Count();

        }

        public int GetNumberOfOverdueBoats(DateTime baseOnDate)
        {
            return ER_monitoring_event_collection.
                Where(t => t.Event_type == "patrol_info").
                Where(t => t.ArrivalDate == null && t.TargetReturnDate.HasValue).
                Where(t => ((DateTime)t.TargetReturnDate).Date < baseOnDate.Date.AddDays(0)).
                //Where(t => ((DateTime)t.TargetReturnDate).Date > baseOnDate.Date.AddDays(-1)).
                Count();
        }
        public double GetTotalCatchAllSpecies(DateTime basedOnDate)
        {
            return ER_monitoring_event_collection
                .Where(t => t.Event_type == "patrol_info")
                .Where(t => t.TotalCatchAllSpecies.HasValue && t.ArrivalDate.HasValue)
                .Where(t => ((DateTime)t.ArrivalDate).Date == basedOnDate.Date)
                .Sum(t => (double)t.TotalCatchAllSpecies);
        }

        public List<ER_monitoring_event> GetPatrolInfoFromFisherOrgSummary(string orgName, string dataContext, DateTime dateContext)
        {
            List<ER_monitoring_event> erms = new List<ER_monitoring_event>();
            switch (dataContext.ToLower())
            {
                case "iuufevents":
                    GetIUUCountByDateByOrganization(orgName, dateContext, out erms);
                    break;
                case "totalcatch":
                case "returnedtoday":
                    erms = ER_monitoring_event_collection.
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => t.ArrivalDate.HasValue && ((DateTime)t.ArrivalDate).Date == dateContext.Date).
                        ToList();
                    break;
                case "totalboatsout":
                    erms = ER_monitoring_event_collection.
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => t.DepartureDate.HasValue && ((DateTime)t.DepartureDate).Date == dateContext.Date).
                        ToList();
                    break;
                case "boatsoverdue":
                    erms = ER_monitoring_event_collection.
                        Where(t => t.TargetReturnDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        //Where(t => ((DateTime)t.TargetReturnDate).Date == dateContext.Date).
                        Where(t => ((DateTime)t.TargetReturnDate).Date == dateContext.Date.AddDays(-1)).
                        Where(t => t.ArrivalDate == null).ToList();
                    break;
                case "boatssoontoreturn":
                    erms = ER_monitoring_event_collection.
                        Where(t => t.Event_type == "patrol_info").
                        Where(t => t.DepartureDate.HasValue && t.TargetReturnDate.HasValue).
                        Where(t => t.OrganizationEx == orgName).
                        Where(t => ((DateTime)t.DepartureDate).Date < dateContext.Date).
                        Where(t => ((DateTime)t.TargetReturnDate).Date == dateContext.Date.AddDays(+1)).
                        //Where(t => ((DateTime)t.TargetReturnDate).AddDays(-1) == dateContext.Date.AddDays(-1)).
                        ToList();
                    break;
            }
            return erms;
        }
        public List<ER_monitoring_event> GetPatrolInfoFromCalendarDay()
        {
            var selectedCell = Database.Globals.SelectedCellFromDataGrid;
            DateTime selectedCellDate = new DateTime(((DateTime)selectedCell.SelectedMonth).Year, ((DateTime)selectedCell.SelectedMonth).Month, int.Parse(selectedCell.ColumnHeader));
            //return ER_monitoring_event_collection.Where(t => t.Event_type == "patrol_info" && t.Time.Date == selectedCellDate).ToList();
            return ER_monitoring_event_collection.Where(t => t.Event_type == "patrol_info" && t.CalendarDate.Date == selectedCellDate).ToList();
        }
        public List<ER_monitoring_event> GetUnattachedEventsFromCalendar()
        {
            List<ER_monitoring_event> events = new List<ER_monitoring_event>();
            var selectedCell = Database.Globals.SelectedCellFromDataGrid;



            if (selectedCell.Context == "calendar" && selectedCell.RowHeader != "Trip info")
            {
                var eventcode = Database.Globals.SummaryStatVM.EventNameCodes.FirstOrDefault(t => t.EventName == selectedCell.RowHeader).EventCode;
                DateTime selectedCellDate = new DateTime(((DateTime)selectedCell.SelectedMonth).Year, ((DateTime)selectedCell.SelectedMonth).Month, int.Parse(selectedCell.ColumnHeader));
                events = ER_monitoring_event_collection.
                    Where(
                        t => t.Event_type == eventcode &&
                        t.CalendarDate.Date == selectedCellDate).ToList();
            }
            return events;
        }
        public List<ER_monitoring_event> GetPatrolInfoFromAttachedEventsFromCalendar(out List<ER_monitoring_event> linked_events)
        {
            var selectedCell = Database.Globals.SelectedCellFromDataGrid;
            DateTime selectedCellDate = new DateTime(((DateTime)selectedCell.SelectedMonth).Year, ((DateTime)selectedCell.SelectedMonth).Month, int.Parse(selectedCell.ColumnHeader));
            //List<ER_monitoring_event> linked_events = new List<ER_monitoring_event>();
            linked_events = new List<ER_monitoring_event>();

            if (!string.IsNullOrEmpty(selectedCell.RowHeader))
            {
                var eventcode = Database.Globals.SummaryStatVM.EventNameCodes.FirstOrDefault(t => t.EventName == selectedCell.RowHeader).EventCode;

                if (selectedCell.Context == "calendar" && selectedCell.RowHeader != "Trip info")
                {
                    linked_events = ER_monitoring_event_collection.
                        Where(
                            t => t.Event_type == eventcode &&
                            t.Time.Date == selectedCellDate).ToList();
                }


                List<int> tripInfoNumbers = linked_events.Where(e => e.TripInfoNumber.HasValue).Select(e => e.TripInfoNumber.Value).ToList();


                List<ER_monitoring_event> patrolInfos = ER_monitoring_event_collection.
                    Where
                    (
                      t => t.SerialNumber.HasValue && t.Event_type == "patrol_info" &&
                      tripInfoNumbers.Contains((int)t.SerialNumber)
                    ).ToList();

                return patrolInfos;
            }
            return null;
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }

        private static bool SetCSV(ER_monitoring_event item)
        {
            try
            {
                Dictionary<string, string> myDict = new Dictionary<string, string>();
                myDict.Add("ID", item.ID.ToString());
                myDict.Add("Time", item.Time.ToString());
                myDict.Add("Event_type", item.Event_type);
                myDict.Add("LocationX", item.LocationX.ToString());
                myDict.Add("LocationY", item.LocationY.ToString());
                myDict.Add("State", item.State);
                myDict.Add("ReportedBy", item.ReporterUserName);
                myDict.Add("Priority", item.Priority.ToString());
                myDict.Add("Priority_label", item.Priority_label);
                myDict.Add("Updated_at", item.Updated_at.ToString());
                myDict.Add("Created_at", item.Created_at.ToString());
                myDict.Add("Serial_no", item.SerialNumber.ToString());
                myDict.Add("Catch_yn", item.HasCatch.ToString());
                myDict.Add("ReporterCodeName", item.ReporterCodeName);
                myDict.Add("TripInfoNumber", item.TripInfoNumber.ToString());
                myDict.Add("Boat_name", item.BoatName);
                myDict.Add("Organization", item.Organization);
                if (item.FisherOrg == null)
                {
                    myDict.Add("POID", "");
                }
                else
                {
                    myDict.Add("POID", item.FisherOrg.FisherOrgID.ToString());
                }
                myDict.Add("Number_crew", item.NumberCrew.ToString());

                if (item.DepartureDate != null)
                {
                    myDict.Add("Departure_date", ((DateTime)item.DepartureDate).ToString());
                }
                else
                {
                    myDict.Add("Departure_date", "");
                }
                myDict.Add("Target_location_name", item.TargetLocationName);
                myDict.Add("Target_location_coord_x", item.TargetLocationX.ToString());
                myDict.Add("Target_location_coord_y", item.TargetLocationY.ToString());
                myDict.Add("Target_Return_Date", item.TargetReturnDate.ToString());
                myDict.Add("Actual_Arrival_Date", item.ArrivalDate.ToString());
                myDict.Add("TotalCatchAllSpecies", item.TotalCatchAllSpecies.ToString());
                myDict.Add("Remarks", string.IsNullOrEmpty(item.Remarks) ? "" : item.Remarks.Replace(',', ';'));
                myDict.Add("Vessel_NameMarkings", item.Vessel_NameMarkings);
                myDict.Add("Vessel_Flag", item.Vessel_Flag);
                myDict.Add("Vessel_Behavior", item.Vessel_Behavior);
                myDict.Add("Distance_in_nm", item.Distance_in_nm.ToString());
                myDict.Add("Bearing_0_to_360_degrees", item.Bearing_0_to_360_degrees.ToString());
                myDict.Add("Volume", item.Volume.ToString());
                myDict.Add("Clarity", item.Clarity.ToString());
                myDict.Add("IsGlobeStarlinkAvailable", item.IsGlobeStarlinkAvailable);
                myDict.Add("SeaState", item.SeaState.ToString());
                myDict.Add("UserID", item.UserID.ToString());
                myDict.Add("IsBarredFromFG", item.IsBarredFromFG.ToString());
                myDict.Add("IsTestData", item.IsTestData.ToString());
                _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "EREvents"));
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
            return true;
        }

        public List<ER_monitoring_event> WhoIsAtSea()
        {
            List<ER_monitoring_event> items = null;
            switch (DateSpanToUse)
            {
                case ShapefileFactory.DateSpanToUse.useToday:
                    items = ER_monitoring_event_collection.
                        Where(
                            t => t.Event_type == "patrol_info" &&
                            t.TargetReturnDate != null &&
                            (DateTime)t.DepartureDate >= DateTime.Now.Date &&
                            (DateTime)t.TargetReturnDate >= DateTime.Now.Date
                            ).ToList();
                    break;
                case ShapefileFactory.DateSpanToUse.useSinceYesterday:
                    DateTime yesterday = DateTime.Now.Date.AddDays(-1);
                    items = ER_monitoring_event_collection.
                        Where(
                            t => t.Event_type == "patrol_info" &&
                            t.DepartureDate != null &&
                            ((DateTime)t.DepartureDate).Date >= yesterday
                            ).ToList();
                    break;
                case ShapefileFactory.DateSpanToUse.useSinceOneWeek:
                    DateTime oneWeek = DateTime.Now.Date.AddDays(-7);
                    items = ER_monitoring_event_collection.
                        Where(
                            t => t.Event_type == "patrol_info" &&
                            t.DepartureDate != null &&
                            ((DateTime)t.DepartureDate).Date >= oneWeek
                            ).ToList();
                    break;

            }
            return items;
        }

        public List<string> FisherPONames { get; private set; }
        public ER_monitoring_event_view_model()
        {
            ER_monitoring_event_Repository = new ER_monitoring_event_repository();
            ER_monitoring_event_collection = new ObservableCollection<ER_monitoring_event>(ER_monitoring_event_Repository.ER_monitoring_events);
            ER_monitoring_event_collection.CollectionChanged += ER_monitoring_event_collection_CollectionChanged;
            RefreshFisherPONamesList();
        }

        public ER_monitoring_event Get_Monitoring_Event(string userName, DateTime date_departure)
        {
            return ER_monitoring_event_collection.
                Where(t => t.Event_type == "patrol_info" && t.DepartureDate.HasValue).
                Where(t => t.ReporterUserName == userName && ((DateTime)t.DepartureDate).Date == date_departure).
                FirstOrDefault();
        }
        public void RefreshFisherPONamesList()
        {
            //FisherPONames = GetOrganizationsList();
            FisherPONames = GetOrganizationsListEx();
        }
        public DateTime? MaxEventTime()
        {
            if (ER_monitoring_event_collection.Count == 0)
                return null;
            else
                return ER_monitoring_event_collection.Max(x => x.Time);
        }


        public DateTime? MaxUpdatedTime()
        {
            if (ER_monitoring_event_collection.Count == 0)
                return null;
            else
                return ER_monitoring_event_collection.Max(x => x.Updated_at);
        }

        public DateTime? MaxCreatedTime()
        {
            if (ER_monitoring_event_collection.Count == 0)
                return null;
            else
                return ER_monitoring_event_collection.Max(x => x.Created_at);
        }

        public int Count
        {
            get
            {
                return ER_monitoring_event_collection.Count;
            }
        }


        public void AddDepartureAndReturnEvent(ER_monitoring_event eme)
        {
            _departureAndArrivalEvents.Add(eme);
        }

        private List<ER_monitoring_event> _departures = new List<ER_monitoring_event>();
        private List<ER_monitoring_event> _returns = new List<ER_monitoring_event>();
        public bool MakeFishingTripsFromDepartureAndReturnEvents()
        {

            int n = 0;

            _departures = _departureAndArrivalEvents
                .Where(t => t.Event_type == "departure")
                .OrderBy(t => (DateTime)t.DepartureDate)
                .ToList();

            _returns = _departureAndArrivalEvents.Where(t => t.Event_type == "return_log-in")
                .OrderBy(t => t.UserID)
                .ToList();


            FishingTrip ft = null;
            foreach (var item in _departures)
            {
                item.MatchingEvent = _returns
                    .Where(t => t.DepartureDate.HasValue)
                    .FirstOrDefault(t => (DateTime)t.DepartureDate == ((DateTime)item.DepartureDate).Date &&
                         t.UserID == item.UserID);

                if (item.MatchingEvent != null)
                {
                    item.MatchingEvent.MatchingEvent = item;

                    ft = new FishingTrip
                    {
                        Departure = item,
                        Return = item.MatchingEvent,
                        TripInfo = null,
                        DelayedSave = true,
                        ID = Guid.NewGuid()
                    };

                }
                else
                {
                    ft = new FishingTrip
                    {
                        Departure = item,
                        DelayedSave = true,
                        ID = Guid.NewGuid()
                    };

                }

                if (Database.Globals.FishingTripViewModel.AddRecordToRepo(ft))
                {
                    n++;
                }
            }

            foreach (var ret in _returns.Where(t => t.MatchingEvent == null))
            {
                ft = new FishingTrip
                {
                    Return = ret,
                    DelayedSave = true,
                    ID = Guid.NewGuid()
                };
                if (Database.Globals.FishingTripViewModel.AddRecordToRepo(ft))
                {
                    n++;
                }
            }
            return n > 0 || (_departures.Count == 0 && _returns.Count == 0);
        }
        public List<ER_monitoring_event> DepartureAndReturnEvents
        {
            get
            {
                return _departureAndArrivalEvents;
            }
        }
        public bool AddRecordToRepo(ER_monitoring_event item)
        {
            if (item == null)
                throw new ArgumentNullException("Error: The argument is Null");
            ER_monitoring_event_collection.Add(item);

            return _editSuccess;
        }

        public DateTime LatestMonthWithEventData()
        {
            DateTime maxDate = ER_monitoring_event_collection.Max(t => t.Time).Date;
            return maxDate;
        }
        public bool UpdateRecordInRepo(ER_monitoring_event item)
        {
            if (item.ID == null)
                throw new Exception("Error: ID cannot be null");

            int index = 0;
            while (index < ER_monitoring_event_collection.Count)
            {
                if (ER_monitoring_event_collection[index].ID == item.ID)
                {
                    ER_monitoring_event_collection[index] = item;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }

        private bool DeleteEventAndRelatedStuff(ER_monitoring_event ev)
        {
            bool success = false;
            if (ev.SpeciesCatch_View_Model == null)
            {
                ev.SpeciesCatch_View_Model = new SpeciesCatch_view_model(ev);
            }
            if (ev.ER_EventUpdate_ViewModel == null)
            {
                ev.ER_EventUpdate_ViewModel = new ER_EventUpdate_ViewModel(ev);
            }
            if (ev.SpeciesCatch_View_Model.DeleteAll())
            {

                if (ev.ER_EventUpdate_ViewModel.DeleteAll())
                {
                    success = Database.Globals.FishingTripViewModel.DeleteFishingTrip(ev);
                }
            }
            return success;
        }

        public bool DeleteRecordFromRepo(ER_monitoring_event ev)
        {
            _editSuccess = false;
            if (ev == null)
                throw new Exception("Record ID cannot be null");


            int index = 0;
            if (DeleteEventAndRelatedStuff(ev))
            {
                while (index < ER_monitoring_event_collection.Count)
                {
                    if (ER_monitoring_event_collection[index].ID == ev.ID)
                    {
                        ER_monitoring_event_collection.RemoveAt(index);
                        break;
                    }
                    index++;
                }
            }
            return _editSuccess;
        }
        private void ER_monitoring_event_collection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        ER_monitoring_event newItem = ER_monitoring_event_collection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            _editSuccess = SetCSV(newItem);
                            if (_editSuccess)
                            {
                                foreach (ER_EventUpdate upd in newItem.ER_EventUpdates)
                                {
                                    ER_EventUpdate_ViewModel.SetUpdateCSV(upd);
                                }
                            }

                        }
                        else
                        {
                            _editSuccess = ER_monitoring_event_Repository.Add(newItem);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<ER_monitoring_event> tempListOfRemovedItems = e.OldItems.OfType<ER_monitoring_event>().ToList();
                        _editSuccess = ER_monitoring_event_Repository.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<ER_monitoring_event> tempList = e.NewItems.OfType<ER_monitoring_event>().ToList();
                        {
                            _editSuccess = ER_monitoring_event_Repository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
    }
}
