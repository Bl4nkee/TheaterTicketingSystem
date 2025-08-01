namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class ManageUsersUC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageUsersUC));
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
            gridControlManageUsers = new DevExpress.XtraGrid.GridControl();
            gridViewManageUsers = new DevExpress.XtraGrid.Views.Grid.GridView();
            FullName = new DevExpress.XtraGrid.Columns.GridColumn();
            Age = new DevExpress.XtraGrid.Columns.GridColumn();
            Sex = new DevExpress.XtraGrid.Columns.GridColumn();
            Username = new DevExpress.XtraGrid.Columns.GridColumn();
            RoleID = new DevExpress.XtraGrid.Columns.GridColumn();
            IsLocked = new DevExpress.XtraGrid.Columns.GridColumn();
            EmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            Actions = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemButtonEditActions = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            panelTop = new System.Windows.Forms.Panel();
            simpleButtonAddUser = new DevExpress.XtraEditors.SimpleButton();
            labelControlManageUsers = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControlManageUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(gridControlManageUsers);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(999, 643);
            panelMain.TabIndex = 0;
            // 
            // gridControlManageUsers
            // 
            gridControlManageUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlManageUsers.Location = new System.Drawing.Point(0, 92);
            gridControlManageUsers.MainView = gridViewManageUsers;
            gridControlManageUsers.Name = "gridControlManageUsers";
            gridControlManageUsers.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemButtonEditActions });
            gridControlManageUsers.Size = new System.Drawing.Size(999, 551);
            gridControlManageUsers.TabIndex = 1;
            gridControlManageUsers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewManageUsers });
            // 
            // gridViewManageUsers
            // 
            gridViewManageUsers.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { FullName, Age, Sex, Username, RoleID, IsLocked, EmailAddress, Actions });
            gridViewManageUsers.GridControl = gridControlManageUsers;
            gridViewManageUsers.Name = "gridViewManageUsers";
            gridViewManageUsers.OptionsView.ShowGroupPanel = false;
            gridViewManageUsers.CustomDrawCell += gridViewManageUsers_CustomDrawCell;
            gridViewManageUsers.CustomColumnDisplayText += gridViewManageUsers_CustomColumnDisplayText;
            // 
            // FullName
            // 
            FullName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            FullName.AppearanceHeader.Options.UseFont = true;
            FullName.Caption = "Name";
            FullName.FieldName = "FullName";
            FullName.Name = "FullName";
            FullName.OptionsColumn.AllowEdit = false;
            FullName.OptionsColumn.AllowFocus = false;
            FullName.Visible = true;
            FullName.VisibleIndex = 0;
            FullName.Width = 76;
            // 
            // Age
            // 
            Age.AppearanceCell.Options.UseTextOptions = true;
            Age.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            Age.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Age.AppearanceHeader.Options.UseFont = true;
            Age.Caption = "Age";
            Age.FieldName = "Age";
            Age.Name = "Age";
            Age.OptionsColumn.AllowEdit = false;
            Age.OptionsColumn.AllowFocus = false;
            Age.Visible = true;
            Age.VisibleIndex = 5;
            Age.Width = 76;
            // 
            // Sex
            // 
            Sex.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Sex.AppearanceHeader.Options.UseFont = true;
            Sex.Caption = "Sex";
            Sex.FieldName = "Sex";
            Sex.Name = "Sex";
            Sex.OptionsColumn.AllowEdit = false;
            Sex.OptionsColumn.AllowFocus = false;
            Sex.Visible = true;
            Sex.VisibleIndex = 6;
            Sex.Width = 76;
            // 
            // Username
            // 
            Username.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Username.AppearanceHeader.Options.UseFont = true;
            Username.Caption = "Username";
            Username.FieldName = "Username";
            Username.Name = "Username";
            Username.OptionsColumn.AllowEdit = false;
            Username.OptionsColumn.AllowFocus = false;
            Username.Visible = true;
            Username.VisibleIndex = 1;
            Username.Width = 76;
            // 
            // RoleID
            // 
            RoleID.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            RoleID.AppearanceHeader.Options.UseFont = true;
            RoleID.Caption = "Role";
            RoleID.FieldName = "RoleName";
            RoleID.Name = "RoleID";
            RoleID.OptionsColumn.AllowEdit = false;
            RoleID.OptionsColumn.AllowFocus = false;
            RoleID.Visible = true;
            RoleID.VisibleIndex = 2;
            RoleID.Width = 76;
            // 
            // IsLocked
            // 
            IsLocked.AppearanceCell.Options.UseTextOptions = true;
            IsLocked.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            IsLocked.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            IsLocked.AppearanceHeader.Options.UseFont = true;
            IsLocked.Caption = "Lock Status";
            IsLocked.FieldName = "IsLocked";
            IsLocked.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            IsLocked.Name = "IsLocked";
            IsLocked.OptionsColumn.AllowEdit = false;
            IsLocked.OptionsColumn.AllowFocus = false;
            IsLocked.OptionsColumn.ReadOnly = true;
            IsLocked.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            IsLocked.Visible = true;
            IsLocked.VisibleIndex = 3;
            IsLocked.Width = 76;
            // 
            // EmailAddress
            // 
            EmailAddress.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            EmailAddress.AppearanceHeader.Options.UseFont = true;
            EmailAddress.Caption = "Email Address";
            EmailAddress.FieldName = "EmailAddress";
            EmailAddress.Name = "EmailAddress";
            EmailAddress.OptionsColumn.AllowEdit = false;
            EmailAddress.OptionsColumn.AllowFocus = false;
            EmailAddress.Visible = true;
            EmailAddress.VisibleIndex = 4;
            EmailAddress.Width = 76;
            // 
            // Actions
            // 
            Actions.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Actions.AppearanceHeader.Options.UseFont = true;
            Actions.Caption = "Actions";
            Actions.ColumnEdit = repositoryItemButtonEditActions;
            Actions.FieldName = "Actions";
            Actions.Name = "Actions";
            Actions.Visible = true;
            Actions.VisibleIndex = 7;
            Actions.Width = 76;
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
            panelTop.BackColor = System.Drawing.Color.FromArgb(36, 36, 36);
            panelTop.Controls.Add(simpleButtonAddUser);
            panelTop.Controls.Add(labelControlManageUsers);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(999, 92);
            panelTop.TabIndex = 0;
            // 
            // simpleButtonAddUser
            // 
            simpleButtonAddUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            simpleButtonAddUser.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            simpleButtonAddUser.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonAddUser.Appearance.Options.UseBackColor = true;
            simpleButtonAddUser.Appearance.Options.UseFont = true;
            simpleButtonAddUser.Location = new System.Drawing.Point(821, 30);
            simpleButtonAddUser.Name = "simpleButtonAddUser";
            simpleButtonAddUser.Size = new System.Drawing.Size(118, 32);
            simpleButtonAddUser.TabIndex = 2;
            simpleButtonAddUser.Text = "ADD USER";
            simpleButtonAddUser.Click += simpleButtonAddUser_Click;
            // 
            // labelControlManageUsers
            // 
            labelControlManageUsers.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlManageUsers.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlManageUsers.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlManageUsers.Appearance.Options.UseFont = true;
            labelControlManageUsers.Appearance.Options.UseForeColor = true;
            labelControlManageUsers.Location = new System.Drawing.Point(401, 24);
            labelControlManageUsers.Name = "labelControlManageUsers";
            labelControlManageUsers.Size = new System.Drawing.Size(196, 45);
            labelControlManageUsers.TabIndex = 1;
            labelControlManageUsers.Text = "MANAGE USERS";
            // 
            // ManageUsersUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "ManageUsersUC";
            Size = new System.Drawing.Size(999, 643);
            Load += ManageUsersUC_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControlManageUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlManageUsers;
        private DevExpress.XtraGrid.GridControl gridControlManageUsers;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewManageUsers;
        private DevExpress.XtraGrid.Columns.GridColumn FullName;
        private DevExpress.XtraGrid.Columns.GridColumn Age;
        private DevExpress.XtraGrid.Columns.GridColumn Sex;
        private DevExpress.XtraGrid.Columns.GridColumn Username;
        private DevExpress.XtraGrid.Columns.GridColumn RoleID;
        private DevExpress.XtraGrid.Columns.GridColumn IsLocked;
        private DevExpress.XtraGrid.Columns.GridColumn EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn Actions;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEditActions;
        private DevExpress.XtraEditors.SimpleButton simpleButtonAddUser;
    }
}
