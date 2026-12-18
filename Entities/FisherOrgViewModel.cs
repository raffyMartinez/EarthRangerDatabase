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
    public class FisherOrgViewModel : IDisposable
    {
        public ObservableCollection<FisherOrg> FisherOrgCollection { get; set; }
        private FisherOrgRepository _orgsRepository;
        private bool _editSuccess = false;
        private static StringBuilder _csv = new StringBuilder();
        private Dictionary<string, FisherOrg> _orgLookup = new Dictionary<string, FisherOrg>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<int, FisherOrg> _orgLookupByID = new Dictionary<int, FisherOrg>();

        public FisherOrgViewModel()
        {
            _orgsRepository = new FisherOrgRepository();
            FisherOrgCollection = new ObservableCollection<FisherOrg>(_orgsRepository.FisherOrgs);

            FisherOrgCollection.CollectionChanged += FisherOrgCollection_CollectionChanged;
            FillOrgLookup();
        }

        private void AddOrgToLookup(FisherOrg org)
        {
            _orgLookup[org.FisherOrgName] = org;

            if (!string.IsNullOrWhiteSpace(org.FisherOrgAbbrev))
            {
                _orgLookup[org.FisherOrgAbbrev] = org;
            }

            if (!string.IsNullOrWhiteSpace(org.FisherOrgOtherName))
            {
                _orgLookup[org.FisherOrgOtherName] = org;
            }

        }

        private void FillOrgLookup()
        {
            foreach(var org in FisherOrgCollection)
            {
                AddOrgToLookup(org);
            }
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
                FisherOrgCollection.Clear();
                FisherOrgCollection = null;
                _orgsRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        private void FisherOrgCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        FisherOrg newItem = FisherOrgCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            //_editSuccess = SetCSV(newItem);
                        }
                        else
                        {
                            _editSuccess = _orgsRepository.Add(newItem);
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<FisherOrg> tempListOfRemovedItems = e.OldItems.OfType<FisherOrg>().ToList();
                        _editSuccess = _orgsRepository.Delete(tempListOfRemovedItems[0].FisherOrgID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<FisherOrg> tempList = e.NewItems.OfType<FisherOrg>().ToList();
                        {
                            _editSuccess = _orgsRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
        public FisherOrg FisheOrgFromOrgID(int id)
        {
            return FisherOrgCollection.FirstOrDefault(t => t.FisherOrgID == id);
        }

        
        public FisherOrg FisherOrgFromName(string orgName)
        {
            if (_orgLookup.TryGetValue(orgName, out FisherOrg foundOrg))
            {
                return foundOrg;
            }
            else
            {
                return null;
            }
            //return FisherOrgCollection.SingleOrDefault(t=>
            //    string.Equals(t.FisherOrgName, orgName, StringComparison.OrdinalIgnoreCase) ||
            //    string.Equals(t.FisherOrgAbbrev, orgName, StringComparison.OrdinalIgnoreCase)
            //    );
            //return FisherOrgCollection.FirstOrDefault(t => t.FisherOrgName == orgName || t.FisherOrgAbbrev==orgName);
        }
        public bool DeleteRecordInRepo(FisherOrg org)
        {
            if (org == null)
                throw new Exception("Org cannot be null");

            int index = 0;
            while (index < FisherOrgCollection.Count)
            {
                if (FisherOrgCollection[index].FisherOrgID == org.FisherOrgID)
                {
                    FisherOrgCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool UpdateRecordInRepo(FisherOrg org)
        {
            if (org == null)
                throw new Exception("Error: Org cannot be null");

            int index = 0;
            while (index < FisherOrgCollection.Count)
            {
                if (FisherOrgCollection[index].FisherOrgID == org.FisherOrgID)
                {
                    FisherOrgCollection[index] = org;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool AddToRepo(FisherOrg org)
        {
            if (org == null)
                throw new ArgumentNullException("Error: The argument is Null");
            FisherOrgCollection.Add( org);
            //ER_event_updates_collection.Add(update);
            if(_editSuccess)
            {
                AddOrgToLookup(org);
            }
            return _editSuccess;
        }
        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("POs")}\r\n{_csv}";
            }
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }
        public static bool SetCSV(FisherOrg org)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("POID", org.FisherOrgID.ToString());
            myDict.Add("POName", org.FisherOrgName);
            myDict.Add("Location", org.FisherOrgLocation);

            _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "POs"));
            return true;
        }

    }
}
