namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class AdminDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardForm));
            panelMain = new System.Windows.Forms.Panel();
            panelRight = new System.Windows.Forms.Panel();
            panelForUC = new System.Windows.Forms.Panel();
            panelLeftNav = new System.Windows.Forms.Panel();
            buttonReportsAndAnalytics = new System.Windows.Forms.Button();
            buttonViewLogs = new System.Windows.Forms.Button();
            buttonManageUsers = new System.Windows.Forms.Button();
            buttonManageHallsAndSeats = new System.Windows.Forms.Button();
            buttonManageShowtimes = new System.Windows.Forms.Button();
            buttonManageMovies = new System.Windows.Forms.Button();
            buttonSignOut = new System.Windows.Forms.Button();
            labelControlUsername = new DevExpress.XtraEditors.LabelControl();
            pictureEditUser = new DevExpress.XtraEditors.PictureEdit();
            panelMain.SuspendLayout();
            panelRight.SuspendLayout();
            panelLeftNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureEditUser.Properties).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            panelMain.Controls.Add(panelRight);
            panelMain.Controls.Add(panelLeftNav);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(1232, 673);
            panelMain.TabIndex = 0;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(panelForUC);
            panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            panelRight.Location = new System.Drawing.Point(203, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(1029, 673);
            panelRight.TabIndex = 1;
            // 
            // panelForUC
            // 
            panelForUC.BackColor = System.Drawing.Color.Black;
            panelForUC.Dock = System.Windows.Forms.DockStyle.Fill;
            panelForUC.Location = new System.Drawing.Point(0, 0);
            panelForUC.Name = "panelForUC";
            panelForUC.Size = new System.Drawing.Size(1029, 673);
            panelForUC.TabIndex = 0;
            // 
            // panelLeftNav
            // 
            panelLeftNav.BackColor = System.Drawing.Color.FromArgb(21, 21, 21);
            panelLeftNav.Controls.Add(buttonReportsAndAnalytics);
            panelLeftNav.Controls.Add(buttonViewLogs);
            panelLeftNav.Controls.Add(buttonManageUsers);
            panelLeftNav.Controls.Add(buttonManageHallsAndSeats);
            panelLeftNav.Controls.Add(buttonManageShowtimes);
            panelLeftNav.Controls.Add(buttonManageMovies);
            panelLeftNav.Controls.Add(buttonSignOut);
            panelLeftNav.Controls.Add(labelControlUsername);
            panelLeftNav.Controls.Add(pictureEditUser);
            panelLeftNav.Dock = System.Windows.Forms.DockStyle.Left;
            panelLeftNav.Location = new System.Drawing.Point(0, 0);
            panelLeftNav.Name = "panelLeftNav";
            panelLeftNav.Size = new System.Drawing.Size(203, 673);
            panelLeftNav.TabIndex = 0;
            // 
            // buttonReportsAndAnalytics
            // 
            buttonReportsAndAnalytics.BackColor = System.Drawing.Color.Transparent;
            buttonReportsAndAnalytics.FlatAppearance.BorderSize = 0;
            buttonReportsAndAnalytics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonReportsAndAnalytics.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonReportsAndAnalytics.ForeColor = System.Drawing.Color.White;
            buttonReportsAndAnalytics.Image = (System.Drawing.Image)resources.GetObject("buttonReportsAndAnalytics.Image");
            buttonReportsAndAnalytics.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonReportsAndAnalytics.Location = new System.Drawing.Point(0, 450);
            buttonReportsAndAnalytics.Name = "buttonReportsAndAnalytics";
            buttonReportsAndAnalytics.Padding = new System.Windows.Forms.Padding(18, 0, 24, 0);
            buttonReportsAndAnalytics.Size = new System.Drawing.Size(203, 42);
            buttonReportsAndAnalytics.TabIndex = 30;
            buttonReportsAndAnalytics.Text = "Reports && Analytics";
            buttonReportsAndAnalytics.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonReportsAndAnalytics.UseVisualStyleBackColor = false;
            buttonReportsAndAnalytics.Click += buttonReportsAndAnalytics_Click;
            // 
            // buttonViewLogs
            // 
            buttonViewLogs.BackColor = System.Drawing.Color.Transparent;
            buttonViewLogs.FlatAppearance.BorderSize = 0;
            buttonViewLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonViewLogs.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonViewLogs.ForeColor = System.Drawing.Color.White;
            buttonViewLogs.Image = (System.Drawing.Image)resources.GetObject("buttonViewLogs.Image");
            buttonViewLogs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonViewLogs.Location = new System.Drawing.Point(0, 402);
            buttonViewLogs.Name = "buttonViewLogs";
            buttonViewLogs.Padding = new System.Windows.Forms.Padding(18, 0, 73, 0);
            buttonViewLogs.Size = new System.Drawing.Size(203, 42);
            buttonViewLogs.TabIndex = 29;
            buttonViewLogs.Text = "View Logs";
            buttonViewLogs.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonViewLogs.UseVisualStyleBackColor = false;
            buttonViewLogs.Click += buttonViewLogs_Click;
            // 
            // buttonManageUsers
            // 
            buttonManageUsers.BackColor = System.Drawing.Color.Transparent;
            buttonManageUsers.FlatAppearance.BorderSize = 0;
            buttonManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonManageUsers.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonManageUsers.ForeColor = System.Drawing.Color.White;
            buttonManageUsers.Image = (System.Drawing.Image)resources.GetObject("buttonManageUsers.Image");
            buttonManageUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonManageUsers.Location = new System.Drawing.Point(0, 354);
            buttonManageUsers.Name = "buttonManageUsers";
            buttonManageUsers.Padding = new System.Windows.Forms.Padding(21, 0, 53, 0);
            buttonManageUsers.Size = new System.Drawing.Size(203, 42);
            buttonManageUsers.TabIndex = 28;
            buttonManageUsers.Text = "Manage Users";
            buttonManageUsers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonManageUsers.UseVisualStyleBackColor = false;
            buttonManageUsers.Click += buttonManageUsers_Click;
            // 
            // buttonManageHallsAndSeats
            // 
            buttonManageHallsAndSeats.BackColor = System.Drawing.Color.Transparent;
            buttonManageHallsAndSeats.FlatAppearance.BorderSize = 0;
            buttonManageHallsAndSeats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonManageHallsAndSeats.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonManageHallsAndSeats.ForeColor = System.Drawing.Color.White;
            buttonManageHallsAndSeats.Image = (System.Drawing.Image)resources.GetObject("buttonManageHallsAndSeats.Image");
            buttonManageHallsAndSeats.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonManageHallsAndSeats.Location = new System.Drawing.Point(0, 306);
            buttonManageHallsAndSeats.Name = "buttonManageHallsAndSeats";
            buttonManageHallsAndSeats.Padding = new System.Windows.Forms.Padding(20, 0, 15, 0);
            buttonManageHallsAndSeats.Size = new System.Drawing.Size(203, 42);
            buttonManageHallsAndSeats.TabIndex = 27;
            buttonManageHallsAndSeats.Text = "Manage Halls && Seats";
            buttonManageHallsAndSeats.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonManageHallsAndSeats.UseVisualStyleBackColor = false;
            buttonManageHallsAndSeats.Click += buttonManageHallsAndSeats_Click;
            // 
            // buttonManageShowtimes
            // 
            buttonManageShowtimes.BackColor = System.Drawing.Color.Transparent;
            buttonManageShowtimes.FlatAppearance.BorderSize = 0;
            buttonManageShowtimes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonManageShowtimes.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonManageShowtimes.ForeColor = System.Drawing.Color.White;
            buttonManageShowtimes.Image = (System.Drawing.Image)resources.GetObject("buttonManageShowtimes.Image");
            buttonManageShowtimes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonManageShowtimes.Location = new System.Drawing.Point(0, 258);
            buttonManageShowtimes.Name = "buttonManageShowtimes";
            buttonManageShowtimes.Padding = new System.Windows.Forms.Padding(20, 0, 27, 0);
            buttonManageShowtimes.Size = new System.Drawing.Size(203, 42);
            buttonManageShowtimes.TabIndex = 26;
            buttonManageShowtimes.Text = "Manage Showtimes";
            buttonManageShowtimes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonManageShowtimes.UseVisualStyleBackColor = false;
            buttonManageShowtimes.Click += buttonManageShowtimes_Click;
            // 
            // buttonManageMovies
            // 
            buttonManageMovies.BackColor = System.Drawing.Color.Transparent;
            buttonManageMovies.FlatAppearance.BorderSize = 0;
            buttonManageMovies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonManageMovies.Font = new System.Drawing.Font("Dubai", 8.3F, System.Drawing.FontStyle.Bold);
            buttonManageMovies.ForeColor = System.Drawing.Color.White;
            buttonManageMovies.Image = (System.Drawing.Image)resources.GetObject("buttonManageMovies.Image");
            buttonManageMovies.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonManageMovies.Location = new System.Drawing.Point(0, 210);
            buttonManageMovies.Name = "buttonManageMovies";
            buttonManageMovies.Padding = new System.Windows.Forms.Padding(20, 0, 47, 0);
            buttonManageMovies.Size = new System.Drawing.Size(203, 42);
            buttonManageMovies.TabIndex = 25;
            buttonManageMovies.Text = "Manage Movies";
            buttonManageMovies.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonManageMovies.UseVisualStyleBackColor = false;
            buttonManageMovies.Click += buttonManageMovies_Click;
            // 
            // buttonSignOut
            // 
            buttonSignOut.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            buttonSignOut.BackColor = System.Drawing.Color.Transparent;
            buttonSignOut.FlatAppearance.BorderSize = 0;
            buttonSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            buttonSignOut.Font = new System.Drawing.Font("Dubai", 7F);
            buttonSignOut.ForeColor = System.Drawing.Color.White;
            buttonSignOut.Image = (System.Drawing.Image)resources.GetObject("buttonSignOut.Image");
            buttonSignOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonSignOut.Location = new System.Drawing.Point(47, 607);
            buttonSignOut.Name = "buttonSignOut";
            buttonSignOut.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            buttonSignOut.Size = new System.Drawing.Size(108, 43);
            buttonSignOut.TabIndex = 24;
            buttonSignOut.Text = "SIGN OUT";
            buttonSignOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            buttonSignOut.UseVisualStyleBackColor = false;
            buttonSignOut.Click += buttonSignOut_Click;
            // 
            // labelControlUsername
            // 
            labelControlUsername.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            labelControlUsername.Appearance.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelControlUsername.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlUsername.Appearance.Options.UseFont = true;
            labelControlUsername.Appearance.Options.UseForeColor = true;
            labelControlUsername.Location = new System.Drawing.Point(48, 99);
            labelControlUsername.Name = "labelControlUsername";
            labelControlUsername.Size = new System.Drawing.Size(107, 21);
            labelControlUsername.TabIndex = 23;
            labelControlUsername.Text = "Bryan Angelo Canizar";
            // 
            // pictureEditUser
            // 
            pictureEditUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            pictureEditUser.EditValue = resources.GetObject("pictureEditUser.EditValue");
            pictureEditUser.Location = new System.Drawing.Point(72, 37);
            pictureEditUser.Name = "pictureEditUser";
            pictureEditUser.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            pictureEditUser.Properties.Appearance.Options.UseBackColor = true;
            pictureEditUser.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pictureEditUser.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            pictureEditUser.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            pictureEditUser.Size = new System.Drawing.Size(59, 55);
            pictureEditUser.TabIndex = 22;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1232, 673);
            Controls.Add(panelMain);
            Name = "AdminDashboardForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "AdminDashboardForm";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += AdminDashboardForm_Load;
            panelMain.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelLeftNav.ResumeLayout(false);
            panelLeftNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureEditUser.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelLeftNav;
        private System.Windows.Forms.Button buttonSignOut;
        private DevExpress.XtraEditors.LabelControl labelControlUsername;
        private DevExpress.XtraEditors.PictureEdit pictureEditUser;
        private System.Windows.Forms.Button buttonManageMovies;
        private System.Windows.Forms.Button buttonViewLogs;
        private System.Windows.Forms.Button buttonManageUsers;
        private System.Windows.Forms.Button buttonManageHallsAndSeats;
        private System.Windows.Forms.Button buttonManageShowtimes;
        private System.Windows.Forms.Button buttonReportsAndAnalytics;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelForUC;
    }
}