using EarthRangerDatabase.Database;
using System;
using System.Collections.Generic;
using System.Data.OleDb;

namespace EarthRangerDatabase.Entities
{
    public class FishingTripRepository
    {
        public List<FishingTrip> FishingTrips { get; set; }


        public FishingTripRepository(bool setIDs = false)
        {
            FishingTrips = getFishingTrips();
        }

        private List<FishingTrip> getFishingTrips()
        {
            List<FishingTrip> trips = new List<FishingTrip>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT * from ERFishingTrips";
                    con.Open();
                    try
                    {
                        OleDbDataReader dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            FishingTrip trip = new FishingTrip
                            {
                                ID = Guid.Parse(dr["RowID"].ToString()),
                                Departure = null,
                                Return = null,
                                TripInfo = null
                            };

                            string dep_id = dr["DepartureID"].ToString();
                            string ret_id = dr["ReturnID"].ToString();

                            if (!string.IsNullOrEmpty(dep_id) && !string.IsNullOrEmpty(ret_id))
                            {
                                trip.Departure = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dep_id));
                                trip.Return = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(ret_id));
                                //trip.UserGUID = trip.Departure.UserID;
                            }
                            else if (!string.IsNullOrEmpty(dep_id))
                            {

                                trip.Departure = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dep_id));
                                //trip.UserGUID = trip.Departure.UserID;
                            }
                            else if (!string.IsNullOrEmpty(ret_id))
                            {
                                if (!string.IsNullOrEmpty(dep_id))
                                {
                                    trip.Return = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dep_id));
                                }
                                //trip.UserGUID = trip.Return.UserID;
                            }
                            else
                            {
                                trip.TripInfo = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dr["TripInfoID"].ToString()));
                                //trip.UserGUID = trip.TripInfo.UserID;

                            }
                            trips.Add(trip);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return trips;
        }

        public bool Add(FishingTrip newItem)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@ID", OleDbType.Guid).Value = newItem.ID;
                    if (newItem.Departure == null)
                    {
                        cmd.Parameters.Add("@DepID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@DepID", OleDbType.Guid).Value = newItem.Departure.ID;
                    }
                    if (newItem.Return == null)
                    {
                        cmd.Parameters.Add("@RetID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@RetID", OleDbType.Guid).Value = newItem.Return.ID;
                    }
                    if (newItem.TripInfo == null)
                    {
                        cmd.Parameters.Add("@TrID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@TrID", OleDbType.Guid).Value = newItem.TripInfo.ID;
                    }

                    cmd.CommandText = @"INSERT INTO ERFishingTrips (
                                            RowID, 
                                            DepartureID, 
                                            ReturnID, 
                                            TripInfoID
                                            ) 
                                            VALUES (?,?,?,?)";
                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }

                }
            }
            return success;
        }

        public bool Delete(Guid id)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@id", OleDbType.Guid).Value = id;
                    cmd.CommandText = "Delete * from ERFishingTrips WHERE RowID=@id";

                    con.Open();

                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }

                }
            }

            return success;
        }

        internal bool Update(FishingTrip ft)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {

                    if (ft.Departure == null)
                    {
                        cmd.Parameters.Add("@DepID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@DepID", OleDbType.Guid).Value = ft.Departure.ID;
                    }
                    if (ft.Return == null)
                    {
                        cmd.Parameters.Add("@RetID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@RetID", OleDbType.Guid).Value = ft.Return.ID;
                    }
                    if (ft.TripInfo == null)
                    {
                        cmd.Parameters.Add("@TrID", OleDbType.Guid).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@TrID", OleDbType.Guid).Value = ft.TripInfo.ID;
                    }
                    cmd.Parameters.Add("@ID", OleDbType.Guid).Value = ft.ID;

                    cmd.CommandText = @"UPDATE ERFishingTrips SET
                                            DepartureID = @DepID,
                                            ReturnID = @RetID,
                                            TripInfoID = @TrID
                                        WHERE
                                            RowID=@ID";
                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }

                }
            }
            return success;
        }
    }
}
