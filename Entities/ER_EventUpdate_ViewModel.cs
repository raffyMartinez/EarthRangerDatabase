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
    public class ER_EventUpdate_ViewModel : IDisposable
    {
        public ObservableCollection<ER_EventUpdate> ER_event_updates_collection { get; set; }
        private ER_EventUpdateRepository eR_EventUpdateRepository;
        private bool _editSuccess = false;
        private static StringBuilder _update_csv = new StringBuilder();
        public bool DeleteAll()
        {
            int collectionCount = ER_event_updates_collection.Count;
            int n = 0;
            var items = ER_event_updates_collection.ToList();
            foreach (var item in items)
            {
                if (DeleteRecordInRepo(item))
                {
                    n++;
                }
            }
            return n == collectionCount; ;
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
                ER_event_updates_collection.Clear();
                ER_event_updates_collection = null;
                eR_EventUpdateRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }

        public ER_EventUpdate_ViewModel()
        {
            eR_EventUpdateRepository = new ER_EventUpdateRepository();
            ER_event_updates_collection = new ObservableCollection<ER_EventUpdate>();
            ER_event_updates_collection.CollectionChanged += ER_event_updates_collection_CollectionChanged;
        }
        public ER_EventUpdate_ViewModel(ER_monitoring_event monitoringEvent, bool forUpdate = false)
        {
            eR_EventUpdateRepository = new ER_EventUpdateRepository(monitoringEvent, forUpdate);
            ER_event_updates_collection = new ObservableCollection<ER_EventUpdate>(eR_EventUpdateRepository.ER_EventUpdates);
            ER_event_updates_collection.CollectionChanged += ER_event_updates_collection_CollectionChanged;
        }

        public bool AddRecordToRepo(ER_EventUpdate update)
        {
            if (update == null)
                throw new ArgumentNullException("Error: The argument is Null");
            ER_event_updates_collection.Insert(0, update);
            //ER_event_updates_collection.Add(update);
            return _editSuccess;
        }
        public static string UpdateCSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("EREventUpdates")}\r\n{_update_csv}";
            }
        }
        public static void ClearCSV()
        {
            _update_csv.Clear();
        }
        public static bool SetUpdateCSV(ER_EventUpdate item)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("EventID", item.Parent.ID.ToString());
            myDict.Add("UpdateType", item.UpdateType);
            myDict.Add("UpdateMessage", item.UpdateMessage);
            myDict.Add("UpdateTime", item.UpdateTime.ToString());
            myDict.Add("UserName", item.UpdateUser);
            myDict.Add("UpdateText", item.UpdateText);
            myDict.Add("RowID", item.ID.ToString());

            _update_csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "EREventUpdates"));
            return true;
        }

        public bool UpdateRecordsInRepo(List<ER_EventUpdate> updates)
        {
            var originalEventsList = ER_event_updates_collection.ToList();
            int n = 0;
            foreach (ER_EventUpdate update in updates)
            {
                if (originalEventsList.FirstOrDefault(t => t.UpdateTime.ToString("G") == update.UpdateTime.ToString("G")) == null)
                {
                    if (AddRecordToRepo(update))
                    {
                        n++;
                    }
                }


            }
            return n > 0;
        }

        public List<EventNameCode> EventNameCodes { get; private set; }
        public bool UpdateRecordInRepo(ER_EventUpdate update)
        {
            if (update.ID == null)
                throw new Exception("Error: ID cannot be null");

            int index = 0;
            while (index < ER_event_updates_collection.Count)
            {
                if (ER_event_updates_collection[index].ID == update.ID)
                {
                    ER_event_updates_collection[index] = update;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }

        public bool DeleteRecordInRepo(ER_EventUpdate update)
        {
            if (update == null)
                throw new Exception("Record ID cannot be null");

            int index = 0;
            while (index < ER_event_updates_collection.Count)
            {
                if (ER_event_updates_collection[index].ID == update.ID)
                {
                    ER_event_updates_collection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        private void ER_event_updates_collection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        ER_EventUpdate newItem = ER_event_updates_collection[e.NewStartingIndex];
                        //    if (newItem.DelayedSave)
                        //    {
                        //        _editSuccess = SetCSV(newItem);
                        //        if (_editSuccess)
                        //        {
                        //            foreach (ER_EventUpdate upd in newItem.ER_EventUpdates)
                        //            {
                        //                SetUpdateCSV(upd);
                        //            }
                        //        }

                        //    }
                        //    else
                        //    {
                        _editSuccess = eR_EventUpdateRepository.Add(newItem);
                        //    }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<ER_EventUpdate> tempListOfRemovedItems = e.OldItems.OfType<ER_EventUpdate>().ToList();
                        _editSuccess = eR_EventUpdateRepository.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<ER_EventUpdate> tempList = e.NewItems.OfType<ER_EventUpdate>().ToList();
                        {
                            _editSuccess = eR_EventUpdateRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
    }
}
