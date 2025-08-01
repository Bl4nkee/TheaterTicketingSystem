namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class EditManageUsersForm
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
            comboBoxEditIsLocked = new DevExpress.XtraEditors.ComboBoxEdit();
            simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonConfirmSave = new DevExpress.XtraEditors.SimpleButton();
            textEditEmailAddress = new DevExpress.XtraEditors.TextEdit();
            comboBoxEditRole = new DevExpress.XtraEditors.ComboBoxEdit();
            textEditUserName = new DevExpress.XtraEditors.TextEdit();
            textEditMiddleName = new DevExpress.XtraEditors.TextEdit();
            textEditFirstName = new DevExpress.XtraEditors.TextEdit();
            textEditLastName = new DevExpress.XtraEditors.TextEdit();
            spinEditAge = new DevExpress.XtraEditors.SpinEdit();
            comboBoxEditSex = new DevExpress.XtraEditors.ComboBoxEdit();
            panelTop = new System.Windows.Forms.Panel();
            labelControlEditUser = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditIsLocked.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditEmailAddress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditRole.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditUserName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditMiddleName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditFirstName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditLastName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinEditAge.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSex.Properties).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            panelMain.Controls.Add(comboBoxEditIsLocked);
            panelMain.Controls.Add(simpleButtonCancel);
            panelMain.Controls.Add(simpleButtonConfirmSave);
            panelMain.Controls.Add(textEditEmailAddress);
            panelMain.Controls.Add(comboBoxEditRole);
            panelMain.Controls.Add(textEditUserName);
            panelMain.Controls.Add(textEditMiddleName);
            panelMain.Controls.Add(textEditFirstName);
            panelMain.Controls.Add(textEditLastName);
            panelMain.Controls.Add(spinEditAge);
            panelMain.Controls.Add(comboBoxEditSex);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(496, 556);
            panelMain.TabIndex = 0;
            // 
            // comboBoxEditIsLocked
            // 
            comboBoxEditIsLocked.Location = new System.Drawing.Point(269, 278);
            comboBoxEditIsLocked.Name = "comboBoxEditIsLocked";
            comboBoxEditIsLocked.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditIsLocked.Properties.Appearance.Options.UseFont = true;
            comboBoxEditIsLocked.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditIsLocked.Properties.Items.AddRange(new object[] { "lock\t", "unlock\t" });
            comboBoxEditIsLocked.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditIsLocked.Size = new System.Drawing.Size(158, 26);
            comboBoxEditIsLocked.TabIndex = 56;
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
            simpleButtonCancel.Location = new System.Drawing.Point(269, 438);
            simpleButtonCancel.Name = "simpleButtonCancel";
            simpleButtonCancel.Size = new System.Drawing.Size(158, 34);
            simpleButtonCancel.TabIndex = 55;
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
            simpleButtonConfirmSave.Location = new System.Drawing.Point(71, 438);
            simpleButtonConfirmSave.Name = "simpleButtonConfirmSave";
            simpleButtonConfirmSave.Size = new System.Drawing.Size(158, 34);
            simpleButtonConfirmSave.TabIndex = 54;
            simpleButtonConfirmSave.Text = "SAVE";
            simpleButtonConfirmSave.Click += simpleButtonConfirmSave_Click;
            // 
            // textEditEmailAddress
            // 
            textEditEmailAddress.EditValue = "";
            textEditEmailAddress.Location = new System.Drawing.Point(269, 219);
            textEditEmailAddress.Name = "textEditEmailAddress";
            textEditEmailAddress.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditEmailAddress.Properties.Appearance.Options.UseFont = true;
            textEditEmailAddress.Size = new System.Drawing.Size(158, 26);
            textEditEmailAddress.TabIndex = 7;
            // 
            // comboBoxEditRole
            // 
            comboBoxEditRole.Location = new System.Drawing.Point(71, 338);
            comboBoxEditRole.Name = "comboBoxEditRole";
            comboBoxEditRole.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditRole.Properties.Appearance.Options.UseFont = true;
            comboBoxEditRole.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditRole.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditRole.Size = new System.Drawing.Size(158, 26);
            comboBoxEditRole.TabIndex = 11;
            // 
            // textEditUserName
            // 
            textEditUserName.EditValue = "";
            textEditUserName.Location = new System.Drawing.Point(71, 278);
            textEditUserName.Name = "textEditUserName";
            textEditUserName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditUserName.Properties.Appearance.Options.UseFont = true;
            textEditUserName.Size = new System.Drawing.Size(158, 26);
            textEditUserName.TabIndex = 8;
            // 
            // textEditMiddleName
            // 
            textEditMiddleName.EditValue = "";
            textEditMiddleName.Location = new System.Drawing.Point(269, 102);
            textEditMiddleName.Name = "textEditMiddleName";
            textEditMiddleName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditMiddleName.Properties.Appearance.Options.UseFont = true;
            textEditMiddleName.Size = new System.Drawing.Size(158, 26);
            textEditMiddleName.TabIndex = 3;
            // 
            // textEditFirstName
            // 
            textEditFirstName.EditValue = "";
            textEditFirstName.Location = new System.Drawing.Point(71, 102);
            textEditFirstName.Name = "textEditFirstName";
            textEditFirstName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditFirstName.Properties.Appearance.Options.UseFont = true;
            textEditFirstName.Size = new System.Drawing.Size(158, 26);
            textEditFirstName.TabIndex = 2;
            // 
            // textEditLastName
            // 
            textEditLastName.EditValue = "";
            textEditLastName.Location = new System.Drawing.Point(71, 160);
            textEditLastName.Name = "textEditLastName";
            textEditLastName.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditLastName.Properties.Appearance.Options.UseFont = true;
            textEditLastName.Size = new System.Drawing.Size(158, 26);
            textEditLastName.TabIndex = 4;
            // 
            // spinEditAge
            // 
            spinEditAge.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinEditAge.Location = new System.Drawing.Point(269, 160);
            spinEditAge.Name = "spinEditAge";
            spinEditAge.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            spinEditAge.Properties.Appearance.Options.UseFont = true;
            spinEditAge.Properties.Appearance.Options.UseTextOptions = true;
            spinEditAge.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            spinEditAge.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spinEditAge.Properties.IsFloatValue = false;
            spinEditAge.Properties.MaskSettings.Set("mask", "N00");
            spinEditAge.Size = new System.Drawing.Size(158, 26);
            spinEditAge.TabIndex = 5;
            // 
            // comboBoxEditSex
            // 
            comboBoxEditSex.Location = new System.Drawing.Point(71, 219);
            comboBoxEditSex.Name = "comboBoxEditSex";
            comboBoxEditSex.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditSex.Properties.Appearance.Options.UseFont = true;
            comboBoxEditSex.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditSex.Properties.Items.AddRange(new object[] { "Male", "Female", "Transformer" });
            comboBoxEditSex.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditSex.Size = new System.Drawing.Size(158, 26);
            comboBoxEditSex.TabIndex = 6;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(21, 21, 21);
            panelTop.Controls.Add(labelControlEditUser);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(496, 60);
            panelTop.TabIndex = 0;
            // 
            // labelControlEditUser
            // 
            labelControlEditUser.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlEditUser.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlEditUser.Appearance.Font = new System.Drawing.Font("Dubai", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlEditUser.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlEditUser.Appearance.Options.UseBackColor = true;
            labelControlEditUser.Appearance.Options.UseFont = true;
            labelControlEditUser.Appearance.Options.UseForeColor = true;
            labelControlEditUser.Location = new System.Drawing.Point(200, 13);
            labelControlEditUser.Name = "labelControlEditUser";
            labelControlEditUser.Size = new System.Drawing.Size(96, 34);
            labelControlEditUser.TabIndex = 18;
            labelControlEditUser.Text = "EDIT USER";
            // 
            // EditManageUsersForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(496, 556);
            Controls.Add(panelMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "EditManageUsersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "EditManageUsersForm";
            Load += EditManageUsersForm_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)comboBoxEditIsLocked.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditEmailAddress.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditRole.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditUserName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditMiddleName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditFirstName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditLastName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinEditAge.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditSex.Properties).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlEditUser;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonConfirmSave;
        private DevExpress.XtraEditors.TextEdit textEditEmailAddress;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditRole;
        private DevExpress.XtraEditors.TextEdit textEditUserName;
        private DevExpress.XtraEditors.TextEdit textEditMiddleName;
        private DevExpress.XtraEditors.TextEdit textEditFirstName;
        private DevExpress.XtraEditors.TextEdit textEditLastName;
        private DevExpress.XtraEditors.SpinEdit spinEditAge;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditSex;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditIsLocked;
    }
}