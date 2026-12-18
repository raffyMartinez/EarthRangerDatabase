using System;
using System.Collections.Generic;
using System.Text;
using System.Data.OleDb;
using System.Data;

namespace EarthRangerDatabase.Database
{ 
    public class MDBColumnInfo
    {
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string TypeName { get; set; }
        public int Sequence { get; set; }
        public override string ToString()
        {
            return $"{TableName} - {ColumnName} - {TypeName} - {Sequence}";
        }


        public static bool IsColumnMemo(string tableName, string columnName)
        {
            bool isMemo = false;
            using (OleDbConnection connection = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                connection.Open();

                // Pass restrictions: { Catalog, Schema, TableName, ColumnName }
                string[] restrictions = new string[] { null, null, tableName, columnName };
                DataTable schemaTable = connection.GetSchema("Columns", restrictions);

                if (schemaTable.Rows.Count > 0)
                {
                    DataRow columnRow = schemaTable.Rows[0];
                    int dataTypeId = Convert.ToInt32(columnRow["DATA_TYPE"]);

                    // Check against OleDbType.LongVarWChar (130) which represents MEMO
                    isMemo = dataTypeId == (int)OleDbType.LongVarWChar;
                }
            }
            return isMemo;
        }
        public static string GetFieldType(string tablename, string fieldName)
        {
            string fieldType = "";
            using (OleDbConnection conn = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {
                conn.Open();

                // Filter schema by table name to optimize performance
                object[] restrictions = new object[] { null, null, tablename, null };
                DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, restrictions);

                foreach (DataRow row in schemaTable.Rows)
                {
                    if (fieldName == row["COLUMN_NAME"].ToString())
                    {
                        // The DATA_TYPE column returns an integer matching the OleDbType enum
                        int dataTypeEnum = Convert.ToInt32(row["DATA_TYPE"]);
                        OleDbType dbType = (OleDbType)dataTypeEnum;

                        fieldType = dbType.ToString();
                    }
                }
            }
            return fieldType;
        }

        public static int GetFieldSize(string tablename, string fieldName)
        {
            int fieldSize;
            using (OleDbConnection conn = new OleDbConnection(DatabaseUtilitites.ConnectionString))
            {

                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"Select {fieldName} from {tablename}";
                    conn.Open();
                    cmd.Connection = conn;
                    var reader = cmd.ExecuteReader(CommandBehavior.SchemaOnly);
                    var schema = reader.GetSchemaTable();
                    fieldSize = Convert.ToInt32(schema.Rows[0]["ColumnSize"]);
                }
            }
            return fieldSize;
        }
    }
}
