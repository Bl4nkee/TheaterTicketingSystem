namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class ManageShowtimeUC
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions3 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageShowtimeUC));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject9 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject10 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject11 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject12 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions4 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject13 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject14 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject15 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject16 = new DevExpress.Utils.SerializableAppearanceObject();
            panelMain = new System.Windows.Forms.Panel();
            gridControlManageShowtimes = new DevExpress.XtraGrid.GridControl();
            gridViewManageShowtimes = new DevExpress.XtraGrid.Views.Grid.GridView();
            MovieTitle = new DevExpress.XtraGrid.Columns.GridColumn();
            HallName = new DevExpress.XtraGrid.Columns.GridColumn();
            ShowtimeDate = new DevExpress.XtraGrid.Columns.GridColumn();
            StartTime = new DevExpress.XtraGrid.Columns.GridColumn();
            Price = new DevExpress.XtraGrid.Columns.GridColumn();
            Actions = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemButtonEditActions = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            panelTop = new System.Windows.Forms.Panel();
            simpleButtonAddShowtime = new DevExpress.XtraEditors.SimpleButton();
            labelControlManageShowtimes = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControlManageShowtimes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageShowtimes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            panelMain.Controls.Add(gridControlManageShowtimes);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(1029, 673);
            panelMain.TabIndex = 0;
            // 
            // gridControlManageShowtimes
            // 
            gridControlManageShowtimes.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlManageShowtimes.Location = new System.Drawing.Point(0, 92);
            gridControlManageShowtimes.MainView = gridViewManageShowtimes;
            gridControlManageShowtimes.Name = "gridControlManageShowtimes";
            gridControlManageShowtimes.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemButtonEditActions });
            gridControlManageShowtimes.Size = new System.Drawing.Size(1029, 581);
            gridControlManageShowtimes.TabIndex = 1;
            gridControlManageShowtimes.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewManageShowtimes });
            // 
            // gridViewManageShowtimes
            // 
            gridViewManageShowtimes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { MovieTitle, HallName, ShowtimeDate, StartTime, Price, Actions });
            gridViewManageShowtimes.GridControl = gridControlManageShowtimes;
            gridViewManageShowtimes.Name = "gridViewManageShowtimes";
            gridViewManageShowtimes.OptionsView.ShowGroupPanel = false;
            // 
            // MovieTitle
            // 
            MovieTitle.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            MovieTitle.AppearanceHeader.Options.UseFont = true;
            MovieTitle.Caption = "Movie Title";
            MovieTitle.FieldName = "MovieTitle";
            MovieTitle.Name = "MovieTitle";
            MovieTitle.OptionsColumn.AllowEdit = false;
            MovieTitle.OptionsColumn.AllowFocus = false;
            MovieTitle.Visible = true;
            MovieTitle.VisibleIndex = 0;
            MovieTitle.Width = 166;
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
            HallName.VisibleIndex = 1;
            HallName.Width = 166;
            // 
            // ShowtimeDate
            // 
            ShowtimeDate.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            ShowtimeDate.AppearanceHeader.Options.UseFont = true;
            ShowtimeDate.Caption = "Showtime Date";
            ShowtimeDate.DisplayFormat.FormatString = "MMMM d, yyyy";
            ShowtimeDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            ShowtimeDate.FieldName = "ShowtimeDate";
            ShowtimeDate.Name = "ShowtimeDate";
            ShowtimeDate.OptionsColumn.AllowEdit = false;
            ShowtimeDate.OptionsColumn.AllowFocus = false;
            ShowtimeDate.Visible = true;
            ShowtimeDate.VisibleIndex = 2;
            ShowtimeDate.Width = 166;
            // 
            // StartTime
            // 
            StartTime.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            StartTime.AppearanceHeader.Options.UseFont = true;
            StartTime.Caption = "Start Time";
            StartTime.DisplayFormat.FormatString = "h:mm tt";
            StartTime.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            StartTime.FieldName = "FormattedStartTime";
            StartTime.Name = "StartTime";
            StartTime.OptionsColumn.AllowEdit = false;
            StartTime.OptionsColumn.AllowFocus = false;
            StartTime.Visible = true;
            StartTime.VisibleIndex = 3;
            StartTime.Width = 166;
            // 
            // Price
            // 
            Price.AppearanceCell.Options.UseTextOptions = true;
            Price.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            Price.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Price.AppearanceHeader.Options.UseFont = true;
            Price.Caption = "Price";
            Price.FieldName = "Price";
            Price.Name = "Price";
            Price.OptionsColumn.AllowEdit = false;
            Price.OptionsColumn.AllowFocus = false;
            Price.Visible = true;
            Price.VisibleIndex = 4;
            Price.Width = 222;
            // 
            // Actions
            // 
            Actions.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Actions.AppearanceHeader.Options.UseFont = true;
            Actions.Caption = "Actions";
            Actions.ColumnEdit = repositoryItemButtonEditActions;
            Actions.Name = "Actions";
            Actions.Visible = true;
            Actions.VisibleIndex = 5;
            Actions.Width = 115;
            // 
            // repositoryItemButtonEditActions
            // 
            repositoryItemButtonEditActions.AutoHeight = false;
            editorButtonImageOptions3.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("editorButtonImageOptions3.SvgImage");
            editorButtonImageOptions3.SvgImageSize = new System.Drawing.Size(16, 16);
            editorButtonImageOptions4.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("editorButtonImageOptions4.SvgImage");
            editorButtonImageOptions4.SvgImageSize = new System.Drawing.Size(16, 16);
            repositoryItemButtonEditActions.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions3, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject9, serializableAppearanceObject10, serializableAppearanceObject11, serializableAppearanceObject12, "", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions4, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject13, serializableAppearanceObject14, serializableAppearanceObject15, serializableAppearanceObject16, "", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repositoryItemButtonEditActions.Name = "repositoryItemButtonEditActions";
            repositoryItemButtonEditActions.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(37, 37, 37);
            panelTop.Controls.Add(simpleButtonAddShowtime);
            panelTop.Controls.Add(labelControlManageShowtimes);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(1029, 92);
            panelTop.TabIndex = 0;
            // 
            // simpleButtonAddShowtime
            // 
            simpleButtonAddShowtime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            simpleButtonAddShowtime.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            simpleButtonAddShowtime.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonAddShowtime.Appearance.Options.UseBackColor = true;
            simpleButtonAddShowtime.Appearance.Options.UseFont = true;
            simpleButtonAddShowtime.Location = new System.Drawing.Point(822, 30);
            simpleButtonAddShowtime.Name = "simpleButtonAddShowtime";
            simpleButtonAddShowtime.Size = new System.Drawing.Size(135, 32);
            simpleButtonAddShowtime.TabIndex = 2;
            simpleButtonAddShowtime.Text = "ADD SHOWTIME";
            simpleButtonAddShowtime.Click += simpleButtonAddShowtime_Click;
            // 
            // labelControlManageShowtimes
            // 
            labelControlManageShowtimes.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlManageShowtimes.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlManageShowtimes.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlManageShowtimes.Appearance.Options.UseFont = true;
            labelControlManageShowtimes.Appearance.Options.UseForeColor = true;
            labelControlManageShowtimes.Location = new System.Drawing.Point(378, 24);
            labelControlManageShowtimes.Name = "labelControlManageShowtimes";
            labelControlManageShowtimes.Size = new System.Drawing.Size(272, 45);
            labelControlManageShowtimes.TabIndex = 1;
            labelControlManageShowtimes.Text = "MANAGE SHOWTIMES";
            // 
            // ManageShowtimeUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "ManageShowtimeUC";
            Size = new System.Drawing.Size(1029, 673);
            Load += ManageShowtimeUC_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControlManageShowtimes).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageShowtimes).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlManageShowtimes;
        private DevExpress.XtraEditors.SimpleButton simpleButtonAddShowtime;
        private DevExpress.XtraGrid.GridControl gridControlManageShowtimes;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewManageShowtimes;
        private DevExpress.XtraGrid.Columns.GridColumn MovieTitle;
        private DevExpress.XtraGrid.Columns.GridColumn HallName;
        private DevExpress.XtraGrid.Columns.GridColumn ShowtimeDate;
        private DevExpress.XtraGrid.Columns.GridColumn StartTime;
        private DevExpress.XtraGrid.Columns.GridColumn Price;
        private DevExpress.XtraGrid.Columns.GridColumn Actions;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEditActions;
    }
}
