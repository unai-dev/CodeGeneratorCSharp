using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGenerator.Core.cls
{
    public static class C_Template
    {
        public static readonly string Template =
            @"
            
#region O_{EntityName}---------------------------------------------------------------------------------------
    public class O_{EntityName} 
    {
        #region Propiedades------------------------------------------------------------------------------
            {Properties}
        #endregion
    }
            
    #endregion
";
    }
}
