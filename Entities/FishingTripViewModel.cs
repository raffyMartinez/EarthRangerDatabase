using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using EarthRangerDatabase.Database;


namespace EarthRangerDatabase.Entities
{
    public class FishingTripViewModel : IDisposable
    {
        private bool _editSuccess;
        public ObservableCollection<FishingTrip> FishingTripCollection { get; set; }
        private FishingTripRepository FishingTripRepository;
        private static StringBuilder _csv = new StringBuilder();
        public FishingTripViewModel()
        {
            FishingTripRepository = new FishingTripRepository(setIDs: true);
            FishingTripCollection = new ObservableCollection<FishingTrip>(FishingTripRepository.FishingTrips);
            FishingTripCollection.CollectionChanged += FishTripCollection_CollectionChanged;
        }

        public bool DeleteFishingTrip(ER_monitoring_event eme)
        {
            FishingTrip ft = null;
            switch (eme.Event_type)
            {
                case "patrol_info":
                    ft = FishingTripCollection.Where(t => t.TripInfo != null).FirstOrDefault(t => t.TripInfo.ID == eme.ID);
                    break;
                case "departure":
                    ft = FishingTripCollection.Where(t => t.Departure != null).FirstOrDefault(t => t.Departure.ID == eme.ID);
                    break;
                case "return_log-in":
                    ft = FishingTripCollection.Where(t => t.Return != null).FirstOrDefault(t => t.Return.ID == eme.ID);
                    break;
            }
            if (ft != null)
            {
                return DeleteRecordInRepo(ft);
            }
            else
            {
                return true;
            }
        }

        public bool DeleteRecordInRepo(FishingTrip ft)
        {
            if (ft == null)
                throw new Exception("Record ID cannot be null");

            int index = 0;
            while (index < FishingTripCollection.Count)
            {
                if (FishingTripCollection[index].ID == ft.ID)
                {
                    FishingTripCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public List<FishingTrip> BuildFishingTrips(bool refreshCollection = false)
        {
            var eventTypes = new[] { "departure", "return_log-in" };
            
            var palawanWatchStandUsedID = Guid.Parse(Globals.ERUserViewModel.GetUserByUserName("Pwatcher").ID);
            
            var tripEvents = Globals.ER_monitoring_event_VM.ER_monitoring_event_collection
                .Where(t => eventTypes.Contains(t.Event_type))
                .Where(t => t.DepartureDate.HasValue)
                .Where(t => t.UserID != palawanWatchStandUsedID)
                .ToList();

            //var events = Globals.ER_monitoring_event_VM.ER_monitoring_event_collection.Where(t => t.DepartureDate.HasValue);

            var g = tripEvents
               .GroupBy(e => new { e.UserID, ((DateTime)e.DepartureDate).Date });

            List<FishingTrip> fishingTrips = tripEvents
                .OrderByDescending(t=>t.DepartureDate)
               .GroupBy(e => new { e.UserID, ((DateTime)e.DepartureDate).Date })
               .Select(group => new FishingTrip
               {
                   Departure = group.FirstOrDefault(e => e.Event_type == "departure"),
                   Return = group.FirstOrDefault(e => e.Event_type == "return_log-in"),
                   //TripInfo = group.FirstOrDefault(e => e.Event_type == "patrol_info")
               })
               .ToList();


            if (refreshCollection)
            {
                FishingTripCollection = new ObservableCollection<FishingTrip>(fishingTrips);
            }
            return fishingTrips;
        }
        public List<FishingTrip> BuildFishingTripsEx(bool refreshCollection = false)
        {
            List<FishingTrip> trips = new List<FishingTrip>();
            var departureAndReturnEvents = Globals.ER_monitoring_event_VM.GetDepartureAndReturnEvents();
            var departures = departureAndReturnEvents.Where(t => t.Event_type == "departure").ToList();
            var returns = departureAndReturnEvents.Where(t => t.Event_type == "return_log-in").ToList();
            var patrol_infos = Globals.ER_monitoring_event_VM.GetPatrolInfoEvents();


            FishingTrip trip;
            foreach (var departure in departures)
            {
                var matching_return = returns.FirstOrDefault(t => t.UserID == departure.UserID && t.DepartureDate == departure.DepartureDate);
                if (matching_return != null)
                {
                    matching_return.MatchingEvent = departure;
                    departure.MatchingEvent = matching_return;
                }
                trip = new FishingTrip
                {
                    Departure = departure,
                    Return = matching_return,
                    TripInfo = null
                };

                trips.Add(trip);
            }

            var unmatched_returns = returns.Where(t => t.Event_type == "return_log-in" && t.MatchingEvent == null).ToList();

            foreach (var unmatched_return in unmatched_returns)
            {
                trip = new FishingTrip
                {
                    Departure = null,
                    Return = unmatched_return,
                    TripInfo = null
                };
                trips.Add(trip);
            }

            foreach (var patrol_info in patrol_infos)
            {
                trip = new FishingTrip
                {
                    Departure = null,
                    Return = null,
                    TripInfo = patrol_info
                };
                trips.Add(trip);
            }

            if (refreshCollection)
            {
                FishingTripCollection = new ObservableCollection<FishingTrip>(trips);
            }
            return trips;
        }
        public int CountTripsWithDepartureAndReturn()
        {
            return FishingTripCollection.Where(t => t.Departure != null && t.Return != null).Count();
        }
        public int CountTripsWithTripInfo()
        {
            return FishingTripCollection.Where(t => t.TripInfo != null).Count();
        }

        public int CountTripsWithDepartureOnly()
        {
            return FishingTripCollection.Where(t => t.Departure != null && t.Return == null).Count();
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                //foreach (var item in FishingTripCollection)
                //{
                //    item?.Departure.ER_EventUpdate_ViewModel.Dispose();
                //    item?.Return.SpeciesCatch_View_Model.Dispose();
                //    item?.TripInfo.ER_EventUpdate_ViewModel.Dispose();
                //    item.TripInfo?.SpeciesCatch_View_Model.Dispose();
                //}
                FishingTripCollection.Clear();
                FishingTripCollection = null;
                FishingTripRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        public static bool SetCSV(FishingTrip ft)
        {
            bool success = false;
            try
            {
                Dictionary<string, string> myDict = new Dictionary<string, string>();
                myDict.Add("RowID", ft.ID.ToString());
                if (ft.Departure is null)
                {
                    myDict.Add("DepartureID", null);
                }
                else
                {
                    myDict.Add("DepartureID", ft.Departure.ID.ToString());
                }
                if (ft.Return is null)
                {
                    myDict.Add("ReturnID", null);
                }
                else
                {
                    myDict.Add("ReturnID", ft.Return.ID.ToString());
                }
                if (ft.TripInfo is null)
                {
                    myDict.Add("TripInfoID", null);
                }
                else
                {
                    myDict.Add("TripInfoID", ft.TripInfo.ID.ToString());
                }

                _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "ERFishingTrips"));
                success = true;
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
            return success;
        }

        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("ERFishingTrips")}\r\n{_csv}";
            }
        }
        public static bool HasCSV
        {
            get
            {
                return _csv.Length > 0;
            }
        }

        public static void ClearCSV()
        {
            _csv.Clear();
        }

        public bool AddRecordToRepo(FishingTrip ft)
        {
            if (ft == null)
                throw new ArgumentNullException("Error: The argument is Null");

            FishingTripCollection.Add(ft);
            return _editSuccess;
        }
        private void FishTripCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        FishingTrip newItem = FishingTripCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            _editSuccess = SetCSV(newItem);

                        }
                        else
                        {
                            _editSuccess = FishingTripRepository.Add(newItem);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<FishingTrip> tempListOfRemovedItems = e.OldItems.OfType<FishingTrip>().ToList();
                        _editSuccess = FishingTripRepository.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<FishingTrip> tempList = e.NewItems.OfType<FishingTrip>().ToList();
                        {
                            _editSuccess = FishingTripRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
    }
}
