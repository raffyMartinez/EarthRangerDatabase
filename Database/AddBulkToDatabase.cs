using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;
using EarthRangerDatabase.Entities;

namespace EarthRangerDatabase.Database
{
    public static class AddBulkToDatabase
    {
        public static bool AddBulk(bool? forUsersOnly)
        {
            using (OleDbConnection connection = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = connection.CreateCommand())
                {
                    OleDbTransaction transaction = null;
                    try
                    {
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
                        cmd.Transaction = transaction;

                        if (forUsersOnly is null || (bool)forUsersOnly)
                        {
                            File.WriteAllText(DatabaseUtilitites.CSV_file, ERUserViewModel.CSV);
                            cmd.CommandText = $@"INSERT INTO ERUsers SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                            cmd.ExecuteNonQuery();
                        }

                        if (forUsersOnly is null || forUsersOnly == false)
                        {
                            File.WriteAllText(DatabaseUtilitites.CSV_file, ER_monitoring_event_view_model.CSV);
                            cmd.CommandText = $@"INSERT INTO EREvents SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                            cmd.ExecuteNonQuery();

                            File.WriteAllText(DatabaseUtilitites.CSV_file, SpeciesCatch_view_model.CSV);
                            cmd.CommandText = $@"INSERT INTO EREventCatch SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                            cmd.ExecuteNonQuery();

                            File.WriteAllText(DatabaseUtilitites.CSV_file, ER_EventUpdate_ViewModel.UpdateCSV);
                            cmd.CommandText = $@"INSERT INTO EREventUpdates SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                            cmd.ExecuteNonQuery();

                            File.WriteAllText(DatabaseUtilitites.CSV_file, FishingTripViewModel.CSV);
                            cmd.CommandText = $@"INSERT INTO ERFishingTrips SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ER_EventUpdate_ViewModel.ClearCSV();
                        SpeciesCatch_view_model.ClearCSV();
                        ER_monitoring_event_view_model.ClearCSV();
                        FishingTripViewModel.ClearCSV();
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
