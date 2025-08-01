namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class SeatsUC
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
            gridControlSeats = new DevExpress.XtraGrid.GridControl();
            gridViewSeats = new DevExpress.XtraGrid.Views.Grid.GridView();
            HallName = new DevExpress.XtraGrid.Columns.GridColumn();
            SeatNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            IsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)gridControlSeats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSeats).BeginInit();
            SuspendLayout();
            // 
            // gridControlSeats
            // 
            gridControlSeats.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlSeats.Location = new System.Drawing.Point(0, 0);
            gridControlSeats.MainView = gridViewSeats;
            gridControlSeats.Name = "gridControlSeats";
            gridControlSeats.Size = new System.Drawing.Size(999, 551);
            gridControlSeats.TabIndex = 0;
            gridControlSeats.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewSeats });
            gridControlSeats.Click += gridControlSeats_Click;
            // 
            // gridViewSeats
            // 
            gridViewSeats.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { HallName, SeatNumber, IsActive });
            gridViewSeats.GridControl = gridControlSeats;
            gridViewSeats.Name = "gridViewSeats";
            gridViewSeats.OptionsView.ShowGroupPanel = false;
            // 
            // HallName
            // 
            HallName.AppearanceCell.Options.UseTextOptions = true;
            HallName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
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
            // SeatNumber
            // 
            SeatNumber.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            SeatNumber.AppearanceHeader.Options.UseFont = true;
            SeatNumber.Caption = "Seat Number";
            SeatNumber.FieldName = "SeatNumber";
            SeatNumber.Name = "SeatNumber";
            SeatNumber.OptionsColumn.AllowEdit = false;
            SeatNumber.OptionsColumn.AllowFocus = false;
            SeatNumber.Visible = true;
            SeatNumber.VisibleIndex = 1;
            SeatNumber.Width = 76;
            // 
            // IsActive
            // 
            IsActive.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            IsActive.AppearanceHeader.Options.UseFont = true;
            IsActive.Caption = "Active Status";
            IsActive.FieldName = "IsActive";
            IsActive.Name = "IsActive";
            IsActive.OptionsColumn.AllowEdit = false;
            IsActive.OptionsColumn.AllowFocus = false;
            IsActive.Visible = true;
            IsActive.VisibleIndex = 2;
            IsActive.Width = 76;
            // 
            // SeatsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(gridControlSeats);
            Name = "SeatsUC";
            Size = new System.Drawing.Size(999, 551);
            Load += SeatsUC_Load;
            ((System.ComponentModel.ISupportInitialize)gridControlSeats).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSeats).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControlSeats;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSeats;
        private DevExpress.XtraGrid.Columns.GridColumn HallName;
        private DevExpress.XtraGrid.Columns.GridColumn SeatNumber;
        private DevExpress.XtraGrid.Columns.GridColumn IsActive;
    }
}
