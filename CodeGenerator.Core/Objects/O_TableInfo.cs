using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGenerator.Core.Objects
{
    public class O_TableInfo
    {
        public string Name { get; set; }
        public List<O_ColumnInfo> Columns { get; set; }
    }
}
