using System;
using System.Collections.Generic;
using System.Text;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Windows.Data;
using System.Collections.Specialized;
using System.Web;
using System.Windows;
//using Newtonsoft.Json.Linq;


namespace EarthRangerDatabase.Database
{
    public class ZeroToBlankConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value == null)
                return "";

            if (int.TryParse(value.ToString(), out int number))
            {
                return number == 0
                    ? ""
                    : number.ToString();
            }

            return value.ToString();
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public static class DatabaseUtilitites
    {
        private static string jsonPropertiesFile = $@"{AppDomain.CurrentDomain.BaseDirectory}\jsonProperties.txt";
        public static string StringToUpperCase(string str)
        {
            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
            return textInfo.ToTitleCase(str);
        }

        public static void AppendUniqueProperties(string jsonString)
        {
            if (!File.Exists(jsonPropertiesFile))
            {
                File.Create(jsonPropertiesFile).Dispose();

            }

            // HashSet automatically ignores duplicate entries
            HashSet<string> uniqueProperties = new HashSet<string>();

            try
            {
                // 1. Parse the JSON string
                using (JsonDocument doc = JsonDocument.Parse(jsonString))
                {
                    // 2. Discover all property paths recursively
                    FindPropertiesRecursively(doc.RootElement, "", uniqueProperties);

                    // 3. Append the unique properties to the text file
                    using (StreamWriter writer = new StreamWriter(jsonPropertiesFile, append: true))
                    {
                        foreach (string propertyPath in uniqueProperties)
                        {
                            writer.WriteLine(propertyPath);
                        }
                    }

                    Console.WriteLine($"Successfully appended {uniqueProperties.Count} unique properties to {jsonPropertiesFile}");
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Invalid JSON string provided: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"File error: {ex.Message}");
            }
        }


        private static void FindPropertiesRecursively(JsonElement element, string currentPath, HashSet<string> uniqueProperties)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (JsonProperty property in element.EnumerateObject())
                    {
                        // Construct the dot-notation path (e.g., "address.city")
                        string nextPath = string.IsNullOrEmpty(currentPath)
                            ? property.Name
                            : $"{currentPath}.{property.Name}";

                        // Add the property path to our unique collection
                        uniqueProperties.Add(nextPath);

                        // Drill deeper into the property value in case it holds nested structures
                        FindPropertiesRecursively(property.Value, nextPath, uniqueProperties);
                    }
                    break;

                case JsonValueKind.Array:
                    foreach (JsonElement item in element.EnumerateArray())
                    {
                        // For arrays, we evaluate the items inside them to find nested object keys,
                        // keeping the path bound to the array name itself.
                        FindPropertiesRecursively(item, currentPath, uniqueProperties);
                    }
                    break;

                // Primitive values (Strings, Numbers, Booleans, Nulls) are leaf nodes, stop recursion.
                default:
                    break;
            }
        }


        static DatabaseUtilitites()
        {
            DatabaseFilePath = $@"{AppDomain.CurrentDomain.BaseDirectory}\Database\Fishright ER Events.mdb";
        }
        public static string DatabaseFilePath { get; set; }

        public static List<MDBColumnInfo> MDBColumnInfos { get; set; } = new List<MDBColumnInfo>();
        public static void GetMDBColumnInfo()
        {
            MDBColumnInfos.Clear();
            OleDbConnection con = new OleDbConnection(ConnectionString);
            DataSet tablesFromDB = new DataSet();

            DataTable schemaTbl;
            try
            {
                // Open the connection
                con.Open();
                object[] objArrRestrict = new object[] { null, null, null, "TABLE" };
                //object[] objArrRestrict = new object[] { null, null, "fishingVesel",null,null, "dbo_Vessel_unload" };

                // Get the table names from the database we're connected to
                schemaTbl = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, objArrRestrict);

                // Not sure if this is correct syntax...fix it if it isn't :)
                //String commandText = @"SELECT * FROM {0}";

                // Get each table name that we just found and get the schema for that table.
                int seq = 0;
                foreach (DataRow row in schemaTbl.Rows)
                {

                    DataTable dt = new DataTable();
                    //OleDbCommand command = new OleDbCommand(String.Format(commandText, row["TABLE_NAME"] as String), con);
                    if (!row["TABLE_NAME"].ToString().Contains("~"))
                    {
                        OleDbCommand command = new OleDbCommand($"Select * from {row["TABLE_NAME"]}", con);
                        dt.Load(command.ExecuteReader(CommandBehavior.SchemaOnly));
                        tablesFromDB.Tables.Add(dt);

                        foreach (DataColumn item in dt.Columns)
                        {
                            try
                            {
                                MDBColumnInfos.Add(new MDBColumnInfo { TableName = row.ItemArray[2].ToString(), ColumnName = item.ColumnName, TypeName = item.DataType.Name, Sequence = ++seq });
                            }
                            catch (Exception ex)
                            {
                                Logger.Log(ex);

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        public static string GetColumnNamesCSV(string tableName, List<string> excludeColumns = null)
        {
            string csv = "";
            using (var con = new OleDbConnection(ConnectionString))
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = $"Select * from {tableName}";
                    con.Open();
                    using (var reader = cmd.ExecuteReader(System.Data.CommandBehavior.SchemaOnly))
                    {
                        var table = reader.GetSchemaTable();
                        var nameCol = table.Columns["ColumnName"];
                        foreach (DataRow row in table.Rows)
                        {
                            string colName = row[nameCol].ToString();
                            if (excludeColumns == null || !excludeColumns.Contains(colName))
                            {
                                csv += $"{row[nameCol]},";
                            }

                        }
                    }
                }
            }
            return csv.Trim(',');
        }

        //public static string TransposeUrlToReadable(string url)
        //{
        //    if (string.IsNullOrWhiteSpace(url))
        //        return "Invalid URL";

        //    try
        //    {
        //        // 1. Decode the entire URL to convert symbols like %20, %3A, etc.
        //        string decodedUrl = Uri.UnescapeDataString(url);
        //        Uri uri = new Uri(decodedUrl);

        //        StringBuilder readableResult = new StringBuilder();

        //        // 2. Append the base URL path
        //        readableResult.AppendLine($"🌐 Base Path: {uri.GetLeftPart(UriPartial.Path)}");

        //        // 3. Parse and loop through query parameters

        //        NameValueCollection queryParameters = HttpUtility.ParseQueryString(uri.Query);

        //        if (queryParameters.Count > 0)
        //        {
        //            readableResult.AppendLine("📊 Parameters:");
        //            foreach (string key in queryParameters.AllKeys)
        //            {
        //                // Handle cases where a key might be null
        //                string displayKey = key ?? "[No Key]";
        //                readableResult.AppendLine($"  🔹 {displayKey} ➔ {queryParameters[key]}");
        //            }
        //        }
        //        else
        //        {
        //            readableResult.AppendLine("🔹 Parameters: None");
        //        }

        //        return readableResult.ToString();
        //    }
        //    catch (UriFormatException)
        //    {
        //        return "Error: The provided string is not a valid URL.";
        //    }
        //}

        public static string ReplaceStringsInJson(string json)
        {
            int l = (int)(json.Length * 1.5);
            StringBuilder sb = new StringBuilder(l);
            sb.Append(json);


            //var replacements = new Dictionary<string, string> {
            //{ "bearing_0-360_degrees", "Bearing_0_to_360_degrees" },
            //{ "additional_info", "remarks" },
            //{ "Additional_notes", "remarks" },
            //{ "behavior_notes", "remarks" },  
            //{ "vessel_behavior_notes", "remarks" },
            //{ "behavior", "Vessel_Behavior" },
            //{ "vessel_name", "Vessel_NameMarkings" },
            //{ "vessel_nameidentity", "Vessel_NameMarkings" },
            //{ "flag", "Vessel_Flag" },
            //{ "flag_if_other", "Vessel_Flag_if_other" },

            //};


            sb.Replace("bearing_0-360_degress", "Bearing_0_to_360_degrees");






            //foreach (var replacement in replacements)
            //{
            //    sb.Replace(replacement.Key, replacement.Value); //
            //}

            return sb.ToString().Trim();
        }

        public static string GetCompleteCommandText(OleDbCommand command)
        {
            string query = command.CommandText;
            foreach (OleDbParameter param in command.Parameters)
            {
                string valueStr = FormatParameterValue(param);

                // Find the first occurrence of '?' and replace it with the parameter value
                int index = query.IndexOf('?');
                if (index != -1)
                {
                    query = query.Remove(index, 1).Insert(index, valueStr);
                }
                else
                {
                    //index = query.IndexOf(param.ParameterName);
                    query = query.Replace(param.ParameterName, valueStr);
                }
            }
            return query;
        }

        private static string FormatParameterValue(OleDbParameter param)
        {
            if (param.Value == null || param.Value == DBNull.Value)
            {
                return "NULL";
            }

            // Wrap strings and dates in single quotes; numbers do not need quotes
            switch (param.OleDbType)
            {
                case OleDbType.Char:
                case OleDbType.VarChar:
                case OleDbType.LongVarChar:
                case OleDbType.WChar:
                case OleDbType.VarWChar:
                case OleDbType.LongVarWChar:
                case OleDbType.Date:
                case OleDbType.DBDate:
                case OleDbType.DBTimeStamp:
                    return $"'{param.Value.ToString().Replace("'", "''")}'";

                default:
                    return param.Value.ToString();
            }
        }

        public static void SetViewModelsOfERMonitoringEvent(Entities.ER_monitoring_event erme)
        {
            if ((erme.Event_type == "patrol_info" || erme.Event_type == "return_log-in") && erme.SpeciesCatch_View_Model == null)
            {
                erme.SpeciesCatch_View_Model = new Entities.SpeciesCatch_view_model(erme);
            }

            if (erme.ER_EventUpdate_ViewModel == null)
            {
                erme.ER_EventUpdate_ViewModel = new Entities.ER_EventUpdate_ViewModel(erme);
            }
        }

        public static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
            {
                return string.Empty;
            }

            // Check if the field contains characters that require enclosure
            bool mustQuote = field.Contains(',') ||
                             field.Contains('"') ||
                             field.Contains('\r') ||
                             field.Contains('\n');

            if (mustQuote)
            {
                // Escape existing double quotes by doubling them, then wrap in quotes
                string escaped = field.Replace("\"", "\"\"");
                return $"\"{escaped}\"";
            }

            return field;
        }
        public static string CSVFromObjectDataDictionary(Dictionary<string, string> values, string tableName, bool ensureDoubleHasDecimalPoint = false)
        {
            StringBuilder csv = new StringBuilder();
            //var columnList = MDBColumnInfos.Where(t => t.TableName == tableName).OrderBy(t => t.Sequence).ToList();
            foreach (var item in MDBColumnInfos.Where(t => t.TableName == tableName).OrderBy(t => t.Sequence))
            {
                try
                {
                    string s;
                    if (values.TryGetValue(item.ColumnName, out s))
                    {
                        switch (item.TypeName)
                        {
                            case "Int32":
                                csv.Append($"{s},");
                                break;
                            case "Double":
                                if (string.IsNullOrEmpty(s))
                                {
                                    csv.Append($"{s},");
                                }
                                else if (!s.Contains('.'))
                                {
                                    csv.Append($"{s}.0,");
                                }
                                else
                                {
                                    csv.Append($"{s},");
                                }
                                break;
                            case "String":
                            case "Guid":
                                csv.Append($"{EscapeCsvField(s)},");
                                //csv.Append($"\"{s}\",");
                                break;
                            case "DateTime":
                                csv.Append($"{s},");
                                break;
                            case "Boolean":
                                if (s == "True")
                                {
                                    csv.Append("1,");
                                }
                                else
                                {
                                    csv.Append("0,");
                                }
                                break;
                        }
                        //columns += $"{item.ColumnName},";
                    }
                    else

                    {
                        csv.Append($"{ string.Empty},");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log(ex);
                    return "";
                }
            }
            return csv.ToString().Trim(',');
            //return csv.ToString();
        }
        public static string CSV_file
        {
            get
            {
                return $@"{Base_dir}\temp.csv";
            }
        }

        public static string Base_dir
        {
            get
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        public static string ConnectionString
        {
            get
            {
                return $"Provider=Microsoft.JET.OLEDB.4.0;data source={DatabaseFilePath}";
            }
        }
    }
}
