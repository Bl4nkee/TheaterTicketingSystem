namespace TheaterTicketingSystem.Load
{
    partial class SplashScreenStartup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashScreenStartup));
            progressBarControl = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            labelStatus = new DevExpress.XtraEditors.LabelControl();
            pictureBoxLogo = new System.Windows.Forms.PictureBox();
            labelControlBG = new DevExpress.XtraEditors.LabelControl();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            labelControlDevelopedBy = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)progressBarControl.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // progressBarControl
            // 
            progressBarControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            progressBarControl.EditValue = 0;
            progressBarControl.Location = new System.Drawing.Point(24, 226);
            progressBarControl.Name = "progressBarControl";
            progressBarControl.Size = new System.Drawing.Size(402, 12);
            progressBarControl.TabIndex = 5;
            // 
            // labelStatus
            // 
            labelStatus.Location = new System.Drawing.Point(25, 208);
            labelStatus.Margin = new System.Windows.Forms.Padding(3, 3, 3, 1);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new System.Drawing.Size(50, 13);
            labelStatus.TabIndex = 7;
            labelStatus.Text = "Starting...";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = System.Drawing.Color.Transparent;
            pictureBoxLogo.Image = (System.Drawing.Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new System.Drawing.Point(251, 262);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new System.Drawing.Size(44, 36);
            pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 8;
            pictureBoxLogo.TabStop = false;
            // 
            // labelControlBG
            // 
            labelControlBG.Appearance.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 11.8762884F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelControlBG.Appearance.Options.UseFont = true;
            labelControlBG.Location = new System.Drawing.Point(291, 271);
            labelControlBG.Name = "labelControlBG";
            labelControlBG.Size = new System.Drawing.Size(137, 23);
            labelControlBG.TabIndex = 9;
            labelControlBG.Text = "BAGUIO CODE";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(-17, -21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(483, 223);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // labelControlDevelopedBy
            // 
            labelControlDevelopedBy.Appearance.ForeColor = System.Drawing.Color.Silver;
            labelControlDevelopedBy.Appearance.Options.UseForeColor = true;
            labelControlDevelopedBy.Location = new System.Drawing.Point(320, 259);
            labelControlDevelopedBy.Name = "labelControlDevelopedBy";
            labelControlDevelopedBy.Size = new System.Drawing.Size(76, 13);
            labelControlDevelopedBy.TabIndex = 11;
            labelControlDevelopedBy.Text = "Developed By : ";
            // 
            // SplashScreenStartup
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(450, 320);
            Controls.Add(labelControlDevelopedBy);
            Controls.Add(pictureBox1);
            Controls.Add(labelControlBG);
            Controls.Add(pictureBoxLogo);
            Controls.Add(labelStatus);
            Controls.Add(progressBarControl);
            Name = "SplashScreenStartup";
            Padding = new System.Windows.Forms.Padding(1);
            Text = "SplashScreenStartup";
            ((System.ComponentModel.ISupportInitialize)progressBarControl.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.MarqueeProgressBarControl progressBarControl;
        private DevExpress.XtraEditors.LabelControl labelStatus;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private DevExpress.XtraEditors.LabelControl labelControlBG;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.LabelControl labelControlDevelopedBy;
    }
}
