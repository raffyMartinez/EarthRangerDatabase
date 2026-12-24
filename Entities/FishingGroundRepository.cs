using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;

namespace EarthRangerDatabase.Entities
{
    public class FishingGroundRepository
    {
        public List<FishingGround> FishingGrounds { get; private set; }
        public FishingGroundRepository()
        {
            FishingGrounds = getFishingGrounds();
        }

        public bool Add(FishingGround fg)
        {
            return true;
        }

        public bool Update(FishingGround fg)
        {
            return true;
        }

        public bool Delete(FishingGround fg)
        {
            return true;
        }
        private List<FishingGround> getFishingGrounds()
        {
            List<FishingGround> this_list = new List<FishingGround>();
            using (var con = new OleDbConnection(Database.DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT * from FishingGround ORDER BY FGName";
                    con.Open();
                    FishingGround fg = new FishingGround
                    {
                        FishingGroundID = 0,
                        FishingGroundName = "OTHER"
                    };
                    this_list.Add(fg);

                    try
                    {
                        var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            fg = new FishingGround
                            {
                                FishingGroundID = (int)reader["FGID"],
                                FishingGroundName = reader["FGName"].ToString()
                            };

                            if (reader["ptX"] != DBNull.Value && reader["ptY"] != DBNull.Value && (double)reader["ptX"]>0 && (double)reader["ptY"]>0)
                            {
                                fg.Coordinate = new Mapping.Coordinate((float)(double)reader["ptY"], (float)(double)reader["ptX"]);
                            }
                            this_list.Add(fg);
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
