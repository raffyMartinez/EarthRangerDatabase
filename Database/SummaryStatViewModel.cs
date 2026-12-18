using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace EarthRangerDatabase.Database
{
    public class SummaryStatViewModel
    {

        private bool _editSuccess;
        public ObservableCollection<SummaryStat> SummaryStatCollection { get; set; }
        private SummaryStatRepository _summaryStats;

        public List<EventNameCode> EventNameCodes;
        public SummaryStatViewModel()
        {
            _summaryStats = new SummaryStatRepository();
            EventNameCodes = _summaryStats.EventNameCodes;
            //SummaryStatCollection = new ObservableCollection<SummaryStat>(_summaryStats.SummaryStats);
            //SummaryStatCollection.CollectionChanged += SummaryStatCollection_CollectionChanged;

        }

        public string GetEventNameFromCode(string code)
        {
            return EventNameCodes.FirstOrDefault(t => t.EventCode == code).EventName;
        }

        public int Count
        {
            get
            {
                return SummaryStatCollection.Count;
            }
        }


        public bool AddRecordToRepo(SummaryStat item)
        {
            if (item == null)
                throw new ArgumentNullException("Error: The argument is Null");
            SummaryStatCollection.Add(item);
            return _editSuccess;
        }
        public bool DeleteRecordFromRepo(int id)
        {
            if (id == 0)
                throw new Exception("Record ID cannot be null");

            int index = 0;
            while (index < SummaryStatCollection.Count)
            {
                if (SummaryStatCollection[index].ID == id)
                {
                    SummaryStatCollection.RemoveAt(index);
                    break;
                }
                index++;
            }
            return _editSuccess;
        }
        public bool UpdateRecordToRepo(SummaryStat item)
        {
            if (item.ID == 0)
                throw new Exception("Error: ID cannot be zero");

            int index = 0;
            while (index < SummaryStatCollection.Count)
            {
                if (SummaryStatCollection[index].ID == item.ID)
                {
                    SummaryStatCollection[index] = item;
                    break;
                }
                index++;
            }
            return _editSuccess;
        }

       private void SummaryStatCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        SummaryStat newItem = SummaryStatCollection[e.NewStartingIndex];
                        _editSuccess = _summaryStats.Add(newItem);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    {
                        List<SummaryStat> tempListOfRemovedItems = e.OldItems.OfType<SummaryStat>().ToList();
                        _editSuccess = _summaryStats.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<SummaryStat> tempList = e.NewItems.OfType<SummaryStat>().ToList();
                        {
                            _editSuccess = _summaryStats.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
    }
}
