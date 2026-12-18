using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using EarthRangerDatabase.Database;
using System.Linq;


namespace EarthRangerDatabase.Entities
{

    public class SpeciesCatch_view_model:IDisposable
    {
        private bool _editSuccess;
        public ObservableCollection<SpeciesCatch> SpeciesCatchCollection { get; set; }
        private SpeciesCatch_repository speciescatch_repository;
        private static StringBuilder _csv = new StringBuilder();
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public bool UpdateRecordsInRepo(List<SpeciesCatch> items)
        {
            
            int successCount = 0;
            foreach(var item in items)
            {
                if(UpdateRecordInRepo(item))
                {
                    successCount++;
                }
                else
                {
                    item.DelayedSave = false;
                   if( AddRecordToRepo(item))
                    {
                        successCount++;
                    }
                }
            }
            return successCount == items.Count;
        }
        public bool UpdateRecordInRepo(SpeciesCatch item)
        {
            if (item.ID == null)
                throw new Exception("Error: ID cannot be null");

            int index = 0;
            while (index < SpeciesCatchCollection.Count)
            {
                //if (SpeciesCatchCollection[index].ID == item.ID )
                //{
                    if (SpeciesExistsInCollection(item))
                    {
                        _editSuccess = true;
                    }
                    else
                    {
                        SpeciesCatchCollection[index] = item;
                    }
                    index++;
                    //break;
                //}
                
            }
            return _editSuccess;
        }

        private bool SpeciesExistsInCollection(SpeciesCatch item)
        {
            bool exists = false;
            foreach(var sp in SpeciesCatchCollection)
            {
                if (item.SpeciesName==sp.SpeciesName && item.CatchWeightKg==sp.CatchWeightKg && item.Parent.ID==sp.Parent.ID)
                {
                    exists= true;
                    break;
                }
            }
            return exists;
        }

        public bool DeleteAll()
        {
            int collectionCount = SpeciesCatchCollection.Count;
            int n = 0;
            var items = SpeciesCatchCollection.ToList();
            foreach (var item in items)
            {
                if (DeleteRecordInRepo(item))
                {
                    n++;
                }
            }
            return n == collectionCount; ;
        }

        public bool DeleteRecordInRepo(SpeciesCatch c)
        {
            if (c == null)
                throw new Exception("Record ID cannot be null");

            int index = 0;
            while (index < SpeciesCatchCollection.Count)
            {
                if (SpeciesCatchCollection[index].ID == c.ID)
                {
                    SpeciesCatchCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                SpeciesCatchCollection.Clear();
                SpeciesCatchCollection = null;
                speciescatch_repository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }

        public static void ClearCSV()
        {
            _csv.Clear();
        }
        public SpeciesCatch_view_model(ER_monitoring_event parent)
        {
            speciescatch_repository = new SpeciesCatch_repository(parent);
            SpeciesCatchCollection = new ObservableCollection<SpeciesCatch>(speciescatch_repository.SpeciesCatches);
            SpeciesCatchCollection.CollectionChanged += SpeciesCatchCollection_CollectionChanged;
        }
        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("EREventCatch")}\r\n{_csv}";
            }
        }
        public static bool HasCSV
        {
            get
            {
                return _csv.Length > 0;
            }
        }
        public bool AddRecordToRepo(SpeciesCatch item)
        {
            if (item == null)
                throw new ArgumentNullException("Error: The argument is Null");
            SpeciesCatchCollection.Add(item);
            return _editSuccess;
        }
        private static bool SetCSV(SpeciesCatch item)
        {
            try
            {
                Dictionary<string, string> myDict = new Dictionary<string, string>();
                myDict.Add("EREventID", item.Parent.ID.ToString());
                myDict.Add("SpeciesName", item.SpeciesName);
                myDict.Add("SpeciesWt", item.CatchWeightKg.ToString());
                myDict.Add("Sequence", item.Sequence.ToString());
                myDict.Add("RowID", item.ID.ToString());
                _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "EREventCatch"));
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
            return true;
        }
        private void SpeciesCatchCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        SpeciesCatch newItem = SpeciesCatchCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            _editSuccess = SetCSV(newItem);
                        }
                        else
                        {
                            _editSuccess = speciescatch_repository.Add(newItem);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<SpeciesCatch> tempListOfRemovedItems = e.OldItems.OfType<SpeciesCatch>().ToList();
                        _editSuccess = speciescatch_repository.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<SpeciesCatch> tempList = e.NewItems.OfType<SpeciesCatch>().ToList();
                        {
                            _editSuccess = speciescatch_repository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
        }
    }
