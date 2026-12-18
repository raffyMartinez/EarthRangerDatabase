using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
using EarthRangerDatabase.Database;
using System.IO;

namespace EarthRangerDatabase.Entities
{
    public class ERUserRepository
    {
        public List<ERUser> ErUsers = new List<ERUser>();

        public ERUserRepository()
        {
            ErUsers = getUsers();
        }
        private bool AddNew(ERUser user)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    
                }
            }
                return success;
        }

        public static bool AddBulk()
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

                        File.WriteAllText(DatabaseUtilitites.CSV_file, ERUserViewModel.CSV);
                        cmd.CommandText = $@"INSERT INTO ERUsers SELECT * FROM [Text;FMT=Delimited;DATABASE={DatabaseUtilitites.Base_dir};HDR=yes].[temp.csv]";
                        cmd.ExecuteNonQuery();

                        transaction.Commit();
                        ERUserViewModel.ClearCSV();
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
        private List<ERUser>getUsers()
        {
            List<ERUser> thisList = new List<ERUser>();
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = "Select * from ERUsers";
                    OleDbDataReader dr = cmd.ExecuteReader();
                    while(dr.Read())
                    {
                        ERUser user = new ERUser
                        {
                            ID =  dr["UserID"].ToString(),
                            //first_name = dr["FirstName"].ToString(),
                            //last_name = dr["LastName"].ToString(),
                            Username = dr["UserName"].ToString(),
                            //role = dr["Role"].ToString(),
                            //email = dr["EMail"].ToString(),
                            //is_staff = (bool)dr["IsStaff"],
                            Is_active = (bool)dr["IsActive"],
                            //is_superuser = (bool)dr["IsSuperUser"],
                            Date_joined = (DateTime)dr["DateJoined"],
                            //accepted_eula= (bool)dr["AcceptedEULA"],
                            IsFisher = (bool)dr["IsFisher"],
                        };

                        if(dr["LastLogin"]==DBNull.Value)
                        {
                            user.Last_login = null;
                        }
                        else
                        {
                            user.Last_login = (DateTime)dr["LastLogin"];
                        }

                        if(dr["POId"]==DBNull.Value)
                        {
                            user.FisherOrg = null;
                        }
                        else
                        {
                            user.FisherOrg = Globals.FisherOrgViewModel.FisheOrgFromOrgID((int)dr["POId"]);
                        }

                        thisList.Add(user);
                    }
                }
            }
            return thisList;
        }

        internal bool Delete(object iD)
        {
            throw new NotImplementedException();
        }

        internal bool Update(ERUser eRUser)
        {
            throw new NotImplementedException();
        }
    }
}
