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
    public class NamedExtentViewModel:IDisposable
    {
        public ObservableCollection<NamedExtent> NamedExtentsCollection { get; set; }
        private NamedExtentRepository _namedExtentsRepository;
        private bool _editSuccess = false;
        private static StringBuilder _csv = new StringBuilder();

        public NamedExtent GetPhilippinesEEZExtent()
        {
            NamedExtent nex = new NamedExtent
            {
                ExtentName = "Philippines EEZ",
                AutoDefined = true
            };

            nex.Extents = new MapWinGIS.Extents();
            nex.Extents.SetBounds(
                xMin: 113,
                yMin: 3,
                zMin: 0,
                xMax: 130,
                yMax: 23,
                zMax: 0
                );
            return nex;

        }
        public NamedExtentViewModel()
        {
            _namedExtentsRepository = new NamedExtentRepository();
            NamedExtentsCollection = new ObservableCollection<NamedExtent>(_namedExtentsRepository.NamedExtents);
            NamedExtentsCollection.CollectionChanged += NamedExtentsCollection_CollectionChanged;
            NamedExtentsCollection.Add(GetPhilippinesEEZExtent());
        }

        public bool DeleteRecordInRepo(NamedExtent ext)
        {
            if (ext == null)
                throw new Exception("Extent cannot be null");

            int index = 0;
            while (index < NamedExtentsCollection.Count)
            {
                if (NamedExtentsCollection[index].NamedExtentID == ext.NamedExtentID)
                {
                    NamedExtentsCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool UpdateRecordInRepo(NamedExtent ext)
        {
            if (ext == null)
                throw new Exception("Error: Extent cannot be null");

            int index = 0;
            while (index < NamedExtentsCollection.Count)
            {
                if (NamedExtentsCollection[index].NamedExtentID == ext.NamedExtentID)
                {
                    NamedExtentsCollection[index] = ext;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool AddToRepo(NamedExtent ext)
        {
            if (ext == null)
                throw new ArgumentNullException("Error: The argument is Null");
            NamedExtentsCollection.Add(ext);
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
                NamedExtentsCollection.Clear();
                NamedExtentsCollection = null;
                _namedExtentsRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        private void NamedExtentsCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        NamedExtent newItem = NamedExtentsCollection[e.NewStartingIndex];
                        if (!newItem.AutoDefined)
                        {
                            if (newItem.DelayedSave)
                            {
                                _editSuccess = SetCSV(newItem);
                            }
                            else
                            {
                                _editSuccess = _namedExtentsRepository.Add(newItem);
                            }
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<NamedExtent> tempListOfRemovedItems = e.OldItems.OfType<NamedExtent>().ToList();
                        _editSuccess = _namedExtentsRepository.Delete(tempListOfRemovedItems[0]);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<NamedExtent> tempList = e.NewItems.OfType<NamedExtent>().ToList();
                        {
                            _editSuccess = _namedExtentsRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }

        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("NamedExtents")}\r\n{_csv}";
            }
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }
        public static bool SetCSV(NamedExtent ext)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("ExtentID", ext.NamedExtentID.ToString());
            myDict.Add("ExtentName", ext.ExtentName);
            myDict.Add("yMax", ext.Extents.yMax.ToString());
            myDict.Add("yMin", ext.Extents.yMin.ToString());
            myDict.Add("xMax", ext.Extents.xMax.ToString());
            myDict.Add("xMin", ext.Extents.xMin.ToString());
            _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "NamedExtents"));
            return true;
        }
    }
}
