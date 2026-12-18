using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class UserProfile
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
        public DateTime last_login { get; set; }
        public bool accepted_eula { get; set; }
        public object pin { get; set; }
        public UserSubject subject { get; set; }
        public Permissions permissions { get; set; }
    }

    public class Permissions
    {
        public List<string> segmenttype { get; set; }
        public List<string> event_related_segments { get; set; }
        public List<string> refreshrecreateeventdetailview { get; set; }
        public List<string> eventsourceevent { get; set; }
        public List<string> eventclass { get; set; }
        public List<string> eventcategory { get; set; }
        public List<string> eventgeometry { get; set; }
        public List<string> patrolconfiguration { get; set; }
        public List<string> message { get; set; }
        public List<string> patroltype { get; set; }
        public List<string> analyzer_event { get; set; }
        public List<string> eventnotification { get; set; }
        public List<string> patrolsegmentasset { get; set; }
        public List<string> hidden { get; set; }
        public List<string> logistics { get; set; }
        public List<string> patrolformbuilderproxy { get; set; }
        public List<string> alertrule { get; set; }
        public List<string> eventrelatedsubject { get; set; }
        public List<string> eventnote { get; set; }
        public List<string> patrolconfigurationassetsubjectgroup { get; set; }
        public List<string> monitoring { get; set; }
        public List<string> eventsource { get; set; }
        public List<string> patrolsegmentmember { get; set; }
        public List<string> person { get; set; }
        public List<string> formbuilderproxy { get; set; }
        public List<string> eventdetails { get; set; }
        public List<string> eventphoto { get; set; }
        public List<string> communityinput { get; set; }
        public List<string> eventwebhookattribute { get; set; }
        public List<string> eventclassfactor { get; set; }
        public List<string> eventfilter { get; set; }
        public List<string> alertrulenotificationmethod { get; set; }
        public List<string> patrolconfigurationsubjectgroup { get; set; }
        public List<string> alertruleeventtype { get; set; }
        public List<string> vessel_of_interest { get; set; }
        public List<string> eventwebhook { get; set; }
        public List<string> membershiptype { get; set; }
        public List<string> @event { get; set; }
        public List<string> team { get; set; }
        public List<string> communityinputeventtype { get; set; }
        public List<string> teammembership { get; set; }
        public List<string> notificationmethod { get; set; }
        public List<string> eventrelationship { get; set; }
        public List<string> communityinputevent { get; set; }
        public List<string> event_for_eventsource { get; set; }
        public List<string> eventprovider { get; set; }
        public List<string> patrol { get; set; }
        public List<string> tsvectormodel { get; set; }
        public List<string> security { get; set; }
        public List<string> eventrelationshiptype { get; set; }
        public List<string> patroleventexclusion { get; set; }
        public List<string> eventattachment { get; set; }
        public List<string> eventwebhookeventtype { get; set; }
        public List<string> eventtype { get; set; }
        public List<string> eventfactor { get; set; }
        public List<string> community { get; set; }
        public List<string> eventrelatedsegments { get; set; }
        public List<string> eventfile { get; set; }
        public List<string> event_relationship { get; set; }
        public List<string> observation { get; set; }
    }

    public class UserProfileRoot
    {
        public UserProfile data { get; set; }
        public UserStatus status { get; set; }
    }

    public class UserStatus
    {
        public int code { get; set; }
        public string message { get; set; }
    }

    public class UserSubject
    {
        public string id { get; set; }
    }


}
