using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EarthRangerDatabase.Entities
{
    public class ERUserUserFromServer
    {
        public string username { get; set; }
        public string email { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string role { get; set; }
        public bool is_staff { get; set; }
        public bool is_superuser { get; set; }
        public DateTime date_joined { get; set; }
        public string id { get; set; }
        public bool is_active { get; set; }
        public DateTime? last_login { get; set; }
        public bool accepted_eula { get; set; }
        public object pin { get; set; }
        public Subject subject { get; set; }

        public bool IsFisher { get; set; }
    }

    public class ERUsersRoot
    {
        public List<ERUserUserFromServer> data { get; set; }
        //public Status status { get; set; }
    }

    //public class Status
    //{
    //    public int code { get; set; }
    //    public string message { get; set; }
    //}

    public class Subject
    {
        public string id { get; set; }
    }
}
