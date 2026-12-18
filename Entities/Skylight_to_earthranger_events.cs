using System;
using System.Collections.Generic;
using System.Text;

namespace EarthRanger.entities
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Attributes_sl_me
    {
    }

    public class Data_sl_me
    {
        public int count { get; set; }
        public string next { get; set; }
        public object previous { get; set; }
        public List<Result> results { get; set; }
    }

    public class EventDetails_sl_me
    {
        public string event_id { get; set; }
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
        public List<Update> updates { get; set; }
        public double? fishing_score { get; set; }
        public int? vessel_0_length { get; set; }
        public double? osr_score { get; set; }
        public int? vessel_1_length { get; set; }
        public int? vessel_1_imo { get; set; }
        public int? vessel_0_imo { get; set; }
        public string visit_type { get; set; }
    }

    public class Geojson_sl_me
    {
        public string type { get; set; }
        public Geometry geometry { get; set; }
        public Properties properties { get; set; }
    }

    public class Geometry_sl_me
    {
        public string type { get; set; }
        public List<double> coordinates { get; set; }
    }

    public class Icon_sl_me
    {
        public string iconUrl { get; set; }
        public List<int> iconSize { get; set; }
        public List<int> iconAncor { get; set; }
        public List<int> popupAncor { get; set; }
        public string className { get; set; }
    }

    public class Location_sl_me
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Properties_sl_me
    {
        public string message { get; set; }
        public DateTime datetime { get; set; }
        public string image { get; set; }
        public Icon icon { get; set; }
    }

    public class Result_sl_me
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
        public string title { get; set; }
        public object reported_by { get; set; }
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

    public class Root_sl_me
    {
        public Data data { get; set; }
        public Status status { get; set; }
    }

    public class Status_sl_me
    {
        public int code { get; set; }
        public string message { get; set; }
    }

    public class Update_sl_me
    {
        public string message { get; set; }
        public DateTime time { get; set; }
        public string text { get; set; }
        public User user { get; set; }
        public string type { get; set; }
    }

    public class User_sl_me
    {
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string id { get; set; }
        public string content_type { get; set; }
    }


}
