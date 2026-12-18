using EarthRangerDatabase.Database;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
namespace EarthRangerDatabase.Entities
{
    public class ER_monitoring_event_repository
    {

        public List<ER_monitoring_event> ER_monitoring_events { get; set; }


        public ER_monitoring_event_repository()
        {
            ER_monitoring_events = getEvents();
        }


        private List<ER_monitoring_event> getEvents()
        {
            List<ER_monitoring_event> this_list = new List<ER_monitoring_event>();
            try
            {
                using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
                {
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "Select * from EREvents";
                        con.Open();
                        try
                        {
                            var dataReader = cmd.ExecuteReader();
                            while (dataReader.Read())
                            {
                                ER_monitoring_event this_event = new ER_monitoring_event
                                {
                                    ID = (Guid)dataReader["ID"],
                                    Event_type = dataReader["Event_type"].ToString(),
                                    //LocationX = (double)dataReader["LocationX"],
                                    //LocationY = (double)dataReader["LocationY"],
                                    Priority_label = dataReader["Priority_label"].ToString(),
                                    Priority = (int)dataReader["Priority"],
                                    Time = (DateTime)dataReader["Time"],
                                    Updated_at = (DateTime)dataReader["Updated_at"],
                                    Created_at = (DateTime)dataReader["Created_at"],
                                    State = dataReader["State"].ToString(),
                                    ReporterUserName = dataReader["ReportedBy"].ToString(),
                                    UserID = (Guid)dataReader["UserID"]
                                    //SerialNumber = dataReader["Serial_no"] == DBNull.Value ? null : (int)dataReader["Serial_no"],
                                };
                                if (dataReader["LocationX"] == DBNull.Value || dataReader["LocationY"] == DBNull.Value)
                                {
                                    this_event.LocationX = null;
                                    this_event.LocationY = null;
                                }
                                else
                                {
                                    this_event.LocationX = (double)dataReader["LocationX"];
                                    this_event.LocationY = (double)dataReader["LocationY"];
                                }



                                if (dataReader["Serial_no"] == DBNull.Value)
                                {
                                    this_event.SerialNumber = null;
                                }
                                else
                                {
                                    this_event.SerialNumber = (int)dataReader["Serial_no"];
                                }

                                this_event.IsTestData = (bool)dataReader["IsTestData"];


                                if (this_event.Event_type == "patrol_info" || this_event.Event_type == "departure" || this_event.Event_type == "return_log-in")
                                {
                                    this_event.BoatName = dataReader["Boat_name"].ToString();
                                    this_event.Organization = dataReader["Organization"].ToString();
                                    
                                    if(dataReader["POID"]!=DBNull.Value)
                                    {
                                        this_event.FisherOrg = Globals.FisherOrgViewModel.FisheOrgFromOrgID((int)dataReader["POID"]);
                                    }

                                    this_event.NumberCrew = dataReader["Number_crew"] == DBNull.Value ? null : (int?)dataReader["Number_crew"];
                                    this_event.TargetLocationName = dataReader["Target_Location_Name"].ToString();
                                    this_event.TargetLocationX = dataReader["Target_location_coord_x"] == DBNull.Value ? null : (double?)dataReader["Target_location_coord_x"];
                                    this_event.TargetLocationY = dataReader["Target_location_coord_y"] == DBNull.Value ? null : (double?)dataReader["Target_location_coord_y"];
                                    this_event.HasCatch = (bool)dataReader["Catch_yn"];
                                    this_event.TotalCatchAllSpecies = dataReader["TotalCatchAllSpecies"] == DBNull.Value ? null : (double?)dataReader["TotalCatchAllSpecies"];

                                    if (dataReader["Departure_date"] != DBNull.Value)
                                    {
                                        this_event.DepartureDate = (DateTime)dataReader["Departure_date"];
                                    }

                                    if (dataReader["Actual_Arrival_Date"] != DBNull.Value)
                                    {
                                        this_event.ArrivalDate = (DateTime)dataReader["Actual_Arrival_Date"];
                                    }

                                    if (dataReader["Target_Return_Date"] != DBNull.Value)
                                    {
                                        this_event.TargetReturnDate = (DateTime)dataReader["Target_Return_Date"];
                                    }
                                    if (dataReader["SeaState"] != DBNull.Value)
                                    {
                                        this_event.SeaState = (int)dataReader["SeaState"];
                                    }
                                    //this_event.SpeciesCatch_View_Model = new SpeciesCatch_view_model(this_event);

                                }
                                else
                                {

                                    //this_event.ER_EventUpdate_ViewModel = new ER_EventUpdate_ViewModel(this_event);
                                    if (dataReader["TripInfoNumber"] == DBNull.Value)
                                    {
                                        this_event.TripInfoNumber = null;
                                    }
                                    else
                                    {
                                        this_event.TripInfoNumber = (int)dataReader["TripInfoNumber"];
                                    }

                                    this_event.Vessel_Behavior = dataReader["Vessel_Behavior"].ToString();
                                    this_event.Vessel_NameMarkings = dataReader["Vessel_NameMarkings"].ToString();
                                    this_event.Vessel_Flag = dataReader["Vessel_Flag"].ToString();
                                    this_event.IsGlobeStarlinkAvailable = dataReader["IsGlobeStarlinkAvailable"].ToString();

                                    if (dataReader["Distance_in_nm"] == DBNull.Value)
                                    {
                                        this_event.Distance_in_nm = null;
                                    }
                                    else
                                    {
                                        this_event.Distance_in_nm = (double)dataReader["Distance_in_nm"];
                                    }


                                    if (dataReader["Bearing_0_to_360_degrees"] == DBNull.Value)
                                    {
                                        this_event.Bearing_0_to_360_degrees = null;
                                    }
                                    else
                                    {
                                        this_event.Bearing_0_to_360_degrees = (int)dataReader["Bearing_0_to_360_degrees"];
                                    }

                                    if (dataReader["Volume"] == DBNull.Value)
                                    {
                                        this_event.Volume = null;
                                    }
                                    else
                                    {
                                        this_event.Volume = (int)dataReader["Volume"];
                                    }

                                    if (dataReader["Clarity"] == DBNull.Value)
                                    {
                                        this_event.Clarity = null;
                                    }
                                    else
                                    {
                                        this_event.Clarity = (int)dataReader["Clarity"];
                                    }

                                }
                                this_event.IsBarredFromFG = (bool)dataReader["IsBarredFromFG"];
                                this_event.Remarks = dataReader["Remarks"].ToString();
                                this_list.Add(this_event);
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

        public bool Add(ER_monitoring_event erm)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@event_time", oleDbType: OleDbType.Date).Value = erm.Time;
                    cmd.Parameters.AddWithValue("@event_type", erm.Event_type);
                    cmd.Parameters.AddWithValue("@locationX", erm.LocationX);
                    cmd.Parameters.AddWithValue("@locationY", erm.LocationY);
                    cmd.Parameters.AddWithValue("@state", erm.State);

                    if (erm.ReporterUserName == null)
                    {
                        cmd.Parameters.AddWithValue("@reportedBy", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@reportedBy", erm.ReporterUserName);
                    }

                    cmd.Parameters.AddWithValue("@priority", erm.Priority);
                    cmd.Parameters.Add("@prlabel", OleDbType.VarChar).Value = erm.Priority_label;
                    cmd.Parameters.Add("@updated_at", oleDbType: OleDbType.Date).Value = erm.Updated_at;
                    cmd.Parameters.Add("@created_at", oleDbType: OleDbType.Date).Value = erm.Created_at;
                    cmd.Parameters.AddWithValue("@serial_no", erm.SerialNumber);
                    cmd.Parameters.AddWithValue("@catch_yn", erm.HasCatch);

                    if (erm.ReporterCodeName != null)
                    {
                        cmd.Parameters.AddWithValue("@reporter_code_name", erm.ReporterCodeName);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@reporter_code_name", string.Empty);
                    }

                    if (erm.TripInfoNumber != null)
                    {
                        cmd.Parameters.AddWithValue("@trip_info_number", erm.TripInfoNumber);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@trip_info_number", DBNull.Value);
                    }

                    if (erm.BoatName == null)
                    {
                        cmd.Parameters.AddWithValue("@boat_name", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@boat_name", erm.BoatName);
                    }

                    if (erm.Organization == null)
                    {
                        cmd.Parameters.AddWithValue("@organization", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@organization", erm.Organization);
                    }
                    if(erm.FisherOrg==null)
                    {
                        cmd.Parameters.AddWithValue("@org_id", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@org_id", erm.FisherOrg.FisherOrgID);
                    }

                    if (erm.NumberCrew == null)
                    {
                        cmd.Parameters.AddWithValue("@number_crew", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@number_crew", erm.NumberCrew);
                    }

                    if (erm.DepartureDate == null)
                    {
                        cmd.Parameters.Add("@departure_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@departure_date", oleDbType: OleDbType.Date).Value = erm.DepartureDate;
                    }

                    if (erm.TargetLocationName == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_location_name", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_location_name", erm.TargetLocationName);
                    }

                    if (erm.TargetLocationX == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_locationX", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_locationX", erm.TargetLocationX);
                    }

                    if (erm.TargetLocationY == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_locationY", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_locationY", erm.TargetLocationY);
                    }

                    if (erm.TargetReturnDate == null)
                    {
                        cmd.Parameters.Add("@target_return_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@target_return_date", oleDbType: OleDbType.Date).Value = erm.TargetReturnDate;
                    }

                    if (erm.ArrivalDate == null)
                    {
                        cmd.Parameters.Add("@actual_arrival_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@actual_arrival_date", oleDbType: OleDbType.Date).Value = erm.ArrivalDate;
                    }

                    if (erm.TotalCatchAllSpecies == null)
                    {
                        cmd.Parameters.AddWithValue("@total_catch", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@total_catch", erm.TotalCatchAllSpecies);
                    }

                    if (erm.Remarks == null)
                    {
                        cmd.Parameters.AddWithValue("@remarks", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@remarks", erm.Remarks);
                    }

                    if (erm.Vessel_NameMarkings == null)
                    {
                        cmd.Parameters.AddWithValue("@ves_name_markings", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ves_name_markings", erm.Vessel_NameMarkings);
                    }

                    if (erm.Vessel_Flag == null)
                    {
                        cmd.Parameters.AddWithValue("@flag", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@flag", erm.Vessel_Flag);
                    }

                    if (erm.Vessel_Behavior == null)
                    {
                        cmd.Parameters.AddWithValue("@behavior", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@behavior", erm.Vessel_Behavior);
                    }

                    if (erm.Distance_in_nm == null)
                    {
                        cmd.Parameters.AddWithValue("@distance", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@distance", erm.Distance_in_nm);
                    }

                    if (erm.Bearing_0_to_360_degrees == null)
                    {
                        cmd.Parameters.AddWithValue("@bearing", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@bearing", erm.Bearing_0_to_360_degrees);
                    }

                    if (erm.Volume == null)
                    {
                        cmd.Parameters.AddWithValue("@volume", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@volume", erm.Volume);
                    }


                    if (erm.Clarity == null)
                    {
                        cmd.Parameters.AddWithValue("@clarity", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@clarity", erm.Clarity);
                    }

                    if (string.IsNullOrEmpty(erm.IsGlobeStarlinkAvailable))
                    {
                        cmd.Parameters.AddWithValue("@starlink", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@starlink", erm.IsGlobeStarlinkAvailable);
                    }

                    if (erm.SeaState==null)
                    {
                        cmd.Parameters.AddWithValue("@seastate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@seastate", erm.SeaState);
                    }
                    cmd.Parameters.Add("@userID", OleDbType.Guid).Value = erm.UserID;
                    cmd.Parameters.Add("@isBarred", OleDbType.Boolean).Value = erm.IsBarredFromFG;
                    cmd.Parameters.Add("@isTestData", OleDbType.Boolean).Value = erm.IsTestData;
                    cmd.Parameters.Add("@id", OleDbType.Guid).Value = erm.ID;

                    cmd.CommandText = @"INSERT INTO EREvents (
                                        [Time],
                                        Event_type,
                                        LocationX,
                                        LocationY,
                                        State,
                                        ReportedBy,
                                        Priority,
                                        Priority_label,
                                        Updated_at,
                                        Created_at,
                                        Serial_no,
                                        Catch_yn,
                                        ReporterCodeName,
                                        TripInfoNumber,
                                        Boat_name,
                                        Organization,
                                        POID,
                                        Number_crew,
                                        Departure_date,
                                        Target_location_name,
                                        Target_location_coord_x,
                                        Target_location_coord_y,
                                        Target_Return_Date,
                                        Actual_Arrival_Date,
                                        TotalCatchAllSpecies,
                                        Remarks,
                                        Vessel_NameMarkings,
                                        Vessel_Flag,
                                        Vessel_Behavior,
                                        Distance_in_nm,
                                        Bearing_0_to_360_degrees,
                                        Volume,
                                        Clarity,
                                        IsGlobeStarlinkAvailable,
                                        SeaState,
                                        IsBarredFromFG,
                                        IsTestData,
                                        ID )
                                        VALUES
                                        (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

                    con.Open();

                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (OleDbException dbex)
                    {
                        Logger.Log(dbex);
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return success;
        }

        public bool Delete(Guid eventId)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@id", OleDbType.Guid).Value = eventId;
                    cmd.CommandText = "DELETE * FROM EREvents WHERE ID=@id";
                    con.Open();
                    success = cmd.ExecuteNonQuery() > 0;
                }
            }
            return success;
        }


        public bool Update(ER_monitoring_event erm)
        {
            bool success = false;
            using (var con = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.Parameters.Add("@event_time", oleDbType: OleDbType.Date).Value = erm.Time;
                    cmd.Parameters.AddWithValue("@event_type", erm.Event_type);
                    cmd.Parameters.AddWithValue("@locationX", erm.LocationX);
                    cmd.Parameters.AddWithValue("@locationY", erm.LocationY);
                    cmd.Parameters.AddWithValue("@state", erm.State);

                    if (erm.ReporterUserName == null)
                    {
                        cmd.Parameters.AddWithValue("@reportedBy", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@reportedBy", erm.ReporterUserName);
                    }

                    cmd.Parameters.AddWithValue("@priority", erm.Priority);
                    cmd.Parameters.Add("@prlabel", OleDbType.VarChar).Value = erm.Priority_label;
                    cmd.Parameters.Add("@updated_at", oleDbType: OleDbType.Date).Value = erm.Updated_at;
                    cmd.Parameters.Add("@created_at", oleDbType: OleDbType.Date).Value = erm.Created_at;
                    cmd.Parameters.AddWithValue("@serial_no", erm.SerialNumber);
                    cmd.Parameters.AddWithValue("@catch_yn", erm.HasCatch);

                    if (erm.ReporterCodeName != null)
                    {
                        cmd.Parameters.AddWithValue("@reporter_code_name", erm.ReporterCodeName);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@reporter_code_name", string.Empty);
                    }

                    if (erm.TripInfoNumber != null)
                    {
                        cmd.Parameters.AddWithValue("@trip_info_number", erm.TripInfoNumber);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@trip_info_number", DBNull.Value);
                    }

                    if (erm.BoatName == null)
                    {
                        cmd.Parameters.AddWithValue("@boat_name", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@boat_name", erm.BoatName);
                    }

                    if (erm.Organization == null)
                    {
                        cmd.Parameters.AddWithValue("@organization", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@organization", erm.Organization);
                    }

                    if (erm.FisherOrg == null)
                    {
                        cmd.Parameters.AddWithValue("@org_id", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@org_id", erm.FisherOrg.FisherOrgID);
                    }

                    if (erm.NumberCrew == null)
                    {
                        cmd.Parameters.AddWithValue("@number_crew", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@number_crew", erm.NumberCrew);
                    }

                    if (erm.DepartureDate == null)
                    {
                        cmd.Parameters.Add("@departure_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@departure_date", oleDbType: OleDbType.Date).Value = erm.DepartureDate;
                    }

                    if (erm.TargetLocationName == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_location_name", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_location_name", erm.TargetLocationName);
                    }

                    if (erm.TargetLocationX == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_locationX", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_locationX", erm.TargetLocationX);
                    }

                    if (erm.TargetLocationY == null)
                    {
                        cmd.Parameters.AddWithValue("@ta_locationY", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ta_locationY", erm.TargetLocationY);
                    }

                    if (erm.TargetReturnDate == null)
                    {
                        cmd.Parameters.Add("@target_return_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@target_return_date", oleDbType: OleDbType.Date).Value = erm.TargetReturnDate;
                    }

                    if (erm.ArrivalDate == null)
                    {
                        cmd.Parameters.Add("@actual_arrival_date", oleDbType: OleDbType.Date).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@actual_arrival_date", oleDbType: OleDbType.Date).Value = erm.ArrivalDate;
                    }

                    if (erm.TotalCatchAllSpecies == null)
                    {
                        cmd.Parameters.AddWithValue("@total_catch", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@total_catch", erm.TotalCatchAllSpecies);
                    }

                    if (erm.Remarks == null)
                    {
                        cmd.Parameters.AddWithValue("@remarks", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@remarks", erm.Remarks);
                    }

                    if (erm.Vessel_NameMarkings == null)
                    {
                        cmd.Parameters.AddWithValue("@ves_name_markings", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ves_name_markings", erm.Vessel_NameMarkings);
                    }

                    if (erm.Vessel_Flag == null)
                    {
                        cmd.Parameters.AddWithValue("@flag", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@flag", erm.Vessel_Flag);
                    }

                    if (erm.Vessel_Behavior == null)
                    {
                        cmd.Parameters.AddWithValue("@behavior", string.Empty);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@behavior", erm.Vessel_Behavior);
                    }

                    if (erm.Distance_in_nm == null)
                    {
                        cmd.Parameters.AddWithValue("@distance", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@distance", erm.Distance_in_nm);
                    }

                    if (erm.Bearing_0_to_360_degrees == null)
                    {
                        cmd.Parameters.AddWithValue("@bearing", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@bearing", erm.Bearing_0_to_360_degrees);
                    }

                    if (erm.Volume == null)
                    {
                        cmd.Parameters.AddWithValue("@volume", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@volume", erm.Volume);
                    }


                    if (erm.Clarity == null)
                    {
                        cmd.Parameters.AddWithValue("@clarity", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@clarity", erm.Clarity);
                    }

                    if (string.IsNullOrEmpty(erm.IsGlobeStarlinkAvailable))
                    {
                        cmd.Parameters.AddWithValue("@starlink", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@starlink", erm.IsGlobeStarlinkAvailable);
                    }

                    if (erm.SeaState==null)
                    {
                        cmd.Parameters.AddWithValue("@seastate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@seastate", erm.SeaState);
                    }

                    //cmd.Parameters.AddWithValue("@id", $"{{{erm.ID.ToString().ToUpper()}}}");
                    //cmd.Parameters.AddWithValue("@id", $"{{{Guid.Parse(erm.ID.ToString())}}}");
                    cmd.Parameters.Add("@user_id", OleDbType.Guid).Value = erm.UserID;
                    cmd.Parameters.Add("@isBarred", OleDbType.Boolean).Value = erm.IsBarredFromFG;
                    cmd.Parameters.Add("@isTestData", OleDbType.Boolean).Value = erm.IsTestData;
                    cmd.Parameters.Add("@id", OleDbType.Guid).Value = erm.ID;

                    cmd.CommandText = @"UPDATE EREvents SET 
                                            [Time] = @event_time,
                                            Event_type = @event_type,
                                            LocationX = @locationX,
                                            LocationY = @locationY,
                                            State = @state,
                                            ReportedBy = @reportedBy,
                                            Priority = @priority,
                                            Priority_label = @prlabel,
                                            Updated_at = @updated_at,
                                            Created_at = @created_at,
                                            Serial_no = @serial_no,
                                            Catch_yn = @catch_yn,
                                            ReporterCodeName = @reporter_code_name,
                                            TripInfoNumber = @trip_info_number,
                                            Boat_name = @boat_name,
                                            Organization = @organization,
                                            POID = @org_id,
                                            Number_crew = @number_crew,
                                            Departure_date = @departure_date,
                                            Target_location_name = @ta_location_name,
                                            Target_location_coord_x = @ta_locationX,
                                            Target_location_coord_y = @ta_locationY,
                                            Target_Return_Date = @target_return_date,
                                            Actual_Arrival_Date = @actual_arrival_date,
                                            TotalCatchAllSpecies = @total_catch,
                                            Remarks = @remarks,
                                            Vessel_NameMarkings = @ves_name_markings,
                                            Vessel_Flag = @flag,
                                            Vessel_Behavior = @behavior,
                                            Distance_in_nm = @distance,
                                            Bearing_0_to_360_degrees = @bearing,
                                            Volume = @volume,
                                            Clarity = @clarity,
                                            IsGlobeStarlinkAvailable = @starlink,
                                            SeaState = @seastate,
                                            UserID = @user_id,
                                            IsBarredFromFG = @isBarred,
                                            IsTestData = @isTestData
                                         WHERE 
                                            ID = @id";

                    con.Open();

                    string commandText = Database.DatabaseUtilitites.GetCompleteCommandText(cmd);
                    try
                    {
                        success = cmd.ExecuteNonQuery() > 0;
                    }
                    catch (OleDbException dbex)
                    {
                        Logger.Log(dbex);
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(ex);
                    }
                }
            }
            return success;
        }
    }
}
