using System;
using System.Collections.Generic;
using System.Text;
using EarthRangerDatabase.Entities;
using System.Linq;

namespace EarthRangerDatabase.Database
{
    public static class AddEventToVM
    {
        public static bool AddEventResultToVM(List<Result> results, bool isNew = true)
        {
            List<Result> listToSerialize = new List<Result>();
            List<ER_monitoring_event> existingEvents = new List<ER_monitoring_event>();
            if (!isNew)
            {
                foreach (var result in results)
                {
                    var existingEvent = Database.Globals.ER_monitoring_event_VM.GetEventFromGUID(Guid.Parse(result.id));

                    if (existingEvent == null)
                    {
                        result.is_new = true;
                        listToSerialize.Add(result);
                    }
                    else// if (existingEvent != null)
                    {
                        TimeSpan ts = result.updated_at - existingEvent.Updated_at;
                        if (ts > new TimeSpan(0, 0, 2))
                        {
                            result.is_new = false;
                            listToSerialize.Add(result);
                            existingEvents.Add(existingEvent);
                        }
                    }

                }
            }
            else
            {
                listToSerialize.AddRange(results);
            }

            foreach (var item in listToSerialize)
            {
                try
                {
                    ER_monitoring_event eme = new ER_monitoring_event
                    {
                        ID = Guid.Parse(item.id),
                        //Event_type = item.event_type,
                        Priority = item.priority,
                        Priority_label = item.priority_label,
                        Time = item.time,
                        State = item.state,
                        Updated_at = item.updated_at,
                        FirstStatusUpdateDate = item.updated_at,
                        Created_at = item.created_at,
                        SerialNumber = item.serial_number,
                        DelayedSave = true,
                        Event_type = item.event_type,
                        //UserID = Guid.Parse(item.reported_by.id),
                        //ReporterUserName = item.reported_by.username
                    };

                    if (item.reported_by != null)
                    {
                        if (item.reported_by.user != null)
                        {
                            eme.UserID = Guid.Parse(item.reported_by.user.id);
                        }
                        else
                        {
                            eme.UserID = Guid.Parse(item.reported_by.id);
                        }

                        if (string.IsNullOrEmpty(item.reported_by.name))
                        {
                            eme.ReporterUserName = item.reported_by.username;
                        }
                        else
                        {
                            eme.ReporterUserName = item.reported_by.name;
                        }

                    }
                    //switch (item.event_type)
                    //{
                    //    case "patrol_info":
                    //    case "departure":
                    //    case "return_log-in":
                    //        eme.Event_type = "patrol_info";
                    //        break;
                    //    default:
                    //        eme.Event_type = item.event_type;
                    //        break;
                    //}

                    if (item.location != null)
                    {
                        eme.LocationX = item.location.longitude;
                        eme.LocationY = item.location.latitude;
                    }

                    if (isNew)
                    {
                        eme.isNew = true;
                    }
                    else
                    {
                        eme.isNew = item.is_new;
                    }

                    foreach (Update upd in item.updates)
                    {
                        ER_EventUpdate er_update = new ER_EventUpdate
                        {
                            Parent = eme,
                            UpdateTime = upd.time,
                            UpdateMessage = upd.message,
                            UpdateText = upd.text,
                            UpdateType = upd.type,
                            UpdateUser = upd.user.username,
                            ID = Guid.NewGuid()
                        };
                        eme.ER_EventUpdates.Add(er_update);
                    }

                    switch (item.event_type)
                    {

                        case "patrol_info":
                        case "departure":
                        case "return_log-in":
                            //case "return_log-in":
                            {
                                eme.BoatName = item.event_details.boat_name;
                                eme.Organization = item.event_details.organization;
                                eme.NumberCrew = item.event_details.Number_of_Crew;
                                eme.TargetLocationName = item.event_details.target_location;
                                eme.DepartureDate = item.event_details.departure_date;
                                eme.TargetReturnDate = item.event_details.target_return_date_log_in;
                                eme.ArrivalDate = item.event_details.actual_arrival_date_log_in;
                                eme.HasCatch = string.IsNullOrEmpty(item.event_details.catch_yn) ? false : item.event_details.catch_yn == "yes" ? true : false;
                                eme.TotalCatchAllSpecies = item.event_details.total_catch_all_species_combined_kg;
                                if (!string.IsNullOrEmpty(item.event_details.hangin))
                                {
                                    eme.SeaState = int.Parse(item.event_details.hangin);
                                }
                                if (item.event_details.Target_Location != null)
                                {
                                    eme.TargetLocationX = item.event_details.Target_Location.longitude;
                                    eme.TargetLocationY = item.event_details.Target_Location.latitude;
                                }

                                if(!string.IsNullOrEmpty(eme.Organization))
                                {
                                    eme.FisherOrg = Globals.FisherOrgViewModel.FisherOrgFromName(eme.Organization);
                                }

                                MakeSpeciesCatch(item.event_details.species_1, item.event_details.species_1_catch_kg, 1, eme);
                                MakeSpeciesCatch(item.event_details.species_2, item.event_details.species_2_catch_kg, 2, eme);
                                MakeSpeciesCatch(item.event_details.species_3, item.event_details.species_3_catch_kg, 3, eme);
                                MakeSpeciesCatch(item.event_details.species_4, item.event_details.species_4_catch_kg, 4, eme);
                                MakeSpeciesCatch(item.event_details.species_5, item.event_details.species_5_catch_kg, 5, eme);
                                MakeSpeciesCatch(item.event_details.species_6, item.event_details.species_6_catch_kg, 6, eme);

                                if (eme.SpeciesCatches == null)
                                {
                                    eme.SpeciesCatches = new List<SpeciesCatch>();
                                }

                            }
                            break;
                        case "clear":
                        case "safety_notice":
                        case "help":
                        case "harassment":
                        case "illegal_fishing":
                        case "radio_test":
                        case "vessel_of_interest":
                        case "others":
                            {
                                try
                                {
                                    eme.IsGlobeStarlinkAvailable = item.event_details.is_globestarlink_available;
                                    eme.Volume = item.event_details.volume;
                                    eme.Clarity = item.event_details.clarity;
                                    if (item.event_details.trip_info_number.HasValue && ((int)item.event_details.trip_info_number == item.event_details.trip_info_number))
                                    {
                                        eme.TripInfoNumber = (int)item.event_details.trip_info_number;
                                    }
                                    else
                                    {
                                        eme.TripInfoNumber = null;
                                    }
                                    eme.ReporterCodeName = item.event_details.Reporter_Codename;

                                    if (!string.IsNullOrEmpty(item.event_details.Vessel_Flag))
                                    {
                                        eme.Vessel_Flag = item.event_details.Vessel_Flag;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.flag))
                                    {
                                        eme.Vessel_Flag = item.event_details.flag;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.Vessel_Flag_if_other))
                                    {
                                        eme.Vessel_Flag = item.event_details.Vessel_Flag_if_other;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.flag_if_other))
                                    {
                                        eme.Vessel_Flag = item.event_details.flag_if_other;
                                    }
                                    else if(!string.IsNullOrEmpty(item.event_details.vessel_flag))
                                    {
                                        eme.Vessel_Flag = item.event_details.vessel_flag;
                                    }

                                    eme.IsBarredFromFG = item.event_details.napagbawalan_ba_ako_para_makapunta_sa_lugar_na_pangisdaan;
                                    //eme.Volume = item.event_details.
                                    eme.Distance_in_nm = item.event_details.distance_in_nm;
                                    eme.Bearing_0_to_360_degrees = item.event_details.Bearing_0_to_360_degrees;

                                    if (!string.IsNullOrEmpty(item.event_details.Vessel_Behavior))
                                    {
                                        eme.Vessel_Behavior = item.event_details.Vessel_Behavior;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.behavior))
                                    {
                                        eme.Vessel_Behavior = item.event_details.behavior;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.Vessel_behavior))
                                    {
                                        eme.Vessel_Behavior = item.event_details.Vessel_behavior;
                                    }

                                    if (!string.IsNullOrEmpty(item.event_details.Vessel_NameMarkings))
                                    {
                                        eme.Vessel_NameMarkings = item.event_details.Vessel_NameMarkings;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.vessel_nameidentity))
                                    {
                                        eme.Vessel_NameMarkings = item.event_details.vessel_nameidentity;
                                    }
                                    else if (!string.IsNullOrEmpty(item.event_details.vessel_name))
                                    {
                                        eme.Vessel_NameMarkings = item.event_details.vessel_name;
                                    }

                                }
                                catch (Exception ex)
                                {
                                    Logger.Log(ex);
                                }
                            }
                            break;

                    }


                    if (!string.IsNullOrEmpty(item.event_details.remarks))
                    {
                        eme.Remarks = item.event_details.remarks;
                    }
                    else if (!string.IsNullOrEmpty(item.event_details.additional_info))
                    {
                        eme.Remarks = item.event_details.additional_info;
                    }
                    else if (!string.IsNullOrEmpty(item.event_details.behavior_notes))
                    {
                        eme.Remarks = item.event_details.behavior_notes;
                    }
                    else if (!string.IsNullOrEmpty(item.event_details.vessel_behavior_notes))
                    {
                        eme.Remarks = item.event_details.vessel_behavior_notes;
                    }
                    else if (!string.IsNullOrEmpty(item.event_details.Additional_notes))
                    {
                        eme.Remarks = item.event_details.Additional_notes;
                    }


                    if (eme.isNew)
                    {
                        if (Globals.ER_monitoring_event_VM.AddRecordToRepo(eme))
                        {

                            if (eme.Event_type == "departure" || eme.Event_type == "return_log-in")
                            {
                                Globals.ER_monitoring_event_VM.DepartureAndReturnEvents.Add(eme);
                            }
                            else if (eme.Event_type == "patrol_info")
                            {
                                FishingTrip ft = new FishingTrip
                                {
                                    TripInfo = eme,
                                    DelayedSave = true,
                                    ID = Guid.NewGuid(),
                                    //UserGUID = eme.UserID
                                };
                                Globals.FishingTripViewModel.AddRecordToRepo(ft);
                            }

                        }

                        if (eme.SpeciesCatches.Count > 0)
                        {
                            if (eme.SpeciesCatch_View_Model == null)
                            {
                                eme.SpeciesCatch_View_Model = new SpeciesCatch_view_model(eme);
                            }
                            foreach (var sp in eme.SpeciesCatches)
                            {
                                //Globals.SpeciesCatch_VM.AddRecordToRepo(sp);

                                eme.SpeciesCatch_View_Model.AddRecordToRepo(sp);
                            }
                        }
                    }
                    else
                    {
                        if (Globals.ER_monitoring_event_VM.UpdateRecordInRepo(eme))
                        {
                            ER_monitoring_event ex_ev = existingEvents.FirstOrDefault(t => t.ID == eme.ID);

                            if (ex_ev.Event_type == "patrol_info")
                            {
                                if (ex_ev.SpeciesCatch_View_Model == null)
                                {
                                    ex_ev.SpeciesCatch_View_Model = new SpeciesCatch_view_model(ex_ev);
                                }
                                ex_ev.SpeciesCatch_View_Model.UpdateRecordsInRepo(eme.SpeciesCatches);
                            }

                            if (ex_ev.ER_EventUpdate_ViewModel == null)
                            {
                                ex_ev.ER_EventUpdate_ViewModel = new ER_EventUpdate_ViewModel(ex_ev);
                            }
                            if (ex_ev.ER_EventUpdates.Count < eme.ER_EventUpdates.Count)
                            {
                                if (eme.ER_EventUpdate_ViewModel == null)
                                {
                                    eme.ER_EventUpdate_ViewModel = new ER_EventUpdate_ViewModel(eme, forUpdate: true);
                                }
                                eme.ER_EventUpdate_ViewModel.UpdateRecordsInRepo(eme.ER_EventUpdates);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Logger.Log($"Error serializing result with ID {item.id}: {ex.Message}");
                    return false;
                }
            }
            return true;
        }
        private static bool MakeSpeciesCatch(string name, double? weight, int sequence, ER_monitoring_event eme)
        {
            SpeciesCatch sp = null;
            try
            {
                if (!string.IsNullOrEmpty(name))
                {
                    sp = new SpeciesCatch
                    {
                        SpeciesName = name,
                        CatchWeightKg = weight,
                        Sequence = sequence,
                        Parent = eme,
                        DelayedSave = true,
                        ID = Guid.NewGuid()
                    };
                }
                if (sp != null)
                {

                    if (eme.SpeciesCatches == null)
                    {
                        eme.SpeciesCatches = new List<SpeciesCatch>();
                    }
                    eme.SpeciesCatches.Add(sp);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Error creating SpeciesCatch for {eme.ID.ToString()}: {ex.Message}");
                return false;
            }
        }

    }
}
