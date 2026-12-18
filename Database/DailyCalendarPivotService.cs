using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;
namespace EarthRangerDatabase.Database
{
    public class DailyCalendarPivotService
    {
        public static ObservableCollection<ExpandoObject> BuildMonthlyCalendar(List<DayEventCounts> rawData,int year,int month,out int daysInMonth)
        {
            daysInMonth = DateTime.DaysInMonth(year, month);

            // 1. Filter raw data for the target month and year
            var monthData = rawData
                .Where(x => x.DayOfEvent.Year == year && x.DayOfEvent.Month == month)
                .ToList();

            // 2. Get distinct EventTypes sorted alphabetically
            var eventTypes = rawData
                .Select(x => x.EventType)
                .Distinct()
                .OrderBy(e => e)
                .ToList();

            var pivotedRows = new ObservableCollection<ExpandoObject>();

            // 3. Build a row for each EventType
            foreach (var eventType in eventTypes)
            {
                IDictionary<string, object> row = new ExpandoObject();
                row["EventType"] = eventType;

                // Pre-fill every day of the month with 0
                for (int day = 1; day <= daysInMonth; day++)
                {
                    row[$"Day{day}"] = 0;
                }

                // Aggregate and set counts for matching days
                var eventRecords = monthData.Where(x => x.EventType == eventType);
                foreach (var record in eventRecords)
                {
                    int dayNumber = record.DayOfEvent.Day;
                    string dayKey = $"Day{dayNumber}";

                    // Sum up counts if there are multiple entries for the same day
                    int currentCount = (int)row[dayKey];
                    row[dayKey] = currentCount + record.EventCount;
                }

                pivotedRows.Add((ExpandoObject)row);
            }

            return pivotedRows;
        }
    }
}