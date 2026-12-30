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
    public class BoatsViewModel:IDisposable
    {
        public ObservableCollection<Boat>BoatsCollection { get; set; }
        private BoatsRepository _boatsRepository;
        private bool _editSuccess = false;
        private static StringBuilder _csv = new StringBuilder();

        public BoatsViewModel()
        {
            _boatsRepository = new BoatsRepository();
            BoatsCollection = new ObservableCollection<Boat>(_boatsRepository.Boats);
            BoatsCollection.CollectionChanged += BoatsCollection_CollectionChanged;
        }

        public string BoatNameFromID(int boatID)
        {
            return BoatsCollection.FirstOrDefault(t => t.BoatID == boatID).BoatName;
        }
        public bool DeleteRecordInRepo(Boat boat)
        {
            if (boat == null)
                throw new Exception("Boat cannot be null");

            int index = 0;
            while (index < BoatsCollection.Count)
            {
                if (BoatsCollection[index].BoatID == boat.BoatID)
                {
                    BoatsCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool UpdateRecordInRepo(Boat boat)
        {
            if (boat == null)
                throw new Exception("Error: Boat cannot be null");

            int index = 0;
            while (index < BoatsCollection.Count)
            {
                if (BoatsCollection[index].BoatID == boat.BoatID)
                {
                    BoatsCollection[index] = boat;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool AddToRepo(Boat boat)
        {
            if (boat == null)
                throw new ArgumentNullException("Error: The argument is Null");
            BoatsCollection.Add( boat);
            //ER_event_updates_collection.Add(update);
            return _editSuccess;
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
                BoatsCollection.Clear();
                BoatsCollection = null;
                _boatsRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        private void BoatsCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        Boat newItem = BoatsCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            //_editSuccess = SetCSV(newItem);
                        }
                        else
                        {
                            _editSuccess = _boatsRepository.Add(newItem);
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<Boat> tempListOfRemovedItems = e.OldItems.OfType<Boat>().ToList();
                        _editSuccess = _boatsRepository.Delete(tempListOfRemovedItems[0].BoatID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<Boat> tempList = e.NewItems.OfType<Boat>().ToList();
                        {
                            _editSuccess = _boatsRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }

        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("Boats")}\r\n{_csv}";
            }
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }
        public static bool SetCSV(Boat boat)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("BoatID", boat.BoatID.ToString());
            myDict.Add("BoatName", boat.BoatName);
            _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "Boats"));
            return true;
        }

    }
}
