using System;
using System.Collections.Generic;
using System.Text;
using EarthRangerDatabase.Entities;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.IO;
using EarthRangerDatabase.Mapping;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Database
{
    public static class Globals
    {
        public static string LoggedInUserName { get; set; }
        public static bool HasInternet { get; private set; }

        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
        public static async Task<bool> IsConnectedToInternetAsync()
        {
            HasInternet = true;
            try
            {
                using (var response = await HttpClient.GetAsync("http://clients3.google.com/generate_204"))
                {
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                HasInternet = false;
                return false;

            }

        }



        public static bool HasInternetConnection()
        {
            try
            {
                if (System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
                {
                    using (var client = new WebClient())
                    {
                        using (client.OpenRead("http://clients3.google.com/generate_204"))
                        {
                            HasInternet = true;
                            return true;
                        }
                    }

                }
                else
                {
                    HasInternet = false;
                    return false;
                }
            }
            catch
            {
                HasInternet = false;
                return false;
            }
        }
        static Globals()
        {
            HttpClient = new HttpClient();
        }

        public static HttpClient HttpClient { get; private set; }
        public static string MessageBoxCaption
        {
            get
            {
                return "EarthRanger Database Desktop App";
            }
        }
        public static SelectedCellFromDataGrid SelectedCellFromDataGrid { get; set; }
        public static SummaryStatViewModel SummaryStatVM { get; private set; }
        public static ER_monitoring_event_view_model ER_monitoring_event_VM { get; private set; }

        public static ER_EventUpdate_ViewModel ER_EventUpdate_ViewModel { get; private set; }
        public static SpeciesCatch_view_model SpeciesCatch_VM { get; private set; }

        public static FishingTripViewModel FishingTripViewModel { get; private set; }

        public static BoatsViewModel BoatsViewModel { get; private set; }

        public static ERUserViewModel ERUserViewModel { get; private set; }
        public static FisherOrgViewModel FisherOrgViewModel { get; private set; }
        public static NamedExtentViewModel NamedExtentViewModel { get; set; }
        public static FishingGroundViewModel FishingGroundViewModel { get; private set; }
        public static MainWindow MainWindow { get; set; }

        public static void Cleanup()
        {

            FisherOrgViewModel?.Dispose();
            ERUserViewModel?.Dispose();
            BoatsViewModel?.Dispose();
            FishingGroundViewModel?.Dispose();
            FishingTripViewModel?.Dispose();
            ER_monitoring_event_VM.Dispose();
            NamedExtentViewModel?.Dispose();


            FisherOrgViewModel = null;
            ERUserViewModel = null;
            BoatsViewModel = null;
            FishingGroundViewModel = null;
            FishingTripViewModel = null;
            ER_monitoring_event_VM = null;
            NamedExtentViewModel = null;
            SummaryStatVM = null;

            HttpClient = null;
            MainWindow = null;

        }
        public static void InstantiateGlobalEntities()
        {
            FisherOrgViewModel = new FisherOrgViewModel();
            ERUserViewModel = new ERUserViewModel();
            BoatsViewModel = new BoatsViewModel();
            FishingGroundViewModel = new FishingGroundViewModel();
            ER_monitoring_event_VM = new ER_monitoring_event_view_model();
            FishingTripViewModel = new FishingTripViewModel();



            //SpeciesCatch_VM = new SpeciesCatch_view_model();
            //ER_EventUpdate_ViewModel = new ER_EventUpdate_ViewModel();
            SummaryStatVM = new SummaryStatViewModel();

        }


    }
}
