using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapWinGIS;
using EarthRangerDatabase.Entities;

namespace EarthRangerDatabase.Mapping
{
    public static class ShapefileFactory
    {
        public enum PatrolInfoDateToUse
        {
            useDepartureDate,
            useArrivalDate,
            useTargetReturnDate
        }
        public enum DateSpanToUse
        {
            useToday,
            useSinceYesterday,
            useSinceOneWeek,
            useSinceTwoWeeks,
            useOneMonth,
            useSpecificDay,
            useSpecificMonth
        }


        private static string _context;
        private static DateSpanToUse _dateSpanToUse;
        private static PatrolInfoDateToUse _patrolInfoDate;
        public static Shapefile WhoIsAtSeaToday()
        {
            _dateSpanToUse = DateSpanToUse.useToday;
            _patrolInfoDate = PatrolInfoDateToUse.useDepartureDate;
            return PatrolInfoPointsSF();
        }

        public static Shapefile MapEventPoints(string event_type, DateSpanToUse dateToUse)
        {
            return new Shapefile();
        }
        public static Shapefile WhoIsAtSeaSinceYesterday()
        {
            _dateSpanToUse = DateSpanToUse.useSinceYesterday;
            return PatrolInfoPointsSF();
        }
        public static Shapefile WhoIsAtSeaThisWeek()
        {
            _dateSpanToUse = DateSpanToUse.useSinceOneWeek;
            return PatrolInfoPointsSF();
        }

        public static List<int> Handles
        {
            get;
            private set;
        }
        private static Shapefile PatrolInfoPointsSF()
         {
            Database.Globals.ER_monitoring_event_VM.DateSpanToUse = _dateSpanToUse;
            Database.Globals.ER_monitoring_event_VM.DateToUse = _patrolInfoDate;

            var handles = new List<int>();
            var sf = new Shapefile();
            if (sf.CreateNewWithShapeID("", ShpfileType.SHP_POINT))
            {
                if (sf.StartEditingShapes())
                {
                    int f = sf.EditAddField("BoatName", FieldType.STRING_FIELD, 1, 1);
                    sf.Field[f].Alias = "Boat name";

                    f = sf.EditAddField("Org", FieldType.STRING_FIELD, 1, 1);
                    sf.Field[f].Alias = "Oraganization";

                    f = sf.EditAddField("NoCrew", FieldType.INTEGER_FIELD, 1, 1);
                    sf.Field[f].Alias = "Number of crew";

                    f = sf.EditAddField("TarName", FieldType.STRING_FIELD, 1, 1);
                    sf.Field[f].Alias = "Target location name";

                    f = sf.EditAddField("DateDep", FieldType.DATE_FIELD, 1, 1);
                    sf.Field[f].Alias = "Date departed";

                    f = sf.EditAddField("DateArrv", FieldType.DATE_FIELD, 1, 1);
                    sf.Field[f].Alias = "Date arrived";

                    f = sf.EditAddField("DateRet", FieldType.DATE_FIELD, 1, 1);
                    sf.Field[f].Alias = "Target return date";




                    sf.Key = "points of fishing ground grid";
                    sf.GeoProjection = Globals.GeoProjection;
                    sf.CollisionMode = tkCollisionMode.AllowCollisions;

                    var listOutAtSea = Database.Globals.ER_monitoring_event_VM.WhoIsAtSea();
                    foreach (var item in listOutAtSea)
                    {
                        var shp = new Shape();
                        if (shp.Create(ShpfileType.SHP_POINT))
                        {
                            //MapWinGIS.Point pt = new MapWinGIS.Point();
                            //pt.x = (double)item.TargetLocationX;
                            //pt.y = (double)item.TargetLocationY;
                            //shp.InsertPoint(pt, 0);
                            //sf.EditAddShape(shp);

                            if (shp.AddPoint((double)item.LocationX, (double)item.LocationY) >= 0)
                            {
                                var shpIndex = sf.EditAddShape(shp);
                                if (shpIndex >= 0)
                                {
                                    sf.EditCellValue(sf.FieldIndexByName["BoatName"], shpIndex, item.BoatName);
                                    sf.EditCellValue(sf.FieldIndexByName["Org"], shpIndex, item.Organization);
                                    sf.EditCellValue(sf.FieldIndexByName["NoCrew"], shpIndex, item.NumberCrew);
                                    sf.EditCellValue(sf.FieldIndexByName["TarName"], shpIndex, item.TargetLocationName);
                                    sf.EditCellValue(sf.FieldIndexByName["DateDep"], shpIndex, item.DepartureDate);
                                    sf.EditCellValue(sf.FieldIndexByName["DateArrv"], shpIndex, item.ArrivalDate);
                                    sf.EditCellValue(sf.FieldIndexByName["DateRet"], shpIndex, item.TargetReturnDate);
                                    handles.Add(shpIndex);
                                }
                            }
                        }
                    }
                }

            }

            sf.DefaultDrawingOptions.PointShape = tkPointShapeType.ptShapeCircle;
            sf.DefaultDrawingOptions.PointSize = 8;
            sf.DefaultDrawingOptions.FillColor = Globals.GetRandomColorUint();
            Handles = handles;
            return sf;
        }
    }
}
