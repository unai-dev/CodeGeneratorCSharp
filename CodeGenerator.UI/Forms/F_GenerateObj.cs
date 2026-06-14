using CodeGenerator.Core.cls;
using CodeGenerator.Core.Objects;
using CodeGenerator.Tools.vars;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CodeGenerator.UI.Forms
{
    public partial class F_GenerateObj : XtraForm
    {
        private List<O_TableInfo> oTables = new List<O_TableInfo>();
        public F_GenerateObj()
        {
            InitializeComponent();
        }

        private void F_GenerateObj_Load(object sender, EventArgs e)
        {
            layCodePreview.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            oTables = MDR.GetTables(STV.CN);


            cboTables.Properties.Items.Clear();

            foreach (O_TableInfo tbl in oTables)
            {
                cboTables.Properties.Items.Add(tbl.Name);
            }
        }

        private void btnGenerate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var selectedTable = cboTables.SelectedItem.ToString();
                var table = oTables.First(t => t.Name == selectedTable);
                var code = C_GenerateCode.GenerateEntityClass(table);

                var route = Path.Combine(STV.ROUTE, $"O_{STV.ConvertTableName(table.Name)}.cs");
                File.WriteAllText(route, code);

                XtraMessageBox.Show($"Codigo generado correctamente: {STV.ROUTE}");
                cboTables.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraMessageBox.Show("Formulario cerrado con exito");
            this.Close();
        }

        private void cboTables_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                var selectedTable = cboTables.SelectedItem.ToString();
                var table = oTables.First(t => t.Name == selectedTable);
                var code = C_GenerateCode.GenerateEntityClass(table);
                txtCodePreview.Text = code;

                foreach (var col in table.Columns)
                {
                    liColumns.Items.Add(col.Name);
                }


            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnCodePreview_Click(object sender, EventArgs e)
        {
            layShowPreview.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            layCodePreview.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        }
    }
}