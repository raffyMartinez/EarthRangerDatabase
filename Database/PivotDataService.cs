using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;
using System.Windows.Data;

namespace EarthRangerDatabase.Database
{
    public class PivotDataService
    {
        public static ObservableCollection<ExpandoObject> PivotMonthEventCounts(
            out List<string> distinctEventTypes)
        {

            List<MonthEventCounts> rawData = SummaryStatRepository.getMonthEventCounts();

            // 1. Get distinct EventTypes sorted alphabetically to generate columns
            distinctEventTypes = rawData
                .Select(x => x.EventType)
                .Distinct()
                .OrderBy(e => e)
                .ToList();

            // 2. Group raw data by Month (formatted as "MMM-yyyy")
            var groupedByMonth = rawData
                .GroupBy(x => x.MonthOfEvent.ToString("MMM-yyyy"))
                .OrderBy(g => DateTime.ParseExact(g.Key, "MMM-yyyy", null));

            var pivotedRows = new ObservableCollection<ExpandoObject>();

            foreach (var monthGroup in groupedByMonth)
            {
                IDictionary<string, object> row = new ExpandoObject();

                // Set the Row Header property
                row["Month"] = monthGroup.Key;

                // Map counts for each event type (default to 0 if absent for that month)
                foreach (var eventType in distinctEventTypes)
                {
                    var match = monthGroup.FirstOrDefault(x => x.EventType == eventType);
                    row[eventType] = match?.EventCount ?? 0;
                }

                pivotedRows.Add((ExpandoObject)row);
            }

            return pivotedRows;
        }
    }
}
