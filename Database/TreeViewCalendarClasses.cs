using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace EarthRangerDatabase.Database
{
    public class MonthNode
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; } // e.g., "January"
        public int TotalEventCount { get; set; }

        // Display string formatted for the TreeView node
        //public string DisplayText => $"{MonthName} - {TotalEventCount}";
        public string DisplayText
        {
            get
            {
                if(TotalEventCount==0)
                {
                    return MonthName;
                }
                else
                {
                    return $"{MonthName} - {TotalEventCount}";
                }
            }
        }
    }

    public class YearNode
    {
        public int Year { get; set; }
        public List<MonthNode> Months { get; set; } = new List<MonthNode>();

        // Sum of all events for the entire year
        public int TotalYearEvents { get; set; }
        public string DisplayText => $"{Year} (Total: {TotalYearEvents})";
    }

    public class TreeViewDataService
    {
        public static List<YearNode> BuildYearMonthTree(List<MonthEventCounts> rawData)
        {
            if (rawData == null || !rawData.Any())
                return new List<YearNode>();

            // 1. Get all distinct years present in the dataset
            var years = rawData
                .Select(x => x.MonthOfEvent.Year)
                .Distinct()
                .OrderBy(y => y);

            var treeData = new List<YearNode>();

            foreach (var year in years)
            {
                var yearNode = new YearNode { Year = year };
                var yearRecords = rawData.Where(x => x.MonthOfEvent.Year == year).ToList();

                // 2. Loop through all 12 calendar months (1 to 12)
                for (int monthNumber = 1; monthNumber <= 12; monthNumber++)
                {
                    // Get month name (e.g., "January", "February")
                    string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(monthNumber);

                    // Sum EventCounts for this year and month across all EventTypes
                    int totalEvents = yearRecords
                        .Where(x => x.MonthOfEvent.Month == monthNumber)
                        .Sum(x => x.EventCount);

                    yearNode.Months.Add(new MonthNode
                    {
                        MonthName = monthName,
                        TotalEventCount = totalEvents,
                        MonthNumber = monthNumber
                    });
                }

                yearNode.TotalYearEvents = yearNode.Months.Sum(m => m.TotalEventCount);
                treeData.Add(yearNode);
            }

            return treeData;
        }
    }
    class TreeViewCalendarClasses
    {
    }
}
