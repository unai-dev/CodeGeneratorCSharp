using CodeGenerator.Core.Objects;
using CodeGenerator.Tools.vars;
using System.Text;

namespace CodeGenerator.Core.cls
{
    public static class C_GenerateCode
    {
        #region GenerateEntityClass------------------------------------------------------------------------------

        public static string GenerateEntityClass(O_TableInfo aTable)
        {
            var template = C_Template.Template;

            template = template.Replace("{EntityName}", STV.ConvertTableName(aTable.Name));
            template = template.Replace("{Properties}", GenerateProperties(aTable));

            return template;
        }

        #endregion

        #region GenerateProperties---------------------------------------------------------------------------------

        private static string GenerateProperties(O_TableInfo aTable)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var prop in aTable.Columns)
            {
                sb.AppendLine("public " + STV.ConvertType(prop.DataType) + $" {prop.Name}" + " {get; set;}");
            }

            return sb.ToString();
        }
        #endregion

    }
}
