namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class AddShowtimeForm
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
            simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonConfirmSave = new DevExpress.XtraEditors.SimpleButton();
            spinEditPrice = new DevExpress.XtraEditors.SpinEdit();
            timeEditStartTime = new DevExpress.XtraEditors.TimeEdit();
            dateEditShowtimeDate = new DevExpress.XtraEditors.DateEdit();
            comboBoxEditHall = new DevExpress.XtraEditors.ComboBoxEdit();
            comboBoxEditMovie = new DevExpress.XtraEditors.ComboBoxEdit();
            panelTop = new System.Windows.Forms.Panel();
            labelControlAddShowtime = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spinEditPrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)timeEditStartTime.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditMovie.Properties).BeginInit();
            panelTop.SuspendLayout();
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
            simpleButtonCancel.Location = new System.Drawing.Point(229, 326);
            simpleButtonCancel.Name = "simpleButtonCancel";
            simpleButtonCancel.Size = new System.Drawing.Size(158, 34);
            simpleButtonCancel.TabIndex = 38;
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
            simpleButtonConfirmSave.Location = new System.Drawing.Point(40, 326);
            simpleButtonConfirmSave.Name = "simpleButtonConfirmSave";
            simpleButtonConfirmSave.Size = new System.Drawing.Size(158, 34);
            simpleButtonConfirmSave.TabIndex = 37;
            simpleButtonConfirmSave.Text = "SAVE";
            simpleButtonConfirmSave.Click += simpleButtonConfirmSave_Click;
            // 
            // spinEditPrice
            // 
            spinEditPrice.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinEditPrice.Location = new System.Drawing.Point(40, 225);
            spinEditPrice.Name = "spinEditPrice";
            spinEditPrice.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            spinEditPrice.Properties.Appearance.Options.UseFont = true;
            spinEditPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spinEditPrice.Size = new System.Drawing.Size(158, 26);
            spinEditPrice.TabIndex = 36;
            // 
            // timeEditStartTime
            // 
            timeEditStartTime.EditValue = new System.DateTime(2025, 7, 7, 0, 0, 0, 0);
            timeEditStartTime.Location = new System.Drawing.Point(229, 162);
            timeEditStartTime.Name = "timeEditStartTime";
            timeEditStartTime.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            timeEditStartTime.Properties.Appearance.Options.UseFont = true;
            timeEditStartTime.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            timeEditStartTime.Size = new System.Drawing.Size(158, 26);
            timeEditStartTime.TabIndex = 35;
            // 
            // dateEditShowtimeDate
            // 
            dateEditShowtimeDate.EditValue = null;
            dateEditShowtimeDate.Location = new System.Drawing.Point(40, 162);
            dateEditShowtimeDate.Name = "dateEditShowtimeDate";
            dateEditShowtimeDate.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dateEditShowtimeDate.Properties.Appearance.Options.UseFont = true;
            dateEditShowtimeDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditShowtimeDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditShowtimeDate.Size = new System.Drawing.Size(158, 26);
            dateEditShowtimeDate.TabIndex = 34;
            // 
            // comboBoxEditHall
            // 
            comboBoxEditHall.Location = new System.Drawing.Point(229, 98);
            comboBoxEditHall.Name = "comboBoxEditHall";
            comboBoxEditHall.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditHall.Properties.Appearance.Options.UseFont = true;
            comboBoxEditHall.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditHall.Properties.Items.AddRange(new object[] { "G", "PG", "R-13", "R-16", "R-18" });
            comboBoxEditHall.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditHall.Size = new System.Drawing.Size(158, 26);
            comboBoxEditHall.TabIndex = 33;
            // 
            // comboBoxEditMovie
            // 
            comboBoxEditMovie.Location = new System.Drawing.Point(40, 98);
            comboBoxEditMovie.Name = "comboBoxEditMovie";
            comboBoxEditMovie.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditMovie.Properties.Appearance.Options.UseFont = true;
            comboBoxEditMovie.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditMovie.Properties.Items.AddRange(new object[] { "G", "PG", "R-13", "R-16", "R-18" });
            comboBoxEditMovie.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditMovie.Size = new System.Drawing.Size(158, 26);
            comboBoxEditMovie.TabIndex = 32;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(21, 21, 21);
            panelTop.Controls.Add(labelControlAddShowtime);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(429, 62);
            panelTop.TabIndex = 0;
            // 
            // labelControlAddShowtime
            // 
            labelControlAddShowtime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlAddShowtime.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlAddShowtime.Appearance.Font = new System.Drawing.Font("Dubai", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlAddShowtime.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlAddShowtime.Appearance.Options.UseBackColor = true;
            labelControlAddShowtime.Appearance.Options.UseFont = true;
            labelControlAddShowtime.Appearance.Options.UseForeColor = true;
            labelControlAddShowtime.Location = new System.Drawing.Point(139, 14);
            labelControlAddShowtime.Name = "labelControlAddShowtime";
            labelControlAddShowtime.Size = new System.Drawing.Size(151, 34);
            labelControlAddShowtime.TabIndex = 17;
            labelControlAddShowtime.Text = "ADD SHOWTIME";
            // 
            // AddShowtimeForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(429, 421);
            Controls.Add(panelMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "AddShowtimeForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "AddShowtimeForm";
            Load += AddShowtimeForm_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spinEditPrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)timeEditStartTime.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditShowtimeDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditMovie.Properties).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlAddShowtime;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditHall;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditMovie;
        private DevExpress.XtraEditors.TimeEdit timeEditStartTime;
        private DevExpress.XtraEditors.DateEdit dateEditShowtimeDate;
        private DevExpress.XtraEditors.SpinEdit spinEditPrice;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonConfirmSave;
    }
}