using System;
using System.Collections.Generic;
using System.Text;

namespace EarthRanger.entities
{
// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Attributes_fr_me
    {
    }

    public class Data_fr_me
    {
        public int count { get; set; }
        public string next { get; set; }
        public object previous { get; set; }
        public List<Result> results { get; set; }
    }

    public class EventDetails_fr_me
    {
        public string catch_yn { get; set; }
        public string boat_name { get; set; }
        public string organization { get; set; }
        public int Number_of_Crew { get; set; }
        public DateTime departure_date { get; set; }
        public TargetLocation Target_Location { get; set; }
        public string target_location { get; set; }
        public DateTime target_return_date_log_in { get; set; }
        public DateTime actual_arrival_date_log_in { get; set; }
        public double total_catch_all_species_combined_kg { get; set; }
        public List<Update> updates { get; set; }
        public int? trip_info_number { get; set; }
        public string Reporter_Codename { get; set; }
        public string species_1 { get; set; }
        public double? species_1_catch_kg { get; set; }
        public string species_2 { get; set; }
        public int? species_2_catch_kg { get; set; }
        public string species_3 { get; set; }
        public int? species_3_catch_kg { get; set; }
    }

    public class Geojson_fr_me
    {
        public string type { get; set; }
        public Geometry geometry { get; set; }
        public Properties properties { get; set; }
    }

    public class Geometry_fr_me
    {
        public string type { get; set; }
        public List<double> coordinates { get; set; }
    }

    public class Icon_fr_me
    {
        public string iconUrl { get; set; }
        public List<int> iconSize { get; set; }
        public List<int> iconAncor { get; set; }
        public List<int> popupAncor { get; set; }
        public string className { get; set; }
    }

    public class Location_fr_me
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Properties_fr_me
    {
        public string message { get; set; }
        public DateTime datetime { get; set; }
        public string image { get; set; }
        public Icon icon { get; set; }
    }

    public class ReportedBy_fr_me
    {
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string id { get; set; }
        public string content_type { get; set; }
    }

    public class Result_fr_me
    {
        public string id { get; set; }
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
    }

    public class Root_fr_me
    {
        public Data data { get; set; }
        public Status status { get; set; }
    }

    public class Status_fr_me
    {
        public int code { get; set; }
        public string message { get; set; }
    }

    public class TargetLocation_fr_me
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Update_fr_me
    {
        public string message { get; set; }
        public DateTime time { get; set; }
        public string text { get; set; }
        public User user { get; set; }
        public string type { get; set; }
    }

    public class User_fr_me
    {
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string id { get; set; }
        public string content_type { get; set; }
    }


}
