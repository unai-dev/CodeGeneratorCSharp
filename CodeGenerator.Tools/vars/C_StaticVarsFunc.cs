using System.Configuration;

namespace CodeGenerator.Tools.vars
{
    public class STV
    {
        public static string CN = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
        public static string ROUTE = "C:\\Users\\unaid\\source\\repos\\CodeGeneratorC#\\CodeGenerator.Test\\Test_O";
        /// <summary>
        /// 
        /// </summary>
        /// <param name="aDataTypename"></param>
        /// <returns></returns>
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

                case "int":
                    return "int";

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

        /// <summary>
        /// Devuelve el nombre de la tabla eliminando el prefijo 'g_'.
        /// </summary>
        /// <remarks>Sustituye todas las apariciones de 'g_' en la cadena; la operación es sensible a
        /// mayúsculas y no valida null (se lanzará NullReferenceException si aTableName es null).</remarks>
        /// <param name="aTableName">Nombre de la tabla, que puede incluir el prefijo 'g_'.</param>
        /// <returns>Nombre de la tabla sin el prefijo 'g_'.</returns>
        public static string ConvertTableName(string aTableName)
        {
            return aTableName.Replace("g_", "");
        }
    }
}
