using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using EarthRangerDatabase.Database;

namespace EarthRangerDatabase.Entities
{
    public class NamedExtentRepository
    {
        public List<NamedExtent> NamedExtents { get; private set; }
        public NamedExtentRepository()
        {
            NamedExtents = getNamedExtents();
        }

        public static int MaxRecordNumber()
        {
            int max_rec_no = 0;

            using (OleDbConnection conn = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                conn.Open();
                const string sql = "SELECT Max(ExtentID) AS max_id FROM NamedExtents";
                using (OleDbCommand getMax = new OleDbCommand(sql, conn))
                {
                    var r = getMax.ExecuteScalar();
                    if (r != DBNull.Value)
                    {
                        max_rec_no = (int)r;
                    }
                }
            }

            return max_rec_no;
        }
        public bool Add(NamedExtent ext)
        {
            bool success = false;
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@id", ext.NamedExtentID);
                    cmd.Parameters.AddWithValue("@name", ext.ExtentName);
                    cmd.Parameters.AddWithValue("@ymax", ext.Extents.yMax);
                    cmd.Parameters.AddWithValue("@ymin", ext.Extents.yMin);
                    cmd.Parameters.AddWithValue("@xmax", ext.Extents.xMax);
                    cmd.Parameters.AddWithValue("@xmin", ext.Extents.xMin);

                    cmd.CommandText = @"INSERT INTO NamedExtents
                                        (
                                            ExtentID,
                                            ExtentName,
                                            yMax,
                                            yMin,
                                            xMax,
                                            xMin
                                        )
                                        VALUES (?,?,?,?,?,?)";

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

        public bool Update(NamedExtent ext)
        {
            bool success = false;
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {

                    cmd.Parameters.AddWithValue("@name", ext.ExtentName);
                    cmd.Parameters.AddWithValue("@ymax", ext.Extents.yMax);
                    cmd.Parameters.AddWithValue("@ymin", ext.Extents.yMin);
                    cmd.Parameters.AddWithValue("@xmax", ext.Extents.xMax);
                    cmd.Parameters.AddWithValue("@xmin", ext.Extents.xMin);
                    cmd.Parameters.AddWithValue("@id", ext.NamedExtentID);

                    cmd.CommandText = @"UPDATE NamedExtents
                                        SET 
                                            ExtentName = @name,
                                            yMax = @ymax,
                                            yMin = @ymin,
                                            xMax = @xmax,
                                            xMin = @xmin
                                        WHERE
                                            ExtentID = @id";

                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        Database.Logger.Log(ex);
                    }
                }
            }
            return success;
        }

        public bool Delete(NamedExtent ext)
        {
            bool success = false;
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@id", ext.NamedExtentID);

                    cmd.CommandText = "DELETE * FROM NamedExtents WHERE ExtentID = @id";
                    con.Open();
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        Database.Logger.Log(ex);
                    }
                }
            }
            return success;
        }
        private List<NamedExtent> getNamedExtents()
        {
            List<NamedExtent> this_list = new List<NamedExtent>();
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "Select * from NamedExtents";
                    con.Open();
                    try
                    {
                        var rd = cmd.ExecuteReader();
                        while (rd.Read())
                        {
                            NamedExtent ext = new NamedExtent
                            {
                                NamedExtentID = (int)rd["ExtentID"],
                                ExtentName = rd["ExtentName"].ToString(),
                            };

                            ext.Extents = new MapWinGIS.Extents();
                            ext.Extents.SetBounds(
                                xMin: (double)rd["xMin"],
                                yMin: (double)rd["yMin"],
                                zMin: 0,
                                xMax: (double)rd["xMax"],
                                yMax: (double)rd["yMax"],
                                zMax: 0
                                );
                            ;
                            this_list.Add(ext);
                        }
                    }
                    catch (Exception ex)
                    {
                        Database.Logger.Log(ex);
                    }
                }
            }
            return this_list;
        }
    }
}
