using System;
using System.Collections.Generic;
using System.Text;

namespace EarthRangerDatabase.Entities
{
    public class FR_events
    {
    }

    public class Attributes
    {
    }

    public class Data
    {
        public int count { get; set; }
        public string next { get; set; }
        public object previous { get; set; }
        public List<Result> results { get; set; }
    }

    public class EventDetails
    {
        public string hangin { get; set; }
        public string is_globestarlink_available { get; set; }
        public string boat_name { get; set; }
        public string organization { get; set; }
        public int? Number_of_Crew { get; set; }
        public DateTime? departure_date { get; set; }
        public TargetLocation Target_Location { get; set; }
        public string target_location { get; set; }
        public string fg_location_name { get; set; }
        public string target_location_name { get; set; }
        public DateTime? target_return_date_log_in { get; set; }
        public DateTime? actual_arrival_date_log_in { get; set; }
        public bool napagbawalan_ba_ako_para_makapunta_sa_lugar_na_pangisdaan { get; set; }
        public List<Update> updates { get; set; }


        //public int? TripInfoNumber
        //{
        //    get
        //    {
        //        int.TryParse(trip_info_number, out int v);
        //        if ((Double)v == Double.Parse(trip_info_number))
        //        {
        //            return v;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //}
        public double? trip_info_number { get; set; }
        //public required string Reporter_Codename { get; set; }
        public string Reporter_Codename { get; set; }
        public string vessel_behavior_notes { get; set; }
        public string additional_info { get; set; }
        public string vessel_nameidentity { get; set; }
        public int? volume { get; set; }

        public int? clarity { get; set; }
        public string vessel_name { get; set; }
        public string Vessel_NameMarkings { get; set; }
        public string Vessel_Flag { get; set; }

        public string vessel_flag { get; set; }
        public string Vessel_Flag_if_other { get; set; }
        //public string vessel_flag_if_other { get; set; }
        public string behavior { get; set; }
        public string behavior_notes { get; set; }
        public string Vessel_Behavior { get; set; }
         public string Vessel_behavior { get; set; }
        public double? distance_in_nm { get; set; }
        public int? Bearing_0_to_360_degrees { get; set; }
        //public int? bearing_0-360_degrees{ get; set; }
        public string catch_yn { get; set; }

        public string Additional_notes { get; set; }
        public double? total_catch_all_species_combined_kg { get; set; }
        public string species_1 { get; set; }
        public double? species_1_catch_kg { get; set; }
        public string species_2 { get; set; }
        public double? species_2_catch_kg { get; set; }
        public string species_3 { get; set; }
        public double? species_3_catch_kg { get; set; }
        public string species_4 { get; set; }
        public double? species_4_catch_kg { get; set; }
        public string species_5 { get; set; }
        public double? species_5_catch_kg { get; set; }
        public string species_6 { get; set; }
        public double? species_6_catch_kg { get; set; }
        public string remarks { get; set; }

        //from skylight to earthranger integration
        public string event_id { get; set; }
        public string flag { get; set; }
        public string flag_if_other { get; set; }

        public DateTime created_at { get; set; }
        public string entry_link { get; set; }
        public DateTime updated_at { get; set; }
        public int vessel_0_mmsi { get; set; }
        public string vessel_0_name { get; set; }
        public string vessel_0_type { get; set; }
        public int vessel_1_mmsi { get; set; }
        public string vessel_1_name { get; set; }
        public string vessel_1_type { get; set; }
        public string vessel_0_class { get; set; }
        public string vessel_1_class { get; set; }
        public string vessel_0_category { get; set; }
        public string vessel_0_track_id { get; set; }
        public string vessel_1_category { get; set; }
        public string vessel_1_track_id { get; set; }
        public string vessel_0_vessel_id { get; set; }
        public string vessel_1_vessel_id { get; set; }
        public string vessel_0_gfw_vessel_id { get; set; }
        public string vessel_1_gfw_vessel_id { get; set; }
        public List<string> vessel_0_country_filter { get; set; }
        public List<string> vessel_1_country_filter { get; set; }
        public string vessel_0_display_country { get; set; }
        public string vessel_1_display_country { get; set; }
        //public List<Update> updates { get; set; }
        public double? fishing_score { get; set; }
        public int? vessel_0_length { get; set; }
        public double? osr_score { get; set; }
        public int? vessel_1_length { get; set; }
        public int? vessel_1_imo { get; set; }
        public int? vessel_0_imo { get; set; }
        public string visit_type { get; set; }
    }

    public class Geojson
    {
        public string type { get; set; }
        public Geometry geometry { get; set; }
        public Properties properties { get; set; }
    }

    public class Geometry
    {
        public string type { get; set; }
        public List<double> coordinates { get; set; }
    }

    public class Icon
    {
        public string iconUrl { get; set; }
        public List<int> iconSize { get; set; }
        public List<int> iconAncor { get; set; }
        public List<int> popupAncor { get; set; }
        public string className { get; set; }
    }

    public class Location
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Properties
    {
        public string message { get; set; }
        public DateTime datetime { get; set; }
        public string image { get; set; }
        public Icon icon { get; set; }
    }

    public class ReportedBy
    {
        public string name { get; set; }
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string id { get; set; }
        public string content_type { get; set; }
        public User user { get; set; }
    }
    public class Result
    {
        public string id { get; set; }

        public bool is_new { get; set; }
        public Location location { get; set; }
        public DateTime time { get; set; }
        public object end_time { get; set; }
        public string message { get; set; }
        public string provenance { get; set; }
        public string event_type { get; set; }
        public string event_category { get; set; }
        public int priority { get; set; }
        public string priority_label { get; set; }
        public Attributes attributes { get; set; }
        public object comment { get; set; }
        public object title { get; set; }


        public ReportedBy reported_by { get; set; }
        public string state { get; set; }

        public List<Note> notes { get; set; }
        public List<object> is_contained_in { get; set; }
        public List<object> files { get; set; }
        public DateTime sort_at { get; set; }
        public List<object> patrol_segments { get; set; }
        public object geometry { get; set; }
        public DateTime updated_at { get; set; }
        public DateTime created_at { get; set; }
        public string icon_id { get; set; }
        public int serial_number { get; set; }
        public string url { get; set; }
        public string image_url { get; set; }
        public Geojson geojson { get; set; }
        public bool is_collection { get; set; }
        public EventDetails event_details { get; set; }
        public List<object> related_subjects { get; set; }
        public List<Update> updates { get; set; }
        public List<object> patrols { get; set; }


        //from skylight to earthranger integration
        //public string id { get; set; }
        //public Location location { get; set; }
        //public DateTime time { get; set; }
        //public object end_time { get; set; }
        //public string message { get; set; }
        //public string provenance { get; set; }
        //public string event_type { get; set; }
        //public string event_category { get; set; }
        //public int priority { get; set; }
        //public string priority_label { get; set; }
        //public Attributes attributes { get; set; }
        //public object comment { get; set; }
        //public string title { get; set; }
        //public object reported_by { get; set; }
        //public string state { get; set; }
        //public List<object> is_contained_in { get; set; }
        //public List<object> files { get; set; }
        //public DateTime sort_at { get; set; }
        //public List<object> patrol_segments { get; set; }
        //public object geometry { get; set; }
        //public DateTime updated_at { get; set; }
        //public DateTime created_at { get; set; }
        //public string icon_id { get; set; }
        //public int serial_number { get; set; }
        //public string url { get; set; }
        //public string image_url { get; set; }
        //public Geojson geojson { get; set; }
        //public bool is_collection { get; set; }
        //public EventDetails event_details { get; set; }
        //public List<object> related_subjects { get; set; }
        //public List<Update> updates { get; set; }
        //public List<object> patrols { get; set; }
    }

    public class FR_ER_Events_Root

    {
        public Data data { get; set; }
        public Status status { get; set; }
    }

    public class Status
    {
        public int code { get; set; }
        public string message { get; set; }
    }

    public class TargetLocation
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Update
    {
        public string message { get; set; }
        public DateTime time { get; set; }
        public string text { get; set; }
        public User user { get; set; }
        public string type { get; set; }
    }

    public class User
    {
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string id { get; set; }
        public string content_type { get; set; }
    }

    public class Note
    {
        public string id { get; set; }
        public string text { get; set; }
        public string @event { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public List<Update> updates { get; set; }
    }

}
