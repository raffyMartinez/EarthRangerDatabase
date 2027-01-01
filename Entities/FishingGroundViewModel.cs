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
    public class FishingGroundCatalogItem
    {
        public int FishingGroundId { get; set; }
        public string FishingGroundName { get; set; }
        public string FishingGroundNameClean { get; set; }
        public bool HasShape { get; set; }
        public int ShapeIndex { get; set; } = -1;
    }
    public class FishingGroundViewModel
    {
        public ObservableCollection<FishingGround> FishingGroundCollection { get; set; }
        private FishingGroundRepository FishingGroundRepository;
        private bool _editSuccess = false;
        private static StringBuilder _csv = new StringBuilder();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public List<FishingGroundCatalogItem> FishingGroundCatalog { get; private set; }

        public List<FishingGroundCatalogItem> BuildFishingGroundCatalog(
            MapWinGIS.Shapefile sf,
            IEnumerable<int> knownLocationIds = null,
            string nameField = "NAME",
            string idField = "")
        {
            var result = new List<FishingGroundCatalogItem>();
            var seenIds = new HashSet<int>();

            int nameIdx = (sf != null && !string.IsNullOrWhiteSpace(nameField))
                ? sf.FieldIndexByName[nameField] : -1;
            int idIdx = (sf != null && !string.IsNullOrWhiteSpace(idField))
                ? sf.FieldIndexByName[idField] : -1;

            if (sf != null && sf.NumShapes > 0)
            {
                for (int i = 0; i < sf.NumShapes; i++)
                {
                    int id = (idIdx >= 0 && sf.CellValue[idIdx, i] != null)
                        ? Convert.ToInt32(sf.CellValue[idIdx, i])
                        : i;

                    string rawName = (nameIdx >= 0 && sf.CellValue[nameIdx, i] != null)
                        ? sf.CellValue[nameIdx, i].ToString()
                        : $"Polygon {id}";

                    result.Add(new FishingGroundCatalogItem
                    {
                        FishingGroundId = id,
                        FishingGroundName = $"{rawName} (ID: {id})",
                        FishingGroundNameClean = rawName,
                        HasShape = true,
                        ShapeIndex = i
                    }); ;
                    seenIds.Add(id);
                }
            }

            // Include locations that exist in event records/tables but lack a shapefile polygon

            foreach (var fg in FishingGroundCollection)
            {
                if (fg.FishingGroundID != 0 && !seenIds.Contains(fg.FishingGroundID))
                {
                    result.Add(new FishingGroundCatalogItem
                    {
                        FishingGroundId = fg.FishingGroundID,
                        FishingGroundName = $"{fg.FishingGroundName} (No shape in layer)",
                        FishingGroundNameClean = fg.FishingGroundName,
                        HasShape = false,
                        ShapeIndex = -1
                    });
                    seenIds.Add(fg.FishingGroundID);
                }
            }



            result.Sort((x, y) => string.Compare(x.FishingGroundName, y.FishingGroundName, StringComparison.OrdinalIgnoreCase));

            FishingGroundCatalogItem fgci = new FishingGroundCatalogItem
            {
                FishingGroundId = 0,
                FishingGroundName = "OTHER",
                HasShape = false,
                ShapeIndex = -1
            };
            result.Insert(0, fgci);

            FishingGroundCatalog = result;
            return result;
        }
        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("FishingGround")}\r\n{_csv}";
            }
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                FishingGroundCollection.Clear();
                FishingGroundCollection = null;
                FishingGroundRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }

        public FishingGroundViewModel()
        {
            FishingGroundRepository = new FishingGroundRepository();
            FishingGroundCollection = new ObservableCollection<FishingGround>(FishingGroundRepository.FishingGrounds);

            FishingGroundCollection.CollectionChanged += FishingGroundCollection_CollectionChanged;
        }
        public static string NameOfSelectedFishingGroundInMap{get;set;}
        public string FishingGroundNameFromID(int id)
        {
            return FishingGroundCollection.FirstOrDefault(t => t.FishingGroundID == id).FishingGroundName;
        }
        public static bool SetCSV(FishingGround fg)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("FGID", fg.FishingGroundID.ToString());
            myDict.Add("FGName", fg.FishingGroundName);
            if (fg.Coordinate != null)
            {
                myDict.Add("ptX", fg.Coordinate.Longitude.ToString());
                myDict.Add("ptY", fg.Coordinate.Latitude.ToString());
            }
            else
            {
                myDict.Add("ptX", "");
                myDict.Add("ptY", "");
            }

            _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "POs"));
            return true;
        }
        private void FishingGroundCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        FishingGround newItem = FishingGroundCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            _editSuccess = SetCSV(newItem);
                        }
                        else
                        {
                            _editSuccess = FishingGroundRepository.Add(newItem);
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<FishingGround> tempListOfRemovedItems = e.OldItems.OfType<FishingGround>().ToList();
                        _editSuccess = FishingGroundRepository.Delete(tempListOfRemovedItems[0]);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<FishingGround> tempList = e.NewItems.OfType<FishingGround>().ToList();
                        {
                            _editSuccess = FishingGroundRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }
    }
}
