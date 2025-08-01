namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class ManageHallsAndSeatsUC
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
            panelForUC = new System.Windows.Forms.Panel();
            panelTop = new System.Windows.Forms.Panel();
            labelControlSelectHallOrSeats = new DevExpress.XtraEditors.LabelControl();
            comboBoxEditSelectHallOrSeats = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControlManageHallsAndSeats = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSelectHallOrSeats.Properties).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(panelForUC);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(999, 643);
            panelMain.TabIndex = 0;
            // 
            // panelForUC
            // 
            panelForUC.Dock = System.Windows.Forms.DockStyle.Fill;
            panelForUC.Location = new System.Drawing.Point(0, 92);
            panelForUC.Name = "panelForUC";
            panelForUC.Size = new System.Drawing.Size(999, 551);
            panelForUC.TabIndex = 2;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(37, 37, 37);
            panelTop.Controls.Add(labelControlSelectHallOrSeats);
            panelTop.Controls.Add(comboBoxEditSelectHallOrSeats);
            panelTop.Controls.Add(labelControlManageHallsAndSeats);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(999, 92);
            panelTop.TabIndex = 1;
            // 
            // labelControlSelectHallOrSeats
            // 
            labelControlSelectHallOrSeats.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlSelectHallOrSeats.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            labelControlSelectHallOrSeats.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlSelectHallOrSeats.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlSelectHallOrSeats.Appearance.Options.UseBackColor = true;
            labelControlSelectHallOrSeats.Appearance.Options.UseFont = true;
            labelControlSelectHallOrSeats.Appearance.Options.UseForeColor = true;
            labelControlSelectHallOrSeats.Cursor = System.Windows.Forms.Cursors.Hand;
            labelControlSelectHallOrSeats.Enabled = false;
            labelControlSelectHallOrSeats.Location = new System.Drawing.Point(822, 35);
            labelControlSelectHallOrSeats.Name = "labelControlSelectHallOrSeats";
            labelControlSelectHallOrSeats.Size = new System.Drawing.Size(84, 22);
            labelControlSelectHallOrSeats.TabIndex = 22;
            labelControlSelectHallOrSeats.Text = "HALLS/SEATS";
            // 
            // comboBoxEditSelectHallOrSeats
            // 
            comboBoxEditSelectHallOrSeats.Anchor = System.Windows.Forms.AnchorStyles.Top;
            comboBoxEditSelectHallOrSeats.Cursor = System.Windows.Forms.Cursors.Hand;
            comboBoxEditSelectHallOrSeats.EditValue = "";
            comboBoxEditSelectHallOrSeats.Location = new System.Drawing.Point(801, 29);
            comboBoxEditSelectHallOrSeats.Name = "comboBoxEditSelectHallOrSeats";
            comboBoxEditSelectHallOrSeats.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            comboBoxEditSelectHallOrSeats.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditSelectHallOrSeats.Properties.Appearance.Options.UseBackColor = true;
            comboBoxEditSelectHallOrSeats.Properties.Appearance.Options.UseFont = true;
            comboBoxEditSelectHallOrSeats.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditSelectHallOrSeats.Properties.Items.AddRange(new object[] { "Halls", "Seats" });
            comboBoxEditSelectHallOrSeats.Properties.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            comboBoxEditSelectHallOrSeats.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditSelectHallOrSeats.Size = new System.Drawing.Size(145, 34);
            comboBoxEditSelectHallOrSeats.TabIndex = 21;
            comboBoxEditSelectHallOrSeats.SelectedIndexChanged += comboBoxEditSelectHallOrSeats_SelectedIndexChanged;
            // 
            // labelControlManageHallsAndSeats
            // 
            labelControlManageHallsAndSeats.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlManageHallsAndSeats.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlManageHallsAndSeats.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlManageHallsAndSeats.Appearance.Options.UseFont = true;
            labelControlManageHallsAndSeats.Appearance.Options.UseForeColor = true;
            labelControlManageHallsAndSeats.Location = new System.Drawing.Point(405, 24);
            labelControlManageHallsAndSeats.Name = "labelControlManageHallsAndSeats";
            labelControlManageHallsAndSeats.Size = new System.Drawing.Size(189, 45);
            labelControlManageHallsAndSeats.TabIndex = 0;
            labelControlManageHallsAndSeats.Text = "HALLS && SEATS";
            // 
            // ManageHallsAndSeatsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "ManageHallsAndSeatsUC";
            Size = new System.Drawing.Size(999, 643);
            panelMain.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSelectHallOrSeats.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private DevExpress.XtraEditors.LabelControl labelControlManageHallsAndSeats;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelForUC;
        private DevExpress.XtraEditors.LabelControl labelControlSelectHallOrSeats;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditSelectHallOrSeats;
    }
}
