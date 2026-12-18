using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EarthRangerDatabase.Database;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace EarthRangerDatabase.Entities
{
    public class ERUserViewModel : IDisposable
    {
        private const string ApiUrl = "https://fishrightph.pamdas.org/api/v1.0/users/";
        private const string Token = "QyeU6267WYUhnHKE4hA7SgE3TZypNUNyUH77LtB7";
        private static ERUsersRoot _erUsers_root = new ERUsersRoot();
        private static string _json;
        private static int _page = 0;


        public ObservableCollection<ERUser> ERUsersCollection { get; set; }
        private ERUserRepository ERUserRepository;
        private bool _editSuccess = false;
        private static StringBuilder _csv = new StringBuilder();

        public ERUser GetUserByUserName(string userName)
        {
            return ERUsersCollection.FirstOrDefault(t => t.Username == "Pwatcher");
        }
        public static async Task<bool> GetFromServer()
        {
            try
            {
                if (await GetUsersFromERServerAsync())
                {
                    //ERUserRepository.AddBulk();
                    AddBulkToDatabase.AddBulk(forUsersOnly: true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            if (_erUsers_root.data == null)
            {
                return false;
            }
            else
            {
                return _erUsers_root.data.Count > 0;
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
                ERUsersCollection.Clear();
                ERUsersCollection = null;
                ERUserRepository = null;
                ClearCSV();
            }
            // free native resources if there are any.
        }
        public ERUserViewModel()
        {
            ERUserRepository = new ERUserRepository();
            ERUsersCollection = new ObservableCollection<ERUser>(ERUserRepository.ErUsers);
            ERUsersCollection.CollectionChanged += ERUsersCollection_CollectionChanged; ;
        }

        public static string CSV
        {
            get
            {
                return $"{DatabaseUtilitites.GetColumnNamesCSV("ERUsers")}\r\n{_csv}";
            }
        }
        public static void ClearCSV()
        {
            _csv.Clear();
        }
        public static bool SetCSV(ERUser user)
        {
            Dictionary<string, string> myDict = new Dictionary<string, string>();
            myDict.Add("UserID", user.ID.ToString());
            //myDict.Add("FirstName", user.first_name);
            //myDict.Add("LastName", user.last_name);
            //myDict.Add("Role", user.role);
            //myDict.Add("EMail", user.email);
            myDict.Add("UserName", user.Username);
            //myDict.Add("IsStaff", user.is_staff.ToString());
            //myDict.Add("IsSuperUser", user.is_superuser.ToString());
            myDict.Add("DateJoined", user.Date_joined.ToString());
            myDict.Add("IsActive", user.Is_active.ToString());
            //if (user.last_login is null)
            //{
            //    myDict.Add("LastLogin", string.Empty);
            //}
            //else
            //{
            //    myDict.Add("LastLogin", ((DateTime)user.last_login).ToString());
            //}
            myDict.Add("LastLogIn", user.Last_login.ToString());
            //myDict.Add("AcceptedEULA", user.accepted_eula.ToString());
            myDict.Add("IsFisher", user.IsFisher.ToString());

            _csv.AppendLine(DatabaseUtilitites.CSVFromObjectDataDictionary(myDict, "ERUsers"));
            return true;
        }
        private void ERUsersCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            _editSuccess = false;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        ERUser newItem = ERUsersCollection[e.NewStartingIndex];
                        if (newItem.DelayedSave)
                        {
                            _editSuccess = SetCSV(newItem);
                        }
                        else
                        {
                            //_editSuccess = eR_EventUpdateRepository.Add(newItem);
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        List<ERUser> tempListOfRemovedItems = e.OldItems.OfType<ERUser>().ToList();
                        _editSuccess = ERUserRepository.Delete(tempListOfRemovedItems[0].ID);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        List<ERUser> tempList = e.NewItems.OfType<ERUser>().ToList();
                        {
                            _editSuccess = ERUserRepository.Update(tempList[0]);      // As the IDs are unique, only one row will be effected hence first index only
                        }
                    }
                    break;
            }
        }

        static async Task<bool> GetUsersFromERServerAsync()
        {
            bool success = false;
            bool isNew = true;
            using (var client = new HttpClient())
            {
                // Authorization header
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);

                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                if (Globals.ERUserViewModel.Count() > 0)
                {
                    isNew = false;
                }

                success = await ProcessJson(ApiUrl, client, isNew);
            }
            return success;
        }

        public bool AddUser(ERUser user)
        {
            if (user == null)
                throw new ArgumentNullException("Error: The argument is Null");
            ERUsersCollection.Add(user);
            return _editSuccess;
        }

        public ERUser GetUserFromGUID(string userID)
        {
            return ERUsersCollection.FirstOrDefault(t => t.ID == userID);
        }

        public int AddUserCount { get; private set; }
        public bool AddUsers(List<ERUserUserFromServer> users,  bool isNew=true)
        {
            AddUserCount = 0;
            foreach (var item in users)
            {
                bool proceed = true;
                if(!isNew)
                {
                    proceed = Globals.ERUserViewModel.GetUserFromGUID(item.id) is null;
                }
                if (proceed)
                {
                    ERUser eruser = new ERUser
                    {
                        Username = item.username,
                        ID = item.id,
                        Date_joined = item.date_joined,
                        Last_login = item.last_login,
                        DelayedSave=true,
                        Is_active = item.is_active
                    };

                    if (Globals.ERUserViewModel.AddUser(eruser))
                    {
                        AddUserCount++;
                    }
                }
            }
            return AddUserCount > 0;
        }
        private static async Task<bool> ProcessJson(string url, HttpClient client, bool isNew)
        {
            //_urls.Add(url);
            bool success = false;

            using (var response = await client.GetAsync(url))
            {
                response.EnsureSuccessStatusCode();
                _json = await response.Content.ReadAsStringAsync();
            }
            _page++;
            System.Diagnostics.Debug.WriteLine($"start reading page {_page}");

            try
            {
                _erUsers_root = JsonSerializer.Deserialize<ERUsersRoot>(
                    _json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = false
                    });
            }
            catch (Exception ex)
            {
                if (ex.InnerException.Message != "Either the JSON value is not in a supported format, or is out of bounds for an Int32.")
                {
                    Logger.Log(ex);
                }
                else
                {

                }
            }

            if (_erUsers_root == null)
            {
                throw new Exception("Unable to deserialize API response.");
            }
            else
            {
                success = Globals.ERUserViewModel.AddUsers(_erUsers_root.data, isNew);
            }



            // Check for more pages
            //if (!string.IsNullOrEmpty(_fr_er_events_root.data.next))
            //{
            //    return _fr_er_events_root.data.next;
            //}
            //else
            //{
            //    if (ER_monitoring_event_view_model.HasCSV)
            //    {
            //        if (Globals.ER_monitoring_event_VM.MakeFishingTripsFromDepartureAndReturnEvents())
            //        {
            //            AddBulkToDatabase.AddBulk();
            //        }

            //    }
            //    return "finished";
            //}

            return success;
        }
        public int Count()
        {
            return ERUsersCollection.Count;
        }
    }

}
