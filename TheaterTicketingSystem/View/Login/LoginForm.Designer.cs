namespace TheaterTicketingSystem.Forms
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            panelControlLoginBG = new DevExpress.XtraEditors.PanelControl();
            checkEditShowPassword = new DevExpress.XtraEditors.CheckEdit();
            labelControlExperienceTheMagic = new DevExpress.XtraEditors.LabelControl();
            labelControlLogin = new DevExpress.XtraEditors.LabelControl();
            simpleButtonLoginAccount = new DevExpress.XtraEditors.SimpleButton();
            hyperlinkLabelControlForgotPassword = new DevExpress.XtraEditors.HyperlinkLabelControl();
            textEditPassword = new DevExpress.XtraEditors.TextEdit();
            textEditUsername = new DevExpress.XtraEditors.TextEdit();
            simpleButtonClose = new DevExpress.XtraEditors.SimpleButton();
            pictureEditBG = new DevExpress.XtraEditors.PictureEdit();
            panelControlNavbarWhite = new DevExpress.XtraEditors.PanelControl();
            simpleButtonContact = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonContactBG = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonLogin = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonLoginBG = new DevExpress.XtraEditors.SimpleButton();
            textEditForTab = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)panelControlLoginBG).BeginInit();
            panelControlLoginBG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)checkEditShowPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditUsername.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditBG.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelControlNavbarWhite).BeginInit();
            panelControlNavbarWhite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)textEditForTab.Properties).BeginInit();
            SuspendLayout();
            // 
            // panelControlLoginBG
            // 
            panelControlLoginBG.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            panelControlLoginBG.Appearance.Options.UseBackColor = true;
            panelControlLoginBG.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panelControlLoginBG.Controls.Add(checkEditShowPassword);
            panelControlLoginBG.Controls.Add(labelControlExperienceTheMagic);
            panelControlLoginBG.Controls.Add(labelControlLogin);
            panelControlLoginBG.Controls.Add(simpleButtonLoginAccount);
            panelControlLoginBG.Controls.Add(hyperlinkLabelControlForgotPassword);
            panelControlLoginBG.Controls.Add(textEditPassword);
            panelControlLoginBG.Controls.Add(textEditUsername);
            panelControlLoginBG.Location = new System.Drawing.Point(491, 149);
            panelControlLoginBG.Name = "panelControlLoginBG";
            panelControlLoginBG.Size = new System.Drawing.Size(667, 323);
            panelControlLoginBG.TabIndex = 1;
            // 
            // checkEditShowPassword
            // 
            checkEditShowPassword.Location = new System.Drawing.Point(553, 205);
            checkEditShowPassword.Name = "checkEditShowPassword";
            checkEditShowPassword.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell;
            checkEditShowPassword.Properties.Appearance.Font = new System.Drawing.Font("Dubai", 8.16494751F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkEditShowPassword.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            checkEditShowPassword.Properties.Appearance.Options.UseBackColor = true;
            checkEditShowPassword.Properties.Appearance.Options.UseFont = true;
            checkEditShowPassword.Properties.Appearance.Options.UseForeColor = true;
            checkEditShowPassword.Properties.Caption = "Show";
            checkEditShowPassword.Size = new System.Drawing.Size(54, 22);
            checkEditShowPassword.TabIndex = 27;
            checkEditShowPassword.CheckedChanged += checkEditShowPassword_CheckedChanged;
            // 
            // labelControlExperienceTheMagic
            // 
            labelControlExperienceTheMagic.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelControlExperienceTheMagic.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlExperienceTheMagic.Appearance.Options.UseFont = true;
            labelControlExperienceTheMagic.Appearance.Options.UseForeColor = true;
            labelControlExperienceTheMagic.Location = new System.Drawing.Point(132, 83);
            labelControlExperienceTheMagic.Name = "labelControlExperienceTheMagic";
            labelControlExperienceTheMagic.Size = new System.Drawing.Size(338, 63);
            labelControlExperienceTheMagic.TabIndex = 6;
            labelControlExperienceTheMagic.Text = "Experience the magic of theater at your fingertips. \r\nLog in to manage your bookings, view upcoming shows, reserve seats,\r\n and access your ticket historyall in one place.";
            // 
            // labelControlLogin
            // 
            labelControlLogin.Appearance.Font = new System.Drawing.Font("Dubai", 25.97938F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlLogin.Appearance.ForeColor = System.Drawing.Color.Transparent;
            labelControlLogin.Appearance.Options.UseFont = true;
            labelControlLogin.Appearance.Options.UseForeColor = true;
            labelControlLogin.Location = new System.Drawing.Point(132, 22);
            labelControlLogin.Name = "labelControlLogin";
            labelControlLogin.Size = new System.Drawing.Size(216, 60);
            labelControlLogin.TabIndex = 5;
            labelControlLogin.Text = "Login Account";
            // 
            // simpleButtonLoginAccount
            // 
            simpleButtonLoginAccount.Appearance.BackColor = System.Drawing.Color.Gold;
            simpleButtonLoginAccount.Appearance.BorderColor = System.Drawing.Color.Transparent;
            simpleButtonLoginAccount.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonLoginAccount.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            simpleButtonLoginAccount.Appearance.ForeColor = System.Drawing.Color.Black;
            simpleButtonLoginAccount.Appearance.Options.UseBackColor = true;
            simpleButtonLoginAccount.Appearance.Options.UseBorderColor = true;
            simpleButtonLoginAccount.Appearance.Options.UseFont = true;
            simpleButtonLoginAccount.Appearance.Options.UseForeColor = true;
            simpleButtonLoginAccount.Appearance.Options.UseTextOptions = true;
            simpleButtonLoginAccount.AppearanceDisabled.BackColor = System.Drawing.Color.Transparent;
            simpleButtonLoginAccount.AppearanceDisabled.BorderColor = System.Drawing.Color.Yellow;
            simpleButtonLoginAccount.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            simpleButtonLoginAccount.AppearanceDisabled.Options.UseBackColor = true;
            simpleButtonLoginAccount.AppearanceDisabled.Options.UseBorderColor = true;
            simpleButtonLoginAccount.AppearanceDisabled.Options.UseForeColor = true;
            simpleButtonLoginAccount.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            simpleButtonLoginAccount.AppearancePressed.Options.UseForeColor = true;
            simpleButtonLoginAccount.Location = new System.Drawing.Point(132, 248);
            simpleButtonLoginAccount.Name = "simpleButtonLoginAccount";
            simpleButtonLoginAccount.Size = new System.Drawing.Size(89, 29);
            simpleButtonLoginAccount.TabIndex = 3;
            simpleButtonLoginAccount.Text = "Login";
            simpleButtonLoginAccount.Click += simpleButtonLoginAccount_Click;
            // 
            // hyperlinkLabelControlForgotPassword
            // 
            hyperlinkLabelControlForgotPassword.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            hyperlinkLabelControlForgotPassword.Appearance.ForeColor = System.Drawing.Color.Black;
            hyperlinkLabelControlForgotPassword.Appearance.LinkColor = System.Drawing.Color.White;
            hyperlinkLabelControlForgotPassword.Appearance.Options.UseFont = true;
            hyperlinkLabelControlForgotPassword.Appearance.Options.UseForeColor = true;
            hyperlinkLabelControlForgotPassword.Appearance.Options.UseLinkColor = true;
            hyperlinkLabelControlForgotPassword.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            hyperlinkLabelControlForgotPassword.AppearanceDisabled.Options.UseForeColor = true;
            hyperlinkLabelControlForgotPassword.AppearanceHovered.ForeColor = System.Drawing.Color.White;
            hyperlinkLabelControlForgotPassword.AppearanceHovered.Options.UseForeColor = true;
            hyperlinkLabelControlForgotPassword.AppearancePressed.ForeColor = System.Drawing.Color.Black;
            hyperlinkLabelControlForgotPassword.AppearancePressed.Options.UseForeColor = true;
            hyperlinkLabelControlForgotPassword.Location = new System.Drawing.Point(518, 248);
            hyperlinkLabelControlForgotPassword.Name = "hyperlinkLabelControlForgotPassword";
            hyperlinkLabelControlForgotPassword.Size = new System.Drawing.Size(88, 21);
            hyperlinkLabelControlForgotPassword.TabIndex = 3;
            hyperlinkLabelControlForgotPassword.Text = "Forgot Password";
            // 
            // textEditPassword
            // 
            textEditPassword.EditValue = " ";
            textEditPassword.Location = new System.Drawing.Point(132, 201);
            textEditPassword.Name = "textEditPassword";
            textEditPassword.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell;
            textEditPassword.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8.164948F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            textEditPassword.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            textEditPassword.Properties.Appearance.Options.UseBackColor = true;
            textEditPassword.Properties.Appearance.Options.UseFont = true;
            textEditPassword.Properties.Appearance.Options.UseForeColor = true;
            textEditPassword.Properties.AutoHeight = false;
            textEditPassword.Properties.NullValuePrompt = "Email Address";
            textEditPassword.Properties.UseSystemPasswordChar = true;
            textEditPassword.Size = new System.Drawing.Size(481, 30);
            textEditPassword.TabIndex = 2;
            // 
            // textEditUsername
            // 
            textEditUsername.EditValue = " ";
            textEditUsername.Location = new System.Drawing.Point(132, 151);
            textEditUsername.Name = "textEditUsername";
            textEditUsername.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell;
            textEditUsername.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8.164948F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            textEditUsername.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            textEditUsername.Properties.Appearance.Options.UseBackColor = true;
            textEditUsername.Properties.Appearance.Options.UseFont = true;
            textEditUsername.Properties.Appearance.Options.UseForeColor = true;
            textEditUsername.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray;
            textEditUsername.Properties.AppearanceDisabled.Options.UseForeColor = true;
            textEditUsername.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray;
            textEditUsername.Properties.AppearanceReadOnly.Options.UseForeColor = true;
            textEditUsername.Properties.AutoHeight = false;
            textEditUsername.Properties.NullValuePrompt = "Email Address";
            textEditUsername.Size = new System.Drawing.Size(481, 30);
            textEditUsername.TabIndex = 1;
            // 
            // simpleButtonClose
            // 
            simpleButtonClose.Appearance.BackColor = System.Drawing.Color.FromArgb(248, 232, 245);
            simpleButtonClose.Appearance.BorderColor = System.Drawing.Color.FromArgb(248, 232, 245);
            simpleButtonClose.Appearance.Options.UseBackColor = true;
            simpleButtonClose.Appearance.Options.UseBorderColor = true;
            simpleButtonClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            simpleButtonClose.ImageOptions.ImageToTextIndent = 0;
            simpleButtonClose.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("simpleButtonClose.ImageOptions.SvgImage");
            simpleButtonClose.Location = new System.Drawing.Point(1116, 12);
            simpleButtonClose.Name = "simpleButtonClose";
            simpleButtonClose.Size = new System.Drawing.Size(41, 28);
            simpleButtonClose.TabIndex = 8;
            simpleButtonClose.Click += simpleButtonClose_Click;
            // 
            // pictureEditBG
            // 
            pictureEditBG.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureEditBG.EditValue = resources.GetObject("pictureEditBG.EditValue");
            pictureEditBG.Location = new System.Drawing.Point(0, 0);
            pictureEditBG.Name = "pictureEditBG";
            pictureEditBG.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            pictureEditBG.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            pictureEditBG.Size = new System.Drawing.Size(1158, 649);
            pictureEditBG.TabIndex = 2;
            // 
            // panelControlNavbarWhite
            // 
            panelControlNavbarWhite.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panelControlNavbarWhite.Controls.Add(simpleButtonContact);
            panelControlNavbarWhite.Controls.Add(simpleButtonContactBG);
            panelControlNavbarWhite.Controls.Add(simpleButtonLogin);
            panelControlNavbarWhite.Controls.Add(simpleButtonLoginBG);
            panelControlNavbarWhite.Location = new System.Drawing.Point(675, 52);
            panelControlNavbarWhite.Name = "panelControlNavbarWhite";
            panelControlNavbarWhite.Size = new System.Drawing.Size(417, 32);
            panelControlNavbarWhite.TabIndex = 31;
            // 
            // simpleButtonContact
            // 
            simpleButtonContact.Appearance.BackColor = System.Drawing.Color.White;
            simpleButtonContact.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonContact.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            simpleButtonContact.Appearance.Options.UseBackColor = true;
            simpleButtonContact.Appearance.Options.UseFont = true;
            simpleButtonContact.Location = new System.Drawing.Point(332, 3);
            simpleButtonContact.Name = "simpleButtonContact";
            simpleButtonContact.Size = new System.Drawing.Size(71, 22);
            simpleButtonContact.TabIndex = 11;
            simpleButtonContact.Text = "CONTACT";
            simpleButtonContact.Click += simpleButtonContact_Click;
            // 
            // simpleButtonContactBG
            // 
            simpleButtonContactBG.Appearance.BackColor = System.Drawing.Color.Firebrick;
            simpleButtonContactBG.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonContactBG.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            simpleButtonContactBG.Appearance.Options.UseBackColor = true;
            simpleButtonContactBG.Appearance.Options.UseFont = true;
            simpleButtonContactBG.Location = new System.Drawing.Point(332, 6);
            simpleButtonContactBG.Name = "simpleButtonContactBG";
            simpleButtonContactBG.Size = new System.Drawing.Size(75, 23);
            simpleButtonContactBG.TabIndex = 11;
            simpleButtonContactBG.Text = "CONTACT";
            // 
            // simpleButtonLogin
            // 
            simpleButtonLogin.Appearance.BackColor = System.Drawing.Color.White;
            simpleButtonLogin.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonLogin.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            simpleButtonLogin.Appearance.Options.UseBackColor = true;
            simpleButtonLogin.Appearance.Options.UseFont = true;
            simpleButtonLogin.Location = new System.Drawing.Point(242, 3);
            simpleButtonLogin.Name = "simpleButtonLogin";
            simpleButtonLogin.Size = new System.Drawing.Size(71, 22);
            simpleButtonLogin.TabIndex = 69;
            simpleButtonLogin.Text = "LOGIN";
            // 
            // simpleButtonLoginBG
            // 
            simpleButtonLoginBG.Appearance.BackColor = System.Drawing.Color.Firebrick;
            simpleButtonLoginBG.Appearance.Font = new System.Drawing.Font("Dubai", 8.907216F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonLoginBG.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            simpleButtonLoginBG.Appearance.Options.UseBackColor = true;
            simpleButtonLoginBG.Appearance.Options.UseFont = true;
            simpleButtonLoginBG.Location = new System.Drawing.Point(242, 6);
            simpleButtonLoginBG.Name = "simpleButtonLoginBG";
            simpleButtonLoginBG.Size = new System.Drawing.Size(75, 23);
            simpleButtonLoginBG.TabIndex = 9;
            simpleButtonLoginBG.Text = "LOGIN";
            // 
            // textEditForTab
            // 
            textEditForTab.Location = new System.Drawing.Point(538, 90);
            textEditForTab.Name = "textEditForTab";
            textEditForTab.Size = new System.Drawing.Size(102, 22);
            textEditForTab.TabIndex = 0;
            // 
            // LoginForm
            // 
            Appearance.BackColor = System.Drawing.Color.White;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1158, 649);
            ControlBox = false;
            Controls.Add(panelControlNavbarWhite);
            Controls.Add(simpleButtonClose);
            Controls.Add(panelControlLoginBG);
            Controls.Add(pictureEditBG);
            Controls.Add(textEditForTab);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)panelControlLoginBG).EndInit();
            panelControlLoginBG.ResumeLayout(false);
            panelControlLoginBG.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)checkEditShowPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditUsername.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditBG.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelControlNavbarWhite).EndInit();
            panelControlNavbarWhite.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)textEditForTab.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControlLoginBG;
        private DevExpress.XtraEditors.HyperlinkLabelControl hyperlinkLabelControlForgotPassword;
        private DevExpress.XtraEditors.TextEdit textEditPassword;
        private DevExpress.XtraEditors.TextEdit textEditUsername;
        private DevExpress.XtraEditors.SimpleButton simpleButtonLoginAccount;
        private DevExpress.XtraEditors.LabelControl labelControlExperienceTheMagic;
        private DevExpress.XtraEditors.LabelControl labelControlLogin;
        private DevExpress.XtraEditors.SimpleButton simpleButtonClose;
        private DevExpress.XtraEditors.CheckEdit checkEditShowPassword;
        private DevExpress.XtraEditors.PictureEdit pictureEditBG;
        private DevExpress.XtraEditors.PanelControl panelControlNavbarWhite;
        private DevExpress.XtraEditors.SimpleButton simpleButtonContact;
        private DevExpress.XtraEditors.SimpleButton simpleButtonContactBG;
        private DevExpress.XtraEditors.SimpleButton simpleButtonLogin;
        private DevExpress.XtraEditors.SimpleButton simpleButtonLoginBG;
        private DevExpress.XtraEditors.TextEdit textEditForTab;
    }
}