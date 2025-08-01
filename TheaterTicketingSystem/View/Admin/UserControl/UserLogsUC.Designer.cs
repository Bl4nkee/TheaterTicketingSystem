namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class UserLogsUC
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
            panelMain = new System.Windows.Forms.Panel();
            gridControlLogs = new DevExpress.XtraGrid.GridControl();
            gridViewLogs = new DevExpress.XtraGrid.Views.Grid.GridView();
            Timestamp = new DevExpress.XtraGrid.Columns.GridColumn();
            Action = new DevExpress.XtraGrid.Columns.GridColumn();
            Username = new DevExpress.XtraGrid.Columns.GridColumn();
            Description = new DevExpress.XtraGrid.Columns.GridColumn();
            panelTop = new System.Windows.Forms.Panel();
            labelControlUserLogs = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControlLogs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewLogs).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(gridControlLogs);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(999, 643);
            panelMain.TabIndex = 0;
            // 
            // gridControlLogs
            // 
            gridControlLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlLogs.Location = new System.Drawing.Point(0, 92);
            gridControlLogs.MainView = gridViewLogs;
            gridControlLogs.Name = "gridControlLogs";
            gridControlLogs.Size = new System.Drawing.Size(999, 551);
            gridControlLogs.TabIndex = 2;
            gridControlLogs.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewLogs });
            // 
            // gridViewLogs
            // 
            gridViewLogs.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { Timestamp, Action, Username, Description });
            gridViewLogs.GridControl = gridControlLogs;
            gridViewLogs.Name = "gridViewLogs";
            gridViewLogs.OptionsView.ShowGroupPanel = false;
            // 
            // Timestamp
            // 
            Timestamp.Caption = "Timestamp";
            Timestamp.DisplayFormat.FormatString = "MMM dd, yyyy hh:mm tt";
            Timestamp.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            Timestamp.FieldName = "Timestamp";
            Timestamp.Name = "Timestamp";
            Timestamp.Visible = true;
            Timestamp.VisibleIndex = 0;
            Timestamp.Width = 76;
            // 
            // Action
            // 
            Action.Caption = "Action";
            Action.FieldName = "Action";
            Action.Name = "Action";
            Action.Visible = true;
            Action.VisibleIndex = 1;
            Action.Width = 76;
            // 
            // Username
            // 
            Username.Caption = "Username";
            Username.FieldName = "Username";
            Username.Name = "Username";
            Username.Visible = true;
            Username.VisibleIndex = 2;
            Username.Width = 76;
            // 
            // Description
            // 
            Description.Caption = "Description";
            Description.Name = "Description";
            Description.Visible = true;
            Description.VisibleIndex = 3;
            Description.Width = 76;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(36, 36, 36);
            panelTop.Controls.Add(labelControlUserLogs);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(999, 92);
            panelTop.TabIndex = 0;
            // 
            // labelControlUserLogs
            // 
            labelControlUserLogs.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlUserLogs.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlUserLogs.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlUserLogs.Appearance.Options.UseFont = true;
            labelControlUserLogs.Appearance.Options.UseForeColor = true;
            labelControlUserLogs.Location = new System.Drawing.Point(431, 24);
            labelControlUserLogs.Name = "labelControlUserLogs";
            labelControlUserLogs.Size = new System.Drawing.Size(137, 45);
            labelControlUserLogs.TabIndex = 2;
            labelControlUserLogs.Text = "USER LOGS";
            // 
            // UserLogsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "UserLogsUC";
            Size = new System.Drawing.Size(999, 643);
            Load += UserLogsUC_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControlLogs).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewLogs).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlUserLogs;
        private DevExpress.XtraGrid.GridControl gridControlLogs;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewLogs;
        private DevExpress.XtraGrid.Columns.GridColumn Timestamp;
        private DevExpress.XtraGrid.Columns.GridColumn Action;
        private DevExpress.XtraGrid.Columns.GridColumn Username;
        private DevExpress.XtraGrid.Columns.GridColumn Description;
    }
}
