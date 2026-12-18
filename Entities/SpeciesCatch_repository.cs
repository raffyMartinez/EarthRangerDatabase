using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using EarthRangerDatabase.Database;
using System.IO;

namespace EarthRangerDatabase.Entities
{
    public class SpeciesCatch_repository
    {
        public List<SpeciesCatch> SpeciesCatches { get; set; }

        public SpeciesCatch_repository()
        {
            SpeciesCatches = getSpeciesCatches();
        }

        public SpeciesCatch_repository(ER_monitoring_event parent)
        {
            SpeciesCatches = getSpeciesCatches(parent);
        }
        
        private List<SpeciesCatch> getSpeciesCatches(ER_monitoring_event parent=null )
        {
            List<SpeciesCatch> this_list = new List<SpeciesCatch>();
            try
            {
                using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
                {
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "Select * from EREventCatch";
                        if(parent!=null)
                        {
                            cmd.Parameters.AddWithValue("@parentID",parent.ID.ToString());
                            cmd.CommandText = "Select * from EREventCatch where EREventID = @parentID";
                        }
                        con.Open();
                        try
                        {
                            var dataReader = cmd.ExecuteReader();
                            while (dataReader.Read())
                            {
                                SpeciesCatch sp = new SpeciesCatch
                                {
                                    SpeciesName = dataReader["SpeciesName"].ToString(),
                                    CatchWeightKg = dataReader["SpeciesWt"]==DBNull.Value?null:(double?)dataReader["SpeciesWt"],
                                    Sequence = (int)dataReader["Sequence"],
                                    ID = Guid.Parse(dataReader["RowID"].ToString())
                                };
                                if(parent==null)
                                {
                                    sp.Parent = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dataReader["EREventID"].ToString()));
                                    sp.Parent.SpeciesCatches.Add(sp);
                                }
                                else
                                {
                                    sp.Parent = parent;
                                    parent.SpeciesCatches.Add(sp);
                                }
                                this_list.Add(sp);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Log(ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
            return this_list;
        }


        public bool Add(SpeciesCatch sp)
        {
            bool success = false;
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@p_id", sp.Parent.ID.ToString());
                    cmd.Parameters.AddWithValue("@sp_name", sp.SpeciesName);
                    cmd.Parameters.AddWithValue("@sp_wt", sp.CatchWeightKg);
                    cmd.Parameters.AddWithValue("@seq", sp.Sequence);
                    cmd.Parameters.AddWithValue("@id", sp.ID.ToString());

                    cmd.CommandText = @"INSERT INTO EREventCatch (
                                            EREventID,
                                            SpeciesName,
                                            SpeciesWt,
                                            Sequence,                                            
                                            RowID )
                                            VALUES (?,?,?,?,?)";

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

        public bool Delete(Guid spID)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@id", OleDbType.Guid).Value = spID;
                    cmd.CommandText = "DELETE * FROM EREventCatch WHERE RowID = @id";
                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch(Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
                return success;
        
        }

        public bool Update(SpeciesCatch sp )
        {
            bool success = false;
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@p_id", sp.Parent.ID.ToString());
                    cmd.Parameters.AddWithValue("@sp_name", sp.SpeciesName);
                    cmd.Parameters.AddWithValue("@sp_wt", sp.CatchWeightKg);
                    cmd.Parameters.AddWithValue("@seq", sp.Sequence);
                    cmd.Parameters.AddWithValue("@id", sp.ID.ToString());

                    cmd.CommandText = @"UPDATE EREventCatch SET
                                            EREventID = @p_id,
                                            SpeciesName = @sp_name,
                                            SpeciesWt = @sp_wt,
                                            Sequence = @sp.sequence
                                        WHERE
                                            RowID = @id";

                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch(Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return success;
        }
    }
}
