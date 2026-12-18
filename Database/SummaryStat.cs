using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Database
{

    public class EventCalendarRow
    {
        public string EventType { get; set; }

        public Dictionary<int, int> DailyCounts { get; set; }
            = new Dictionary<int, int>();
    }
    public class MonthEventRow
{
    public DateTime MonthOfEvent { get; set; }

    public string MonthDisplay =>
        MonthOfEvent.ToString("MMM-yyyy");

    public Dictionary<string, int> EventCounts { get; set; }
        = new Dictionary<string, int>();
}
    public class EventNameCode
    {
        public string EventCode { get; set; }
        public string EventName { get; set; }
        public Guid EventID { get; set; }
    }

    public class DayEventCounts
    {
        public DateTime DayOfEvent { get; set; }
        public string EventType { get; set; }
        public int EventCount { get; set; }
        public override string ToString()
        {
            return $"{EventType}: n{EventCount} {DayOfEvent.ToString("MMM-dd-yyyy")}";
        }
    }
    public class MonthEventCounts
    {
        public DateTime MonthOfEvent { get; set; }
        public string EventType { get; set; }
        public int EventCount { get; set; }
    }
    public class SummaryStat
    {
        
        public int ID { get; set; }
        public DateTime DateOfSummary { get; set; }
        public int TotalRecordCount { get; set; }
        public int TripInfoEventCount { get; set; }

        public int SafetyNoticeEventCount { get; set; }
        public int HelpEventCount { get; set; }
        public int IllegalActivityEventCount { get; set; }

        public int VesselOfInterestEventCount { get; set; }

        public int ClearEventCount { get; set; }

        public int OtherEventCount { get; set; }

        public DateTime EarliestCreatedDate { get; set; }
        public DateTime LatestCreatedDate { get; set; }
        public DateTime EarliestUpdatedDate { get; set; }
        public DateTime LatestUpdatedDate { get; set; }

        public DateTime EarliestEventTime{ get; set; }
        public DateTime LatestEventTime { get; set; }

        public DateTime? LatestDepartedDate { get; set; }
        public DateTime? EarliestDepartedDate { get; set; }

        public DateTime? LatestArrivedAtTargetLocationDate { get; set; }
        public DateTime? EarliestArrivedAtTargetLocationDate { get; set; }

        public DateTime? LatestTargetReturnDate { get; set; }
        public DateTime? EarliestTargetReturnDate { get; set; }

        public int? NumberOfTripsWithCatch { get; set; }

        public double? TotalCatchOfTrips{ get; set; }

        public int? CountOfTripsWithCoordinatesForTargetLocation { get; set; }
    }
}
