namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class EditShowtime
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
            panelMain = new System.Windows.Forms.Panel();
            labelControlEditShowtime = new DevExpress.XtraEditors.LabelControl();
            panelTop = new System.Windows.Forms.Panel();
            simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonConfirmSave = new DevExpress.XtraEditors.SimpleButton();
            spinEditPrice = new DevExpress.XtraEditors.SpinEdit();
            timeEditStartTime = new DevExpress.XtraEditors.TimeEdit();
            dateEditShowtimeDate = new DevExpress.XtraEditors.DateEdit();
            comboBoxEditHall = new DevExpress.XtraEditors.ComboBoxEdit();
            comboBoxEditMovie = new DevExpress.XtraEditors.ComboBoxEdit();
            panelMain.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spinEditPrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)timeEditStartTime.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditMovie.Properties).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            panelMain.Controls.Add(simpleButtonCancel);
            panelMain.Controls.Add(simpleButtonConfirmSave);
            panelMain.Controls.Add(spinEditPrice);
            panelMain.Controls.Add(timeEditStartTime);
            panelMain.Controls.Add(dateEditShowtimeDate);
            panelMain.Controls.Add(comboBoxEditHall);
            panelMain.Controls.Add(comboBoxEditMovie);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(429, 421);
            panelMain.TabIndex = 0;
            // 
            // labelControlEditShowtime
            // 
            labelControlEditShowtime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlEditShowtime.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlEditShowtime.Appearance.Font = new System.Drawing.Font("Dubai", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlEditShowtime.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlEditShowtime.Appearance.Options.UseBackColor = true;
            labelControlEditShowtime.Appearance.Options.UseFont = true;
            labelControlEditShowtime.Appearance.Options.UseForeColor = true;
            labelControlEditShowtime.Location = new System.Drawing.Point(138, 14);
            labelControlEditShowtime.Name = "labelControlEditShowtime";
            labelControlEditShowtime.Size = new System.Drawing.Size(153, 34);
            labelControlEditShowtime.TabIndex = 17;
            labelControlEditShowtime.Text = "EDIT SHOWTIME";
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(21, 21, 21);
            panelTop.Controls.Add(labelControlEditShowtime);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(429, 62);
            panelTop.TabIndex = 1;
            // 
            // simpleButtonCancel
            // 
            simpleButtonCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            simpleButtonCancel.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 49, 49);
            simpleButtonCancel.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonCancel.Appearance.ForeColor = System.Drawing.Color.White;
            simpleButtonCancel.Appearance.Options.UseBackColor = true;
            simpleButtonCancel.Appearance.Options.UseFont = true;
            simpleButtonCancel.Appearance.Options.UseForeColor = true;
            simpleButtonCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            simpleButtonCancel.Location = new System.Drawing.Point(230, 326);
            simpleButtonCancel.Name = "simpleButtonCancel";
            simpleButtonCancel.Size = new System.Drawing.Size(158, 34);
            simpleButtonCancel.TabIndex = 45;
            simpleButtonCancel.Text = "CANCEL";
            simpleButtonCancel.Click += simpleButtonCancel_Click;
            // 
            // simpleButtonConfirmSave
            // 
            simpleButtonConfirmSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            simpleButtonConfirmSave.Appearance.BackColor = System.Drawing.Color.FromArgb(0, 191, 99);
            simpleButtonConfirmSave.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonConfirmSave.Appearance.ForeColor = System.Drawing.Color.White;
            simpleButtonConfirmSave.Appearance.Options.UseBackColor = true;
            simpleButtonConfirmSave.Appearance.Options.UseFont = true;
            simpleButtonConfirmSave.Appearance.Options.UseForeColor = true;
            simpleButtonConfirmSave.Cursor = System.Windows.Forms.Cursors.Hand;
            simpleButtonConfirmSave.Location = new System.Drawing.Point(41, 326);
            simpleButtonConfirmSave.Name = "simpleButtonConfirmSave";
            simpleButtonConfirmSave.Size = new System.Drawing.Size(158, 34);
            simpleButtonConfirmSave.TabIndex = 44;
            simpleButtonConfirmSave.Text = "SAVE";
            simpleButtonConfirmSave.Click += simpleButtonConfirmSave_Click;
            // 
            // spinEditPrice
            // 
            spinEditPrice.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinEditPrice.Location = new System.Drawing.Point(41, 225);
            spinEditPrice.Name = "spinEditPrice";
            spinEditPrice.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            spinEditPrice.Properties.Appearance.Options.UseFont = true;
            spinEditPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spinEditPrice.Size = new System.Drawing.Size(158, 26);
            spinEditPrice.TabIndex = 43;
            // 
            // timeEditStartTime
            // 
            timeEditStartTime.EditValue = new System.DateTime(2025, 7, 7, 0, 0, 0, 0);
            timeEditStartTime.Location = new System.Drawing.Point(230, 162);
            timeEditStartTime.Name = "timeEditStartTime";
            timeEditStartTime.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            timeEditStartTime.Properties.Appearance.Options.UseFont = true;
            timeEditStartTime.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            timeEditStartTime.Size = new System.Drawing.Size(158, 26);
            timeEditStartTime.TabIndex = 42;
            // 
            // dateEditShowtimeDate
            // 
            dateEditShowtimeDate.EditValue = null;
            dateEditShowtimeDate.Location = new System.Drawing.Point(41, 162);
            dateEditShowtimeDate.Name = "dateEditShowtimeDate";
            dateEditShowtimeDate.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dateEditShowtimeDate.Properties.Appearance.Options.UseFont = true;
            dateEditShowtimeDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditShowtimeDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditShowtimeDate.Size = new System.Drawing.Size(158, 26);
            dateEditShowtimeDate.TabIndex = 41;
            // 
            // comboBoxEditHall
            // 
            comboBoxEditHall.Location = new System.Drawing.Point(230, 98);
            comboBoxEditHall.Name = "comboBoxEditHall";
            comboBoxEditHall.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditHall.Properties.Appearance.Options.UseFont = true;
            comboBoxEditHall.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditHall.Properties.Items.AddRange(new object[] { "G", "PG", "R-13", "R-16", "R-18" });
            comboBoxEditHall.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditHall.Size = new System.Drawing.Size(158, 26);
            comboBoxEditHall.TabIndex = 40;
            // 
            // comboBoxEditMovie
            // 
            comboBoxEditMovie.Location = new System.Drawing.Point(41, 98);
            comboBoxEditMovie.Name = "comboBoxEditMovie";
            comboBoxEditMovie.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditMovie.Properties.Appearance.Options.UseFont = true;
            comboBoxEditMovie.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditMovie.Properties.Items.AddRange(new object[] { "G", "PG", "R-13", "R-16", "R-18" });
            comboBoxEditMovie.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditMovie.Size = new System.Drawing.Size(158, 26);
            comboBoxEditMovie.TabIndex = 39;
            // 
            // EditShowtime
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(429, 421);
            Controls.Add(panelMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "EditShowtime";
            Text = "EditShowtime";
            Load += EditShowtime_Load;
            panelMain.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spinEditPrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)timeEditStartTime.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditMovie.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlEditShowtime;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonConfirmSave;
        private DevExpress.XtraEditors.SpinEdit spinEditPrice;
        private DevExpress.XtraEditors.TimeEdit timeEditStartTime;
        private DevExpress.XtraEditors.DateEdit dateEditShowtimeDate;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditHall;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditMovie;
    }
}