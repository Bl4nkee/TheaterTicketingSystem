namespace TheaterTicketingSystem.Load
{
    partial class WaitFormLoad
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
            progressPanelLoad = new DevExpress.XtraWaitForm.ProgressPanel();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // progressPanelLoad
            // 
            progressPanelLoad.Appearance.BackColor = System.Drawing.Color.Transparent;
            progressPanelLoad.Appearance.Options.UseBackColor = true;
            progressPanelLoad.AppearanceCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            progressPanelLoad.AppearanceCaption.Options.UseFont = true;
            progressPanelLoad.AppearanceDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            progressPanelLoad.AppearanceDescription.Options.UseFont = true;
            progressPanelLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            progressPanelLoad.ImageHorzOffset = 20;
            progressPanelLoad.Location = new System.Drawing.Point(0, 17);
            progressPanelLoad.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            progressPanelLoad.Name = "progressPanelLoad";
            progressPanelLoad.Size = new System.Drawing.Size(246, 39);
            progressPanelLoad.TabIndex = 0;
            progressPanelLoad.Text = "progressPanel1";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(progressPanelLoad, 0, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(0, 14, 0, 14);
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(246, 73);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // WaitFormLoad
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(246, 73);
            Controls.Add(tableLayoutPanel1);
            DoubleBuffered = true;
            Name = "WaitFormLoad";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraWaitForm.ProgressPanel progressPanelLoad;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
