using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Collections.ObjectModel;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
using EarthRangerDatabase.Entities.ItemsSources;
using EarthRangerDatabase.Views;
using Newtonsoft.Json;

using Newtonsoft.Json.Linq;

namespace EarthRangerDatabase.Entities
{
    public class ER_monitoring_event : INotifyPropertyChanged

    {
        private int _fisherOrgID;
        private int? _boatID;
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        public bool IsTestData { get; set; }
        public ER_monitoring_event MatchingEvent { get; set; }
        public string SeaStateFromSeaStateCode
        {
            get
            {
                string seaStateString = string.Empty;
                if (SeaState != null)
                {
                    switch (SeaState)
                    {
                        case 0:
                            seaStateString = "0 - Kalma (0 to 0.50 m waves)";
                            break;
                        case 1:
                            seaStateString = "1 - Kaunting alon (0.5 to 1.25 m waves)";
                            break;
                        case 2:
                            seaStateString = "2 - Katamtamang alon (1.25 to 2.5 m waves)";
                            break;
                        case 3:
                            seaStateString = "3 - Malaking alon (2.5 to 4 m waves)";
                            break;
                        case 4:
                            seaStateString = "4 - Sobrang malaking alon (>4 m waves)";
                            break;
                    }

                }
                return seaStateString;
            }
        }

        [ItemsSource(typeof(HangintemsSource))]
        public int? SeaState { get; set; }
        public string IsGlobeStarlinkAvailable { get; set; }
        public List<ER_monitoring_event> ChildEvents { get; set; } = new List<ER_monitoring_event>();
        public ER_monitoring_event ParentEvent { get; set; }
        public bool isNew { get; set; }
        public string ReporterName
        {
            get
            {
                if (!string.IsNullOrEmpty(ReporterUserName))
                {
                    return ReporterUserName;
                }
                else if (!string.IsNullOrEmpty(ReporterCodeName))
                {
                    return ReporterCodeName;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public Guid ID { get; set; }

        public int? Volume { get; set; }
        public int? Clarity { get; set; }
        public DateTime CalendarDate
        {
            get
            {
                DateTime calendarDate;
                switch (Event_type)
                {
                    case "return_log-in":
                        calendarDate = (DateTime)ArrivalDate;
                        break;
                    case "departure":
                        calendarDate = (DateTime)DepartureDate;
                        break;
                    case "patrol_info":
                        if (DepartureDate == null)
                        {
                            if (TargetReturnDate == null)
                            {
                                calendarDate = Time;
                            }
                            else
                            {
                                calendarDate = (DateTime)TargetReturnDate;
                            }
                        }
                        else
                        {
                            calendarDate = (DateTime)DepartureDate;
                        }
                        break;
                    default:
                        calendarDate = Time;
                        break;
                }
                return calendarDate;
            }
        }
        public string OrganizationEx
        {
            get
            {
                if (string.IsNullOrEmpty(Organization))
                {
                    return "Other/Unknown";
                }
                else
                {
                    FisherOrg org = Database.Globals.FisherOrgViewModel.FisherOrgFromName(Organization);
                    if (org == null)
                    {
                        return Organization;
                    }
                    else
                    {
                        return org.FisherOrgName;
                    }

                }
            }
        }
        public string CoordinateAtLocation
        {
            get
            {
                if (LocationY.HasValue && LocationX.HasValue)
                {
                    return $"{((double)LocationY).ToString("N5")}°, {((double)LocationX).ToString("N5")}°";
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public string CoordinateAtTargetLocation
        {
            get
            {
                if (TargetLocationX == null || TargetLocationY == null)
                {
                    return string.Empty;
                }
                else
                {
                    return $"{((double)TargetLocationY).ToString("N5")}°, {((double)TargetLocationX).ToString("N5")}°";
                }
            }
        }
        public SpeciesCatch_view_model SpeciesCatch_View_Model { get; set; }
        public ER_EventUpdate_ViewModel ER_EventUpdate_ViewModel { get; set; }
        public override string ToString()
        {
            string tin = "NULL";
            if (TripInfoNumber != null)
            {
                tin = TripInfoNumber.ToString();
            }
            return $"Serial#:{SerialNumber} type:{Event_type} species count:{SpeciesCatches.Count} update count:{ER_EventUpdates.Count} trip info number:{tin}";
        }
        public string ReporterUserName { get; set; }
        public string Event_type { get; set; } = "Patrol info";

        public string EventName
        {
            get
            {
                string eventName = "";
                switch (Event_type)
                {

                    case "clear": eventName = "Clear"; break;
                    case "harassment": eventName = "Harassment"; break;
                    case "help": eventName = "Help"; break;
                    case "illegal_fishing": eventName = "Illegal activity"; break;
                    case "others": eventName = "Others"; break;
                    case "patrol_info": eventName = "Trip info"; break;
                    case "safety_notice": eventName = "Safety notice"; break;
                    case "vessel_of_interest": eventName = "Vessel of interest"; break;
                    case "radio_test": eventName = "Radio test"; break;
                    case "departure": eventName = "Departure (Log-out)"; break;
                    case "return_log-in": eventName = "Return (Log-in)"; break;
                }
                return eventName;
            }
        }

        [Editor(typeof(EasyDateTimeEditorClocked), typeof(EasyDateTimeEditorClocked))]
        public DateTime Time { get; set; }

        public Guid UserID { get; set; }
        public int? Priority { get; set; }
        [ItemsSource(typeof(PriorityLevelsItemsSource))]
        public string Priority_label { get; set; }
        public DateTime Updated_at { get; set; }

        public DateTime FirstStatusUpdateDate { get; set; }
        public DateTime Created_at { get; set; }

        public string Created_atString
        {
            get
            {
                return Created_at.ToString("MMM-dd-yyyy H:mm");
            }
        }

        public string Updated_atString
        {
            get
            {
                return Updated_at.ToString("MMM-dd-yyyy H:mm");
            }
        }

        public string EventTimeString
        {
            get
            {
                return Time.ToString("MMM-dd-yyyy H:mm");
            }
        }
        public bool IsBarredFromFG { get; set; }

        [Editor(typeof(CoordiinateInputEditor), typeof(CoordiinateInputEditor))]
        public Mapping.Coordinate Location { get; set; }


        public double? LocationX { get; set; }
        public double? LocationY { get; set; }
        public int? SerialNumber { get; set; }

        //[ReadOnly(true)]
        //[ItemsSource(typeof(BoatNamesItemSource))]
        public int? BoatID
        {
            get => _boatID;
            set
            {
                if (_boatID != value)
                {
                    _boatID = value;
                    //OnPropertyChanged(nameof(BoatID));
                }
            }
        }
        public string BoatName { get; set; }
        public static int CurrentOrgID { get; set; }
        [ItemsSource(typeof(StateItemsSource))]
        public string State { get; set; }

        [ItemsSource(typeof(FisherOrgsItemSource))]

        public int FisherOrgID
        {
            get => _fisherOrgID;

            set
            {
                if (_fisherOrgID != value)
                {
                    _fisherOrgID = value;
                    CurrentOrgID = value;
                    BoatID = null;
                    OnPropertyChanged(nameof(FisherOrgID));
                }
            }
        }
        public FisherOrg FisherOrg { get; set; }
        public bool HasCatch { get; set; }





        public string Organization { get; set; }
        public string OtherOrganization { get; set; }
        public int? NumberCrew { get; set; }
        public List<SpeciesCatch> SpeciesCatches { get; set; } = new List<SpeciesCatch>();
        public List<ER_EventUpdate> ER_EventUpdates { get; set; } = new List<ER_EventUpdate>();
        public double? TotalCatchAllSpecies { get; set; }

        //[ItemsSource(typeof(FishingGroundItemsSource))]
        //[Editor(typeof(FishingGroundInputEditor), typeof(FishingGroundInputEditor))]

        private int _targetLocationID;
        [Editor(typeof(SelectFishingGroundEditor), typeof(SelectFishingGroundEditor))]
        public int TargetLocationID
        {
            get { return _targetLocationID; }
            set
            {
                _targetLocationID = value;
                Location = new Mapping.Coordinate();
                TargetLocation = new Mapping.Coordinate();
            }
        }
        public string TargetLocationName { get; set; }

        public string OtherTargetLocationName { get; set; }




        [Editor(typeof(CoordiinateInputEditor), typeof(CoordiinateInputEditor))]
        public Mapping.Coordinate TargetLocation { get; set; }

        public double? TargetLocationX { get; set; }
        public double? TargetLocationY { get; set; }

        public string DepartureDateString
        {
            get
            {
                if (DepartureDate.HasValue)
                {
                    if (Event_type == "departure" || Event_type == "patrol_info")
                    {
                        return ((DateTime)DepartureDate).ToString("MMM-dd-yyyy H:mm");
                    }
                    else
                    {
                        return ((DateTime)DepartureDate).ToString("MMM-dd-yyyy");
                    }
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        [Editor(typeof(EasyDateEditor), typeof(EasyDateEditor))]
        public DateTime? DepartureDateDay { get; set; }
        [Editor(typeof(EasyDateTimeEditorClocked), typeof(EasyDateTimeEditorClocked))]
        public DateTime? DepartureDate { get; set; }
        [Editor(typeof(EasyDateTimeEditorClocked), typeof(EasyDateTimeEditorClocked))]
        public DateTime? TargetReturnDate { get; set; }
        [Editor(typeof(EasyDateTimeEditorClocked), typeof(EasyDateTimeEditorClocked))]
        public DateTime? ArrivalDate { get; set; }
        public string ArrivalDateString
        {
            get
            {
                if (ArrivalDate.HasValue)
                {
                    return ((DateTime)ArrivalDate).ToString("MMM-dd-yyyy H:mm");
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string TargetReturnDateString
        {
            get
            {
                if (TargetReturnDate.HasValue)
                {
                    return ((DateTime)TargetReturnDate).ToString("MMM-dd-yyyy H:mm");
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public int? TripInfoNumber { get; set; }
        public string ReporterCodeName { get; set; }

        [Editor(typeof(MultilineTextEditor), typeof(MultilineTextEditor))]
        public string Remarks { get; set; }

        public bool DelayedSave { get; set; }

        public string Vessel_NameMarkings { get; set; }

        public string Vessel_Flag { get; set; }
        public string Vessel_flag_expanded
        {
            get
            {
                string flag = "";
                switch (Vessel_Flag)
                {
                    case "philippines":
                        flag = "Philippines";
                        break;
                    case "prchina":
                        flag = "People's Republic of China";
                        break;
                    case "taiwan":
                        flag = "Taiwan";
                        break;
                    case "USA":
                        flag = "United States of America";
                        break;
                    case "vietnam":
                        flag = "Vietnam";
                        break;
                    case "other":
                        flag = "Other";
                        break;
                }
                return flag;
            }
        }
        public string VesselBehaviorExpanded
        {
            get
            {
                string vesselBehaviorExpanded = "";
                switch (Event_type)
                {
                    case "harassment":
                        switch (Vessel_Behavior)
                        {
                            case "blocking":
                                vesselBehaviorExpanded = "Blocking / Pagharang, pagbangga o mapanganib na paglapit";
                                break;
                            case "boarding":
                                vesselBehaviorExpanded = "Boarding / Sapilitang pagsampa ng dayuhan sa bangka ng Pilipinong mangingisda";
                                break;
                            case "non_lethal_attack":
                                vesselBehaviorExpanded = "Non-lethal attack / Paninindak gamit ang malakas na ingay, ilaw, laser, o water cannon";
                                break;
                            case "shadowing":
                                vesselBehaviorExpanded = "Shadowing / Pagbuntot, pananakot, o pagpapalibot";
                                break;
                            case "verbal":
                                vesselBehaviorExpanded = "Verbal / Naninita, pananakot, paguutos na umalis";
                                break;
                        }
                        break;
                    case "help":
                    case "vessel_of_interest":
                        switch (Vessel_Behavior)
                        {
                            case "fishing":
                                vesselBehaviorExpanded = "Fishing / nangingisda";
                                break;
                            case "moving":
                                vesselBehaviorExpanded = "Moving / naglalayag";
                                break;
                            case "other":
                                vesselBehaviorExpanded = "Other / Iba";
                                break;
                            case "stationary":
                                vesselBehaviorExpanded = "Stationary / nakaangkla";
                                break;
                            case "suspiciousbehavior":
                                vesselBehaviorExpanded = "Suspicious behavior/ Kahina-hinalang kilos";
                                break;


                        }
                        break;
                    case "illegal_fishing":
                        switch (Vessel_Behavior)
                        {
                            case "illegal_fishing":
                                vesselBehaviorExpanded = "Bawal na pangingisda";
                                break;
                            case "other_illegal":
                                vesselBehaviorExpanded = "Bawal na gawain maliban sa pangingisda";
                                break;
                        }
                        break;



                }
                return vesselBehaviorExpanded;
            }
        }
        public string Vessel_Behavior { get; set; }

        public double? Distance_in_nm { get; set; }

        public int? Bearing_0_to_360_degrees { get; set; }
    }
    public abstract class FishingTripDetails
    {
        [JsonProperty("boat_name")]
        public string BoatName { get; set; }

        [JsonProperty("organization")]
        public string Organization { get; set; }

        [JsonProperty("Number_of_Crew")]
        public int? NumberOfCrew { get; set; }

        [JsonProperty("number_of_crew")]
        public int? NumberOfCrewEx { get; set; }

        [JsonProperty("catch_yn")]
        public string CatchYn { get; set; }
        [JsonProperty("remarks")]
        public string Remarks { get; set; }
        [JsonIgnore]
        public FishingTripCatchDetails FishingTripCatch { get; set; }
        [JsonIgnore]
        public DatesAndTargetLocation DatesAndTargetLocation { get; set; }

        [JsonExtensionData]
        private IDictionary<string, JToken> FlattenedFields
        {
            get
            {
                var dict = new Dictionary<string, JToken>();
                var serializer = JsonSerializer.Create(new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DateFormatHandling = DateFormatHandling.IsoDateFormat
                });

                if (FishingTripCatch != null)
                {
                    foreach (var prop in JObject.FromObject(FishingTripCatch, serializer).Properties())
                        dict[prop.Name] = prop.Value;
                }

                if (DatesAndTargetLocation != null)
                {
                    foreach (var prop in JObject.FromObject(DatesAndTargetLocation, serializer).Properties())
                        dict[prop.Name] = prop.Value;
                }

                return dict;
            }
        }
    }
    public class EarthRangerEventPayload
    {
        [JsonProperty("event_type")]
        public string EventType => EventDetails?.EventType;

        [JsonProperty("time")]
        public DateTime? Time { get; set; }

        [JsonProperty("location")]
        public GeoLocation Location { get; set; }

        [JsonProperty("reported_by")]
        public ReportedByUser ReportedBy { get; set; }

        [JsonProperty("event_details")]
        public IEventDetails EventDetails { get; set; }

        //[JsonProperty("remarks")]
        //public string Remarks { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
        [JsonProperty("priority_label")]
        public string Priority_label { get; set; }



    }

    public class GeoLocation
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }
    }



    public interface IEventDetails
    {
        [JsonIgnore]
        string EventType { get; }
    }

    public class ReportedByUser
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("content_type")]
        public string ContentType { get; set; } = "accounts.user";
    }
    public class DepartureEventDetails : FishingTripDetails, IEventDetails
    {
        public DepartureEventDetails(EarthRangerEventPayload parent)
        {
            Parent = parent;
        }
        [JsonIgnore]
        public EarthRangerEventPayload Parent { get; private set; }
        [JsonIgnore]
        public string EventType => "departure";


    }

   // public class ReturnEventDetails : FishingTripCatchDetails, IEventDetails
    public class ReturnEventDetails : FishingTripDetails, IEventDetails
    {
        public ReturnEventDetails(EarthRangerEventPayload parent)
        {
            Parent = parent;
        }

        [JsonIgnore]
        public EarthRangerEventPayload Parent { get; private set; }
        [JsonIgnore]
        public string EventType => "return_log-in";
        [JsonProperty("hangin")]
        public int? SeaState { get; set; }

        //public FishingTripCatchDetails FishingTripCatch { get; set; }



    }

    public class FishingTripCatchDetails
    {
        //[JsonProperty("hangin")]
        //public string SeaState { get; set; }

        [JsonProperty("total_catch_all_species_combined_kg")]
        public double? TotalCatchAllSpeciesCombinedKg { get; set; }
        [JsonProperty("species_1")]
        public string Species1 { get; set; }

        [JsonProperty("species_1_catch_kg")]
        public double? Species1CatchKg { get; set; }

        [JsonProperty("species_2")]
        public string Species2 { get; set; }

        [JsonProperty("species_2_catch_kg")]
        public double? Species2CatchKg { get; set; }

        [JsonProperty("species_3")]
        public string Species3 { get; set; }

        [JsonProperty("species_3_catch_kg")]
        public double? Species3CatchKg { get; set; }

        [JsonProperty("species_4")]
        public string Species4 { get; set; }

        [JsonProperty("species_4_catch_kg")]
        public double? Species4CatchKg { get; set; }

        [JsonProperty("species_5")]
        public string Species5 { get; set; }

        [JsonProperty("species_5_catch_kg")]
        public double? Species5CatchKg { get; set; }

        [JsonProperty("species_6")]
        public string Species6 { get; set; }

        [JsonProperty("species_6_catch_kg")]
        public double? Species6CatchKg { get; set; }
    }

    public class DatesAndTargetLocation
    {
        //[JsonProperty("actual_arrival_date_log_in")]
        //public DateTime ActualReturnDate { get; set; }
        [JsonProperty("departure_date")]
        public DateTime? DepartureDate { get; set; }

        [JsonProperty("Target_Location")]
        public GeoLocation TargetLocationCoords { get; set; }

        [JsonProperty("target_location_coord")]
        public GeoLocation TargetLocationCoordsEx { get; set; }

        [JsonProperty("target_location")]
        public string TargetLocationName { get; set; }

        [JsonProperty("target_location_name")]
        public string TargetLocationNameEx { get; set; }

        // Species 1 - 6 (use double? so unused catch weights are omitted when null)


        [JsonProperty("target_return_date_log_in")]
        public DateTime? TargetReturnDateLogIn { get; set; }

        [JsonProperty("actual_arrival_date_log_in")]
        public DateTime? ActualArrivalDateLogIn { get; set; }

        
    }
    public class PatrolInfoEventDetails : FishingTripDetails, IEventDetails
    {
        [JsonProperty("hangin")]
        public int? SeaState { get; set; }
        public PatrolInfoEventDetails(EarthRangerEventPayload parent)
        {
            Parent = parent;
        }
        [JsonIgnore]
        public EarthRangerEventPayload Parent { get; private set; }
        [JsonIgnore]
        public string EventType => "patrol_info";





    }


}
