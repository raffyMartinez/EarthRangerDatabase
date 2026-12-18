using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public enum FishingTripClass
    {
        ftcUndefined,
        ftcDepartureAndReturn,
        ftcDepartureOnly,
        ftcReturnOnly,
        ftcTripInfo,

    }
    public class FishingTrip
    {
        public override string ToString()
        {
            string dep_date="";
            string ta_date="";
            string ar_date="";
            if(TripInfo!=null)
            {
                dep_date = Departure.DepartureDate.HasValue ? ((DateTime)DepartureDate).ToString("MMM dd, yyyy HH:mm") : "No departure date";
                ta_date = Departure.TargetReturnDate.HasValue ? ((DateTime)TargetReturnDate).ToString("MMM dd, yyyy HH:mm") : "No target return date";
                ar_date = Return.ArrivalDate.HasValue ? ((DateTime)ActualReturnDate).ToString("MMM dd, yyyy HH:mm") : "No actual return date";
            }
            else if(Departure!=null && Return!=null)
            {
                dep_date = Departure.DepartureDate.HasValue? ((DateTime)DepartureDate).ToString("MMM dd, yyyy HH:mm"):"No departure date";
                ta_date = Departure.TargetReturnDate.HasValue? ((DateTime)TargetReturnDate).ToString("MMM dd, yyyy HH:mm"):"No target return date";
                ar_date = Return.ArrivalDate.HasValue? ((DateTime)ActualReturnDate).ToString("MMM dd, yyyy HH:mm"):"No actual return date";
            }
            else if(Departure!=null)
            {
                dep_date = Departure.DepartureDate.HasValue ? ((DateTime)DepartureDate).ToString("MMM dd, yyyy HH:mm") : "No departure date";
                ta_date = Departure.TargetReturnDate.HasValue ? ((DateTime)TargetReturnDate).ToString("MMM dd, yyyy HH:mm") : "No target return date";
            }
            else if(Return!=null)
            {
                dep_date = Departure.DepartureDate.HasValue ? ((DateTime)DepartureDate).ToString("MMM dd, yyyy HH:mm") : "No departure date";
                ta_date = Departure.TargetReturnDate.HasValue ? ((DateTime)TargetReturnDate).ToString("MMM dd, yyyy HH:mm") : "No target return date";
            }
            
            
            

            return $"{TripMnemonic} Departure:{dep_date} Target return:{ta_date} Actual return:{ar_date}";
        }

        public string TripMnemonic
        {
            get
            {
                string drt = "D R T";
                if (Departure != null && Return != null)
                {
                    drt = "D R _";
                }
                else if (Departure != null)
                {
                    drt = "D _ _";
                }
                else if (Return != null)
                {
                    drt = "_ R _";
                }
                else
                {
                    drt = "_ _ T";
                }
                return drt;
            }
        }
        public ER_monitoring_event Departure { get; set; }
        public ER_monitoring_event Return { get; set; }
        public ER_monitoring_event TripInfo { get; set; }

        public FishingTripClass FishingTripClass
        {
            get
            {
                FishingTripClass ftc = FishingTripClass.ftcUndefined;
                if (Departure != null && Return != null)
                {
                    ftc = FishingTripClass.ftcDepartureAndReturn;
                }
                else if (Departure != null)
                {
                    ftc = FishingTripClass.ftcDepartureOnly;
                }
                else if (Return != null)
                {
                    ftc = FishingTripClass.ftcReturnOnly;
                }
                else
                {
                    ftc = FishingTripClass.ftcTripInfo;
                }
                return ftc;
            }
        }

        public Guid? UserGUID
        {
            get
            {
                if (Departure != null)
                {
                    return Departure.UserID;
                }
                else if(TripInfo!=null)
                {
                    return TripInfo.UserID;
                }
                return null;
            }
        }

        public Guid? DepartureID
        {
            get
            {
                if(Departure !=null)
                {
                    return Departure.ID;
                }
                return null;
            }
        }
        public Guid? ReturnID
        {
            get
            {
                if (Return != null)
                {
                    return Return.ID;
                }
                return null;
            }
        }
        public Guid? TripInfoID
        {
            get
            {
                if (TripInfo != null)
                {
                    return TripInfo.ID;
                }
                return null;
            }
        }

        public DateTime? DepartureDate
        {
            get
            {
                if (Departure != null)
                {
                    return Departure.DepartureDate;
                }
                else
                {
                    return TripInfo.DepartureDate;
                }
            }
        }

        public DateTime? TargetReturnDate
        {
            get
            {
                if (Departure != null)
                {
                    return Departure.TargetReturnDate;
                }
                else
                {
                    return TripInfo.TargetReturnDate;
                }
            }
        }

        public DateTime? ActualReturnDate
        {
            get
            {
                if (Return != null)
                {
                    return Return.ArrivalDate;
                }
                else
                {
                    return TripInfo.ArrivalDate;
                }
            }
        }
        public bool DelayedSave { get; set; }

        public Guid ID { get; set; }

    }
}
