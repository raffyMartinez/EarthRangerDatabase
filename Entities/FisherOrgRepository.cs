using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using EarthRangerDatabase.Database;

namespace EarthRangerDatabase.Entities
{
    public class FisherOrgRepository
    {
        public List<FisherOrg> FisherOrgs{ get; private set; }


        public FisherOrgRepository()
        {
            FisherOrgs = getFisherOrgs();
        }
        public bool Add(FisherOrg org)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@name", org.FisherOrgName);
                    cmd.Parameters.AddWithValue("@abbrev", org.FisherOrgAbbrev);
                    cmd.Parameters.AddWithValue("@other_name", org.FisherOrgOtherName);
                    cmd.Parameters.AddWithValue("@location", org.FisherOrgLocation);
                    cmd.Parameters.AddWithValue("@id", org.FisherOrgID);

                    cmd.CommandText = "INSERT INTO POs (POName,POAbbrev,POOtherName,Location,POID) VALUES (?,?,?,?,?)";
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
        public bool Update(FisherOrg org)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.AddWithValue("@name", org.FisherOrgName);
                    cmd.Parameters.AddWithValue("@abbrev", org.FisherOrgAbbrev);
                    cmd.Parameters.AddWithValue("@other_name", org.FisherOrgOtherName);
                    cmd.Parameters.AddWithValue("@location", org.FisherOrgLocation);
                    cmd.Parameters.AddWithValue("@id", org.FisherOrgID);

                    cmd.CommandText = @"UPDATE POs SET 
                                            POName=@name, 
                                            POAbbrev=@abbrev, 
                                            POOtherName=@other_name,     
                                            Location=@location 
                                        WHERE POID=@id";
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
                    cmd.CommandText = "DELETE * from POs WHERE POID=@id";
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
        private List<FisherOrg> getFisherOrgs()
        {
            List<FisherOrg> orgs = new List<FisherOrg>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = "Select * from POs";
                    try
                    {
                        FisherOrg unknown_other_org = new FisherOrg
                        {
                            FisherOrgID = 0,
                            FisherOrgName = "OTHER"
                        };
                        orgs.Add(unknown_other_org);

                        var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            FisherOrg org = new FisherOrg
                            {
                                FisherOrgID = (int)reader["POID"],
                                FisherOrgName = reader["POName"].ToString(),
                                FisherOrgLocation = reader["Location"].ToString(),
                                FisherOrgAbbrev = reader["POAbbrev"].ToString(),
                                FisherOrgOtherName = reader["POOtherName"].ToString()
                            };
                            orgs.Add(org);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return orgs;
        }
    }
}
