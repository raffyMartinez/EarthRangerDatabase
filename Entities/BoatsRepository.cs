using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using EarthRangerDatabase.Database;

namespace EarthRangerDatabase.Entities
{
    class BoatsRepository
    {
        public List<Boat> Boats { get; private set; }


        public BoatsRepository()
        {
            Boats = getBoats();
        }
        public bool Add(Boat boat)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@id", boat.BoatID);
                    cmd.Parameters.AddWithValue("@name", boat.BoatName);
                    if (boat.FisherOrg != null)
                    {
                        cmd.Parameters.AddWithValue("@po_id", boat.FisherOrg.FisherOrgID);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@po_id", DBNull.Value);
                    }


                    cmd.CommandText = "INSERT INTO BOATS (BoatID,BoatName) VALUES (?,?,?)";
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
        public bool Update(Boat boat)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@name", boat.BoatName);
                    if (boat.FisherOrg != null)
                    {
                        cmd.Parameters.AddWithValue("@po_id", boat.FisherOrg.FisherOrgID);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@po_id", DBNull.Value);
                    }
                    cmd.Parameters.AddWithValue("@id", boat.BoatID);

                    cmd.CommandText = "UPDATE BOATS set BoatName=@name, POId=@po_id WHERE BoatID=@id";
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
        public bool Delete(int id)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.CommandText = "DELETE * from Boats WHERE BoatID=@id";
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
        private List<Boat> getBoats()
        {
            List<Boat> boats = new List<Boat>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = "Select * from Boats";
                    try
                    {
                        var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            Boat boat = new Boat
                            {
                                BoatID = (int)reader["BoatID"],
                                BoatName = reader["BoatName"].ToString(),
                            };

                            if (reader["POID"] == DBNull.Value)
                            {
                                boat.FisherOrg = null;
                            }
                            else
                            {
                                boat.FisherOrg = Globals.FisherOrgViewModel.FisheOrgFromOrgID((int)reader["POID"]);
                            }
                            boats.Add(boat);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return boats;
        }
    }
}
