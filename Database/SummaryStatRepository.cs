using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;

namespace EarthRangerDatabase.Database
{
    public class SummaryStatRepository
    {
        public List<SummaryStat> SummaryStats { get; set; }
        public List<EventNameCode> EventNameCodes { get; set; }


        public SummaryStatRepository()
        {
            SummaryStats = getSummaryStats();
            EventNameCodes = GetEventNameCodes();
        }

        public List<EventNameCode> GetEventNameCodes()
        {
            List<EventNameCode> thisList = new List<EventNameCode>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "Select * from ERNameEvents";
                    con.Open();
                    try
                    {
                        var dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            EventNameCode enc = new EventNameCode
                            {
                                EventName = dr["EventName"].ToString(),
                                EventCode = dr["EventCode"].ToString(),
                                EventID = (Guid)dr["EventGUID"]
                            };
                            thisList.Add(enc);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return thisList;
        }

        public static List<DayEventCounts> getDayEventCounts()
        {
            List<DayEventCounts> thisList = new List<DayEventCounts>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    //cmd.CommandText = @"SELECT Format([Time],'mmm-yyyy') AS YearMonth, Event_type, Count(ID) AS n
                    //                    FROM EREvents
                    //                    GROUP BY Format([Time],'mmm-yyyy'), EREvents.Event_type;";

                    cmd.CommandText = @"SELECT 
                                            Format([erevents.time],'mmm-dd-yyyy') AS MonthDayYear, 
                                            ERNameEvents.EventName, 
                                            Count(EREvents.ID) AS n
                                        FROM EREvents 
                                        INNER JOIN ERNameEvents ON EREvents.Event_type = ERNameEvents.EventCode
                                        GROUP BY Format([erevents.time],'mmm-dd-yyyy'), ERNameEvents.EventName";
                    con.Open();
                    try
                    {
                        var dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            DayEventCounts dec = new DayEventCounts
                            {
                                DayOfEvent = DateTime.Parse(dr["MonthDayYear"].ToString()),
                                EventType = dr["EventName"].ToString(),
                                EventCount = (int)dr["n"]
                            };
                            thisList.Add(dec);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }

                }
            }
            return thisList;
        }

        public static List<MonthEventCounts> getMonthEventCounts()
        {
            List<MonthEventCounts> thisList = new List<MonthEventCounts>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    //cmd.CommandText = @"SELECT Format([Time],'mmm-yyyy') AS YearMonth, Event_type, Count(ID) AS n
                    //                    FROM EREvents
                    //                    GROUP BY Format([Time],'mmm-yyyy'), EREvents.Event_type;";

                    cmd.CommandText = @"SELECT 
                                            Format([Time],'mmm-yyyy') AS YearMonth, 
                                            ERNameEvents.EventName, 
                                            Count(EREvents.ID) AS n
                                        FROM EREvents INNER JOIN ERNameEvents ON EREvents.Event_type = ERNameEvents.EventCode
                                        GROUP BY 
                                            Format([Time],'mmm-yyyy'), 
                                            ERNameEvents.EventName;";
                    con.Open();
                    try
                    {
                        var dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            MonthEventCounts mec = new MonthEventCounts
                            {
                                MonthOfEvent = DateTime.Parse(dr["YearMonth"].ToString()),
                                EventType = dr["EventName"].ToString(),
                                EventCount = (int)dr["n"]
                            };
                            thisList.Add(mec);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }

                }
            }
            return thisList;
        }
        public bool Add(SummaryStat ss)
        {
            return false;
        }

        public bool Update(SummaryStat ss)
        {
            return false;
        }

        public bool Delete(int id)
        {
            return false;
        }
        private List<SummaryStat> getSummaryStats()
        {
            return null;
        }
    }
}
