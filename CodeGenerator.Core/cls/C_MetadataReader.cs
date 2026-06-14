using CodeGenerator.Core.Objects;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGenerator.Core.cls
{
    public static class MDR
    {
        #region GetTables---------------------------------------------------------------------------
        public static List<O_TableInfo> GetTables(string aConnectionString)
        {
            List<O_TableInfo> oTables = new List<O_TableInfo>();

            using (SqlConnection cn = new SqlConnection(aConnectionString))
            {
                cn.Open();

                SqlCommand cmdTables = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME", cn);

                using (SqlDataReader rd = cmdTables.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        oTables.Add(new O_TableInfo
                        {
                            Name = rd["TABLE_NAME"].ToString()
                        });
                    }
                }

                foreach (O_TableInfo tbl in oTables)
                {
                    tbl.Columns = GetColumns(cn, tbl.Name);
                }
                cn.Close();
            }

            return oTables;
        }
        #endregion

        #region GetColumns------------------------------------------------------------------------------------------
        private static List<O_ColumnInfo> GetColumns(SqlConnection aCn, string aTableName)
        {
            List<O_ColumnInfo> oColumns = new List<O_ColumnInfo>();

            string querySql =
                @"SELECT
                c.COLUMN_NAME,
                c.DATA_TYPE,
                c.IS_NULLABLE,
                CASE WHEN k.COLUMN_NAME IS NOT NULL THEN 1 ELSE 0 END AS IsPK
            FROM INFORMATION_SCHEMA.COLUMNS c
            LEFT JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE k
                ON c.TABLE_NAME = k.TABLE_NAME
                AND c.TABLE_SCHEMA = k.TABLE_SCHEMA
                AND c.COLUMN_NAME = k.COLUMN_NAME
            WHERE c.TABLE_NAME = @table
              AND c.TABLE_SCHEMA = 'dbo'
            ORDER BY c.ORDINAL_POSITION;
            ";

            using (SqlCommand cmd = new SqlCommand(querySql, aCn))
            {
                cmd.Parameters.AddWithValue("@table", aTableName);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        oColumns.Add(new O_ColumnInfo
                        {
                            Name = rd["COLUMN_NAME"].ToString(),
                            DataType = rd["DATA_TYPE"].ToString(),
                        });
                    }
                }


            }

            return oColumns;
        }
        #endregion
    }
}