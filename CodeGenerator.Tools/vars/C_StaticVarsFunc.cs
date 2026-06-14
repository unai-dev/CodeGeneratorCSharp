using System.Configuration;

namespace CodeGenerator.Tools.vars
{
    public class STV
    {
        public static string CN = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
        public static string ROUTE = "C:\\Users\\unaid\\source\\repos\\CodeGeneratorC#\\CodeGenerator.Test\\Test_O";
        public static string ConvertType(string aDataTypename)
        {
            switch (aDataTypename.ToLower())
            {
                case "nvarchar":
                case "char":
                case "varchar":
                case "text":
                case "ntext":
                    return "string";

                case "decimal":
                case "numeric":
                case "money":
                    return "decimal";

                case "float":
                    return "double";

                case "bigint":
                    return "long";

                case "smallint":
                    return "short";

                case "real":
                    return "float";

                case "datetime":
                case "datetime2":
                case "smalldatetime":
                case "date":
                    return "DateTime";

                case "uniqueidentifier":
                    return "Guid";

                case "varbinary":
                case "binary":
                case "image":
                    return "byte[]";

                case "bit":
                    return "bool";

                default:
                    return "object";
            }


        }

        public static string ConvertTableName(string aTableName)
        {
            return aTableName.Replace("g_", "");
        }
    }
}
