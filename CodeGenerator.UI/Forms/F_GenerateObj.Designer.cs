namespace CodeGenerator.UI.Forms
{
    partial class F_GenerateObj
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_GenerateObj));
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnGenerate = new DevExpress.XtraBars.BarButtonItem();
            this.btnClose = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.rpgGeneral = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cboTables = new DevExpress.XtraEditors.ComboBoxEdit();
            this.liColumns = new DevExpress.XtraEditors.ListBoxControl();
            this.txtCodePreview = new DevExpress.XtraEditors.MemoEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layCodePreview = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layTables = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboTables.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodePreview.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layCodePreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layTables)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.btnGenerate,
            this.btnClose});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 3;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.Size = new System.Drawing.Size(1147, 150);
            // 
            // btnGenerate
            // 
            this.btnGenerate.Caption = "Generar";
            this.btnGenerate.Id = 1;
            this.btnGenerate.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnGenerate.ImageOptions.SvgImage")));
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnGenerate_ItemClick);
            // 
            // btnClose
            // 
            this.btnClose.Caption = "Cerrar";
            this.btnClose.Id = 2;
            this.btnClose.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnClose.ImageOptions.SvgImage")));
            this.btnClose.Name = "btnClose";
            this.btnClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnClose_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.rpgGeneral});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "General";
            // 
            // rpgGeneral
            // 
            this.rpgGeneral.ItemLinks.Add(this.btnGenerate);
            this.rpgGeneral.ItemLinks.Add(this.btnClose);
            this.rpgGeneral.Name = "rpgGeneral";
            this.rpgGeneral.Text = "General";
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.cboTables);
            this.layoutControl1.Controls.Add(this.liColumns);
            this.layoutControl1.Controls.Add(this.txtCodePreview);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 150);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1147, 530);
            this.layoutControl1.TabIndex = 1;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // cboTables
            // 
            this.cboTables.Location = new System.Drawing.Point(57, 12);
            this.cboTables.MenuManager = this.ribbonControl1;
            this.cboTables.MinimumSize = new System.Drawing.Size(300, 0);
            this.cboTables.Name = "cboTables";
            this.cboTables.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboTables.Size = new System.Drawing.Size(360, 20);
            this.cboTables.StyleController = this.layoutControl1;
            this.cboTables.TabIndex = 6;
            this.cboTables.SelectedValueChanged += new System.EventHandler(this.cboTables_SelectedValueChanged);
            // 
            // liColumns
            // 
            this.liColumns.Location = new System.Drawing.Point(687, 36);
            this.liColumns.MinimumSize = new System.Drawing.Size(300, 0);
            this.liColumns.Name = "liColumns";
            this.liColumns.Size = new System.Drawing.Size(300, 347);
            this.liColumns.StyleController = this.layoutControl1;
            this.liColumns.TabIndex = 5;
            // 
            // txtCodePreview
            // 
            this.txtCodePreview.Location = new System.Drawing.Point(57, 36);
            this.txtCodePreview.MenuManager = this.ribbonControl1;
            this.txtCodePreview.Name = "txtCodePreview";
            this.txtCodePreview.Properties.Appearance.BackColor = System.Drawing.Color.SteelBlue;
            this.txtCodePreview.Properties.Appearance.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodePreview.Properties.Appearance.Options.UseBackColor = true;
            this.txtCodePreview.Properties.Appearance.Options.UseFont = true;
            this.txtCodePreview.Size = new System.Drawing.Size(626, 347);
            this.txtCodePreview.StyleController = this.layoutControl1;
            this.txtCodePreview.TabIndex = 4;
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layCodePreview,
            this.layoutControlItem2,
            this.emptySpaceItem1,
            this.emptySpaceItem3,
            this.emptySpaceItem2,
            this.layTables,
            this.emptySpaceItem4});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(1147, 530);
            this.Root.TextVisible = false;
            // 
            // layCodePreview
            // 
            this.layCodePreview.Control = this.txtCodePreview;
            this.layCodePreview.Location = new System.Drawing.Point(0, 24);
            this.layCodePreview.Name = "layCodePreview";
            this.layCodePreview.Size = new System.Drawing.Size(675, 351);
            this.layCodePreview.Text = "Codigo";
            this.layCodePreview.TextSize = new System.Drawing.Size(33, 13);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.liColumns;
            this.layoutControlItem2.Location = new System.Drawing.Point(675, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(304, 351);
            this.layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.Location = new System.Drawing.Point(979, 24);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(148, 351);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.Location = new System.Drawing.Point(675, 375);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(452, 135);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 375);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(675, 135);
            // 
            // layTables
            // 
            this.layTables.Control = this.cboTables;
            this.layTables.Location = new System.Drawing.Point(0, 0);
            this.layTables.Name = "layTables";
            this.layTables.Size = new System.Drawing.Size(409, 24);
            this.layTables.Text = "Tablas";
            this.layTables.TextSize = new System.Drawing.Size(33, 13);
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.Location = new System.Drawing.Point(409, 0);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(718, 24);
            // 
            // F_GenerateObj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 680);
            this.Controls.Add(this.layoutControl1);
            this.Controls.Add(this.ribbonControl1);
            this.Name = "F_GenerateObj";
            this.Text = "F_GenerateObj";
            this.Load += new System.EventHandler(this.F_GenerateObj_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cboTables.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodePreview.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layCodePreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layTables)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGeneral;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.ListBoxControl liColumns;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraBars.BarButtonItem btnGenerate;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraEditors.MemoEdit txtCodePreview;
        private DevExpress.XtraLayout.LayoutControlItem layCodePreview;
        private DevExpress.XtraEditors.ComboBoxEdit cboTables;
        private DevExpress.XtraLayout.LayoutControlItem layTables;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
    }
}