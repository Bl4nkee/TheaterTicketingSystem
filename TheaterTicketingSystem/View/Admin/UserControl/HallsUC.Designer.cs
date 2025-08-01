namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class HallsUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gridControlHalls = new DevExpress.XtraGrid.GridControl();
            gridViewHalls = new DevExpress.XtraGrid.Views.Grid.GridView();
            HallName = new DevExpress.XtraGrid.Columns.GridColumn();
            Capacity = new DevExpress.XtraGrid.Columns.GridColumn();
            IsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)gridControlHalls).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHalls).BeginInit();
            SuspendLayout();
            // 
            // gridControlHalls
            // 
            gridControlHalls.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlHalls.Location = new System.Drawing.Point(0, 0);
            gridControlHalls.MainView = gridViewHalls;
            gridControlHalls.Name = "gridControlHalls";
            gridControlHalls.Size = new System.Drawing.Size(999, 551);
            gridControlHalls.TabIndex = 0;
            gridControlHalls.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewHalls });
            // 
            // gridViewHalls
            // 
            gridViewHalls.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { HallName, Capacity, IsActive });
            gridViewHalls.GridControl = gridControlHalls;
            gridViewHalls.Name = "gridViewHalls";
            gridViewHalls.OptionsView.ShowGroupPanel = false;
            // 
            // HallName
            // 
            HallName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            HallName.AppearanceHeader.Options.UseFont = true;
            HallName.Caption = "Hall Name";
            HallName.FieldName = "HallName";
            HallName.Name = "HallName";
            HallName.OptionsColumn.AllowEdit = false;
            HallName.OptionsColumn.AllowFocus = false;
            HallName.Visible = true;
            HallName.VisibleIndex = 0;
            HallName.Width = 76;
            // 
            // Capacity
            // 
            Capacity.AppearanceCell.Options.UseTextOptions = true;
            Capacity.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            Capacity.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Capacity.AppearanceHeader.Options.UseFont = true;
            Capacity.Caption = "Capacity";
            Capacity.FieldName = "Capacity";
            Capacity.Name = "Capacity";
            Capacity.OptionsColumn.AllowEdit = false;
            Capacity.OptionsColumn.AllowFocus = false;
            Capacity.Visible = true;
            Capacity.VisibleIndex = 1;
            Capacity.Width = 76;
            // 
            // IsActive
            // 
            IsActive.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            IsActive.AppearanceHeader.Options.UseFont = true;
            IsActive.Caption = "Is Active";
            IsActive.FieldName = "IsActive";
            IsActive.Name = "IsActive";
            IsActive.OptionsColumn.AllowEdit = false;
            IsActive.OptionsColumn.AllowFocus = false;
            IsActive.Visible = true;
            IsActive.VisibleIndex = 2;
            IsActive.Width = 76;
            // 
            // HallsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(gridControlHalls);
            Name = "HallsUC";
            Size = new System.Drawing.Size(999, 551);
            Load += HallsUC_Load;
            ((System.ComponentModel.ISupportInitialize)gridControlHalls).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHalls).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControlHalls;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewHalls;
        private DevExpress.XtraGrid.Columns.GridColumn HallName;
        private DevExpress.XtraGrid.Columns.GridColumn Capacity;
        private DevExpress.XtraGrid.Columns.GridColumn IsActive;
    }
}
