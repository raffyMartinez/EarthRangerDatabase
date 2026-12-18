using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using EarthRangerDatabase.Database;
using System.IO;

namespace EarthRangerDatabase.Entities
{
    class ER_EventUpdateRepository
    {
        public List<ER_EventUpdate> ER_EventUpdates { get; set; }
        private bool _forUpdate = false;

        public ER_EventUpdateRepository()
        {
            //ER_EventUpdates = getEventUpdates();
        }
        
        public ER_EventUpdateRepository(ER_monitoring_event parent, bool forUpdate=false)
        {
            _forUpdate = forUpdate;
            ER_EventUpdates = getEventUpdates(parent);
            
        }

        public bool Add(ER_EventUpdate item)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@EventID", OleDbType.Guid).Value = item.Parent.ID;
                    cmd.Parameters.Add("@UpdateType", OleDbType.VarChar).Value = item.UpdateType;
                    cmd.Parameters.Add("@UpdateMessage", OleDbType.VarChar).Value = item.UpdateMessage;
                    cmd.Parameters.Add("@UpdateTime", OleDbType.Date).Value = item.UpdateTime;
                    cmd.Parameters.Add("@UserName", OleDbType.VarChar).Value = item.UpdateUser;
                    if (item.UpdateText == null)
                    {
                        cmd.Parameters.Add("@UpdateText", OleDbType.VarChar).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@UpdateText", OleDbType.VarChar).Value = item.UpdateText;
                    }
                    cmd.Parameters.Add("@RowID", OleDbType.Guid).Value = item.ID;

                    cmd.CommandText = @"INSERT INTO EREventUpdates 
                                        (
                                            EventID,
                                            UpdateType,
                                            UpdateMessage,
                                            UpdateTime,
                                            UserName,
                                            UpdateText,
                                            RowID
                                        )
                                        VALUES (?,?,?,?,?,?,?)";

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
        public bool Update(ER_EventUpdate item)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@EventID", OleDbType.Guid).Value = item.Parent.ID;
                    cmd.Parameters.Add("@UpdateType", OleDbType.VarChar).Value = item.UpdateType;
                    cmd.Parameters.Add("@UpdateMessage", OleDbType.VarChar).Value = item.UpdateMessage;
                    cmd.Parameters.Add("@UpdateTime", OleDbType.Date).Value = item.UpdateTime;
                    cmd.Parameters.Add("@UserName", OleDbType.VarChar).Value = item.UpdateUser;
                    cmd.Parameters.Add("@UpdateText", OleDbType.VarChar).Value = item.UpdateText;
                    cmd.Parameters.Add("@RowID", OleDbType.Guid).Value = Guid.NewGuid();

                    cmd.CommandText = @"UPDATE EREventUpdates SET
                                            EventID = @EventID,
                                            UpdateType = @UpdateType,
                                            UpdateMessage = @UpdateMessage,
                                            UpdateTime = @UpdateTime,
                                            UserName = @UserName,
                                            UpdateText = @UpdateText,
                                        WHERE
                                            RowID = @RowID";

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


        public bool Delete(Guid parentId)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@id",OleDbType.Guid).Value = parentId;
                    con.Open();
                    cmd.CommandText = "DELETE * FROM EREventUpdates WHERE RowID=@id";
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
        private List<ER_EventUpdate> getEventUpdates(ER_monitoring_event parent = null)
        {
            List<ER_EventUpdate> this_list = new List<ER_EventUpdate>();
            try
            {
                using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
                {
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "Select * from EREventUpdates";
                        if (parent != null)
                        {
                            cmd.Parameters.AddWithValue("@parentID", parent.ID.ToString());
                            cmd.CommandText = "Select * from EREventUpdates where EventID = @parentID";
                        }
                        con.Open();
                        try
                        {
                            var dataReader = cmd.ExecuteReader();
                            while (dataReader.Read())
                            {
                                ER_EventUpdate upd = new ER_EventUpdate
                                {
                                    UpdateMessage = dataReader["UpdateMessage"].ToString(),
                                    UpdateType = dataReader["UpdateType"].ToString(),
                                    UpdateTime = (DateTime)dataReader["UpdateTime"],
                                    UpdateText = dataReader["UpdateText"].ToString(),
                                    UpdateUser = dataReader["UserName"].ToString(),
                                    ID = Guid.Parse(dataReader["RowID"].ToString())
                                };
                                if (parent == null)
                                {
                                    upd.Parent = Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(dataReader["EventID"].ToString()));
                                    upd.Parent.ER_EventUpdates.Add(upd);
                                }
                                else
                                {
                                    upd.Parent = parent;
                                    if (!_forUpdate)
                                    {
                                        parent.ER_EventUpdates.Add(upd);
                                    }
                                }
                                this_list.Add(upd);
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
    }
}
