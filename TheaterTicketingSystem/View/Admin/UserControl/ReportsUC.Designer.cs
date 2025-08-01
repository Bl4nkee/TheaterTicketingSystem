namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class ReportsUC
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
            panelTitle = new System.Windows.Forms.Panel();
            labelControlReportsAndAnayltics = new DevExpress.XtraEditors.LabelControl();
            panelButtons = new System.Windows.Forms.Panel();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            dateEditTo = new DevExpress.XtraEditors.DateEdit();
            labelControlFrom = new DevExpress.XtraEditors.LabelControl();
            dateEditFrom = new DevExpress.XtraEditors.DateEdit();
            labelControlShowtime = new DevExpress.XtraEditors.LabelControl();
            comboBoxEditShowtime = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControlHall = new DevExpress.XtraEditors.LabelControl();
            comboBoxEditHall = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControlSelectMovie = new DevExpress.XtraEditors.LabelControl();
            comboBoxEditSelectMovie = new DevExpress.XtraEditors.ComboBoxEdit();
            chartControlTotalSales = new DevExpress.XtraCharts.ChartControl();
            chartControl1 = new DevExpress.XtraCharts.ChartControl();
            chartControl2 = new DevExpress.XtraCharts.ChartControl();
            panelTitle.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dateEditTo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditTo.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditFrom.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditFrom.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditShowtime.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSelectMovie.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartControlTotalSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartControl2).BeginInit();
            SuspendLayout();
            // 
            // panelTitle
            // 
            panelTitle.BackColor = System.Drawing.Color.FromArgb(36, 36, 36);
            panelTitle.Controls.Add(labelControlReportsAndAnayltics);
            panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            panelTitle.Location = new System.Drawing.Point(0, 0);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new System.Drawing.Size(999, 92);
            panelTitle.TabIndex = 0;
            // 
            // labelControlReportsAndAnayltics
            // 
            labelControlReportsAndAnayltics.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlReportsAndAnayltics.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlReportsAndAnayltics.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlReportsAndAnayltics.Appearance.Options.UseFont = true;
            labelControlReportsAndAnayltics.Appearance.Options.UseForeColor = true;
            labelControlReportsAndAnayltics.Location = new System.Drawing.Point(357, 24);
            labelControlReportsAndAnayltics.Name = "labelControlReportsAndAnayltics";
            labelControlReportsAndAnayltics.Size = new System.Drawing.Size(285, 45);
            labelControlReportsAndAnayltics.TabIndex = 3;
            labelControlReportsAndAnayltics.Text = "REPORTS && ANALYTICS";
            // 
            // panelButtons
            // 
            panelButtons.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            panelButtons.Controls.Add(labelControl1);
            panelButtons.Controls.Add(dateEditTo);
            panelButtons.Controls.Add(labelControlFrom);
            panelButtons.Controls.Add(dateEditFrom);
            panelButtons.Controls.Add(labelControlShowtime);
            panelButtons.Controls.Add(comboBoxEditShowtime);
            panelButtons.Controls.Add(labelControlHall);
            panelButtons.Controls.Add(comboBoxEditHall);
            panelButtons.Controls.Add(labelControlSelectMovie);
            panelButtons.Controls.Add(comboBoxEditSelectMovie);
            panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            panelButtons.Location = new System.Drawing.Point(0, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new System.Drawing.Size(999, 77);
            panelButtons.TabIndex = 1;
            panelButtons.Paint += panelButtons_Paint;
            // 
            // labelControl1
            // 
            labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControl1.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControl1.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl1.Appearance.ForeColor = System.Drawing.Color.White;
            labelControl1.Appearance.Options.UseBackColor = true;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseForeColor = true;
            labelControl1.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControl1.Enabled = false;
            labelControl1.Location = new System.Drawing.Point(289, 26);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(53, 22);
            labelControl1.TabIndex = 28;
            labelControl1.Text = "DATE TO";
            // 
            // dateEditTo
            // 
            dateEditTo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            dateEditTo.EditValue = null;
            dateEditTo.Location = new System.Drawing.Point(252, 22);
            dateEditTo.Name = "dateEditTo";
            dateEditTo.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            dateEditTo.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            dateEditTo.Properties.Appearance.Options.UseBackColor = true;
            dateEditTo.Properties.Appearance.Options.UseFont = true;
            dateEditTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditTo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            dateEditTo.Size = new System.Drawing.Size(132, 30);
            dateEditTo.TabIndex = 27;
            // 
            // labelControlFrom
            // 
            labelControlFrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlFrom.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControlFrom.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlFrom.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlFrom.Appearance.Options.UseBackColor = true;
            labelControlFrom.Appearance.Options.UseFont = true;
            labelControlFrom.Appearance.Options.UseForeColor = true;
            labelControlFrom.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControlFrom.Enabled = false;
            labelControlFrom.Location = new System.Drawing.Point(95, 25);
            labelControlFrom.Name = "labelControlFrom";
            labelControlFrom.Size = new System.Drawing.Size(71, 22);
            labelControlFrom.TabIndex = 26;
            labelControlFrom.Text = "DATE FROM";
            // 
            // dateEditFrom
            // 
            dateEditFrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            dateEditFrom.EditValue = null;
            dateEditFrom.Location = new System.Drawing.Point(69, 21);
            dateEditFrom.Name = "dateEditFrom";
            dateEditFrom.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            dateEditFrom.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            dateEditFrom.Properties.Appearance.Options.UseBackColor = true;
            dateEditFrom.Properties.Appearance.Options.UseFont = true;
            dateEditFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditFrom.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            dateEditFrom.Size = new System.Drawing.Size(132, 30);
            dateEditFrom.TabIndex = 25;
            // 
            // labelControlShowtime
            // 
            labelControlShowtime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlShowtime.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControlShowtime.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlShowtime.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlShowtime.Appearance.Options.UseBackColor = true;
            labelControlShowtime.Appearance.Options.UseFont = true;
            labelControlShowtime.Appearance.Options.UseForeColor = true;
            labelControlShowtime.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControlShowtime.Enabled = false;
            labelControlShowtime.Location = new System.Drawing.Point(831, 26);
            labelControlShowtime.Name = "labelControlShowtime";
            labelControlShowtime.Size = new System.Drawing.Size(67, 22);
            labelControlShowtime.TabIndex = 24;
            labelControlShowtime.Text = "SHOWTIME";
            // 
            // comboBoxEditShowtime
            // 
            comboBoxEditShowtime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            comboBoxEditShowtime.Cursor = System.Windows.Forms.Cursors.Hand;
            comboBoxEditShowtime.EditValue = "";
            comboBoxEditShowtime.Location = new System.Drawing.Point(802, 20);
            comboBoxEditShowtime.Name = "comboBoxEditShowtime";
            comboBoxEditShowtime.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            comboBoxEditShowtime.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditShowtime.Properties.Appearance.Options.UseBackColor = true;
            comboBoxEditShowtime.Properties.Appearance.Options.UseFont = true;
            comboBoxEditShowtime.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditShowtime.Properties.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            comboBoxEditShowtime.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditShowtime.Size = new System.Drawing.Size(132, 34);
            comboBoxEditShowtime.TabIndex = 23;
            // 
            // labelControlHall
            // 
            labelControlHall.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlHall.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControlHall.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlHall.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlHall.Appearance.Options.UseBackColor = true;
            labelControlHall.Appearance.Options.UseFont = true;
            labelControlHall.Appearance.Options.UseForeColor = true;
            labelControlHall.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControlHall.Enabled = false;
            labelControlHall.Location = new System.Drawing.Point(664, 26);
            labelControlHall.Name = "labelControlHall";
            labelControlHall.Size = new System.Drawing.Size(32, 22);
            labelControlHall.TabIndex = 22;
            labelControlHall.Text = "HALL";
            // 
            // comboBoxEditHall
            // 
            comboBoxEditHall.Anchor = System.Windows.Forms.AnchorStyles.Top;
            comboBoxEditHall.Cursor = System.Windows.Forms.Cursors.Hand;
            comboBoxEditHall.EditValue = "";
            comboBoxEditHall.Location = new System.Drawing.Point(616, 20);
            comboBoxEditHall.Name = "comboBoxEditHall";
            comboBoxEditHall.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            comboBoxEditHall.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditHall.Properties.Appearance.Options.UseBackColor = true;
            comboBoxEditHall.Properties.Appearance.Options.UseFont = true;
            comboBoxEditHall.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditHall.Properties.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            comboBoxEditHall.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditHall.Size = new System.Drawing.Size(132, 34);
            comboBoxEditHall.TabIndex = 21;
            // 
            // labelControlSelectMovie
            // 
            labelControlSelectMovie.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlSelectMovie.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControlSelectMovie.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlSelectMovie.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlSelectMovie.Appearance.Options.UseBackColor = true;
            labelControlSelectMovie.Appearance.Options.UseFont = true;
            labelControlSelectMovie.Appearance.Options.UseForeColor = true;
            labelControlSelectMovie.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControlSelectMovie.Enabled = false;
            labelControlSelectMovie.Location = new System.Drawing.Point(474, 25);
            labelControlSelectMovie.Name = "labelControlSelectMovie";
            labelControlSelectMovie.Size = new System.Drawing.Size(40, 22);
            labelControlSelectMovie.TabIndex = 20;
            labelControlSelectMovie.Text = "MOVIE";
            // 
            // comboBoxEditSelectMovie
            // 
            comboBoxEditSelectMovie.Anchor = System.Windows.Forms.AnchorStyles.Top;
            comboBoxEditSelectMovie.Cursor = System.Windows.Forms.Cursors.Hand;
            comboBoxEditSelectMovie.EditValue = "";
            comboBoxEditSelectMovie.Location = new System.Drawing.Point(433, 19);
            comboBoxEditSelectMovie.Name = "comboBoxEditSelectMovie";
            comboBoxEditSelectMovie.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            comboBoxEditSelectMovie.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditSelectMovie.Properties.Appearance.Options.UseBackColor = true;
            comboBoxEditSelectMovie.Properties.Appearance.Options.UseFont = true;
            comboBoxEditSelectMovie.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditSelectMovie.Properties.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            comboBoxEditSelectMovie.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditSelectMovie.Size = new System.Drawing.Size(132, 34);
            comboBoxEditSelectMovie.TabIndex = 19;
            // 
            // chartControlTotalSales
            // 
            chartControlTotalSales.Anchor = System.Windows.Forms.AnchorStyles.Top;
            chartControlTotalSales.Breadcrumbs.Padding.Bottom = 0;
            chartControlTotalSales.Breadcrumbs.Padding.Left = 0;
            chartControlTotalSales.Breadcrumbs.Padding.Right = 0;
            chartControlTotalSales.Breadcrumbs.Padding.Top = 0;
            chartControlTotalSales.Legend.Padding.Bottom = 0;
            chartControlTotalSales.Legend.Padding.Left = 0;
            chartControlTotalSales.Legend.Padding.Right = 0;
            chartControlTotalSales.Legend.Padding.Top = 0;
            chartControlTotalSales.Location = new System.Drawing.Point(78, 205);
            chartControlTotalSales.Name = "chartControlTotalSales";
            chartControlTotalSales.Padding.Bottom = 0;
            chartControlTotalSales.Padding.Left = 0;
            chartControlTotalSales.Padding.Right = 0;
            chartControlTotalSales.Padding.Top = 0;
            chartControlTotalSales.Size = new System.Drawing.Size(843, 191);
            chartControlTotalSales.TabIndex = 2;
            // 
            // chartControl1
            // 
            chartControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            chartControl1.Location = new System.Drawing.Point(78, 431);
            chartControl1.Name = "chartControl1";
            chartControl1.Size = new System.Drawing.Size(404, 202);
            chartControl1.TabIndex = 3;
            // 
            // chartControl2
            // 
            chartControl2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            chartControl2.Location = new System.Drawing.Point(517, 431);
            chartControl2.Name = "chartControl2";
            chartControl2.Size = new System.Drawing.Size(404, 202);
            chartControl2.TabIndex = 4;
            // 
            // ReportsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(chartControl2);
            Controls.Add(chartControl1);
            Controls.Add(chartControlTotalSales);
            Controls.Add(panelButtons);
            Controls.Add(panelTitle);
            Name = "ReportsUC";
            Size = new System.Drawing.Size(999, 686);
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dateEditTo.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditTo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditFrom.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditFrom.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditShowtime.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditHall.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSelectMovie.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartControlTotalSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartControl2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTitle;
        private DevExpress.XtraEditors.LabelControl labelControlReportsAndAnayltics;
        private System.Windows.Forms.Panel panelButtons;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.DateEdit dateEditTo;
        private DevExpress.XtraEditors.LabelControl labelControlFrom;
        private DevExpress.XtraEditors.DateEdit dateEditFrom;
        private DevExpress.XtraEditors.LabelControl labelControlShowtime;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditShowtime;
        private DevExpress.XtraEditors.LabelControl labelControlHall;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditHall;
        private DevExpress.XtraEditors.LabelControl labelControlSelectMovie;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditSelectMovie;
        private DevExpress.XtraCharts.ChartControl chartControlTotalSales;
        private DevExpress.XtraCharts.ChartControl chartControl1;
        private DevExpress.XtraCharts.ChartControl chartControl2;
    }
}
