namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class EditMovieForm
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
            panelTop = new System.Windows.Forms.Panel();
            labelControlEditMovie = new DevExpress.XtraEditors.LabelControl();
            textEditForTab = new DevExpress.XtraEditors.TextEdit();
            comboBoxEditAgeRating = new DevExpress.XtraEditors.ComboBoxEdit();
            simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            simpleButtonConfirmSave = new DevExpress.XtraEditors.SimpleButton();
            memoEditDescription = new DevExpress.XtraEditors.MemoEdit();
            simpleButtonBanner = new DevExpress.XtraEditors.SimpleButton();
            labelControlBanner = new DevExpress.XtraEditors.LabelControl();
            pictureEditBanner = new DevExpress.XtraEditors.PictureEdit();
            labelControlPoster = new DevExpress.XtraEditors.LabelControl();
            simpleButtonUploadPoster = new DevExpress.XtraEditors.SimpleButton();
            pictureEditPoster = new DevExpress.XtraEditors.PictureEdit();
            checkEditIsActive = new DevExpress.XtraEditors.CheckEdit();
            textEditLanguage = new DevExpress.XtraEditors.TextEdit();
            textEditDuration = new DevExpress.XtraEditors.TextEdit();
            textEditGenre = new DevExpress.XtraEditors.TextEdit();
            textEditTitle = new DevExpress.XtraEditors.TextEdit();
            panelMain.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)textEditForTab.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditAgeRating.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoEditDescription.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditBanner.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditPoster.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkEditIsActive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditLanguage.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditDuration.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditGenre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textEditTitle.Properties).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.FromArgb(51, 51, 51);
            panelMain.Controls.Add(panelTop);
            panelMain.Controls.Add(comboBoxEditAgeRating);
            panelMain.Controls.Add(simpleButtonCancel);
            panelMain.Controls.Add(simpleButtonConfirmSave);
            panelMain.Controls.Add(memoEditDescription);
            panelMain.Controls.Add(simpleButtonBanner);
            panelMain.Controls.Add(labelControlBanner);
            panelMain.Controls.Add(pictureEditBanner);
            panelMain.Controls.Add(labelControlPoster);
            panelMain.Controls.Add(simpleButtonUploadPoster);
            panelMain.Controls.Add(pictureEditPoster);
            panelMain.Controls.Add(checkEditIsActive);
            panelMain.Controls.Add(textEditLanguage);
            panelMain.Controls.Add(textEditDuration);
            panelMain.Controls.Add(textEditGenre);
            panelMain.Controls.Add(textEditTitle);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(430, 589);
            panelMain.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(21, 21, 21);
            panelTop.Controls.Add(labelControlEditMovie);
            panelTop.Controls.Add(textEditForTab);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(430, 60);
            panelTop.TabIndex = 32;
            // 
            // labelControlEditMovie
            // 
            labelControlEditMovie.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlEditMovie.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlEditMovie.Appearance.Font = new System.Drawing.Font("Dubai", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlEditMovie.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlEditMovie.Appearance.Options.UseBackColor = true;
            labelControlEditMovie.Appearance.Options.UseFont = true;
            labelControlEditMovie.Appearance.Options.UseForeColor = true;
            labelControlEditMovie.Location = new System.Drawing.Point(160, 13);
            labelControlEditMovie.Name = "labelControlEditMovie";
            labelControlEditMovie.Size = new System.Drawing.Size(110, 34);
            labelControlEditMovie.TabIndex = 16;
            labelControlEditMovie.Text = "EDIT MOVIE";
            // 
            // textEditForTab
            // 
            textEditForTab.Location = new System.Drawing.Point(165, 14);
            textEditForTab.Name = "textEditForTab";
            textEditForTab.Size = new System.Drawing.Size(102, 22);
            textEditForTab.TabIndex = 0;
            // 
            // comboBoxEditAgeRating
            // 
            comboBoxEditAgeRating.Location = new System.Drawing.Point(43, 195);
            comboBoxEditAgeRating.Name = "comboBoxEditAgeRating";
            comboBoxEditAgeRating.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            comboBoxEditAgeRating.Properties.Appearance.Options.UseFont = true;
            comboBoxEditAgeRating.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            comboBoxEditAgeRating.Properties.Items.AddRange(new object[] { "G", "PG", "R-13", "R-16", "R-18" });
            comboBoxEditAgeRating.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            comboBoxEditAgeRating.Size = new System.Drawing.Size(158, 26);
            comboBoxEditAgeRating.TabIndex = 47;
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
            simpleButtonCancel.Location = new System.Drawing.Point(232, 508);
            simpleButtonCancel.Name = "simpleButtonCancel";
            simpleButtonCancel.Size = new System.Drawing.Size(158, 34);
            simpleButtonCancel.TabIndex = 46;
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
            simpleButtonConfirmSave.Location = new System.Drawing.Point(43, 508);
            simpleButtonConfirmSave.Name = "simpleButtonConfirmSave";
            simpleButtonConfirmSave.Size = new System.Drawing.Size(158, 34);
            simpleButtonConfirmSave.TabIndex = 45;
            simpleButtonConfirmSave.Text = "SAVE";
            simpleButtonConfirmSave.Click += simpleButtonConfirmSave_Click;
            // 
            // memoEditDescription
            // 
            memoEditDescription.Location = new System.Drawing.Point(43, 391);
            memoEditDescription.Name = "memoEditDescription";
            memoEditDescription.Size = new System.Drawing.Size(158, 70);
            memoEditDescription.TabIndex = 44;
            // 
            // simpleButtonBanner
            // 
            simpleButtonBanner.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            simpleButtonBanner.Appearance.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonBanner.Appearance.Options.UseBackColor = true;
            simpleButtonBanner.Appearance.Options.UseFont = true;
            simpleButtonBanner.Location = new System.Drawing.Point(43, 337);
            simpleButtonBanner.Name = "simpleButtonBanner";
            simpleButtonBanner.Size = new System.Drawing.Size(158, 26);
            simpleButtonBanner.TabIndex = 43;
            simpleButtonBanner.Text = "Upload";
            simpleButtonBanner.Click += simpleButtonBanner_Click;
            // 
            // labelControlBanner
            // 
            labelControlBanner.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlBanner.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlBanner.Appearance.Font = new System.Drawing.Font("Dubai", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelControlBanner.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlBanner.Appearance.Options.UseBackColor = true;
            labelControlBanner.Appearance.Options.UseFont = true;
            labelControlBanner.Appearance.Options.UseForeColor = true;
            labelControlBanner.Location = new System.Drawing.Point(48, 236);
            labelControlBanner.Name = "labelControlBanner";
            labelControlBanner.Size = new System.Drawing.Size(39, 22);
            labelControlBanner.TabIndex = 42;
            labelControlBanner.Text = "Banner";
            // 
            // pictureEditBanner
            // 
            pictureEditBanner.Location = new System.Drawing.Point(43, 258);
            pictureEditBanner.Name = "pictureEditBanner";
            pictureEditBanner.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            pictureEditBanner.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            pictureEditBanner.Size = new System.Drawing.Size(158, 64);
            pictureEditBanner.TabIndex = 41;
            // 
            // labelControlPoster
            // 
            labelControlPoster.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlPoster.Appearance.BackColor = System.Drawing.Color.Transparent;
            labelControlPoster.Appearance.Font = new System.Drawing.Font("Dubai", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelControlPoster.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlPoster.Appearance.Options.UseBackColor = true;
            labelControlPoster.Appearance.Options.UseFont = true;
            labelControlPoster.Appearance.Options.UseForeColor = true;
            labelControlPoster.Location = new System.Drawing.Point(265, 177);
            labelControlPoster.Name = "labelControlPoster";
            labelControlPoster.Size = new System.Drawing.Size(35, 22);
            labelControlPoster.TabIndex = 40;
            labelControlPoster.Text = "Poster";
            // 
            // simpleButtonUploadPoster
            // 
            simpleButtonUploadPoster.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            simpleButtonUploadPoster.Appearance.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonUploadPoster.Appearance.Options.UseBackColor = true;
            simpleButtonUploadPoster.Appearance.Options.UseFont = true;
            simpleButtonUploadPoster.Location = new System.Drawing.Point(261, 337);
            simpleButtonUploadPoster.Name = "simpleButtonUploadPoster";
            simpleButtonUploadPoster.Size = new System.Drawing.Size(101, 26);
            simpleButtonUploadPoster.TabIndex = 39;
            simpleButtonUploadPoster.Text = "Upload";
            simpleButtonUploadPoster.Click += simpleButtonUploadPoster_Click;
            // 
            // pictureEditPoster
            // 
            pictureEditPoster.Location = new System.Drawing.Point(261, 199);
            pictureEditPoster.Name = "pictureEditPoster";
            pictureEditPoster.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            pictureEditPoster.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            pictureEditPoster.Size = new System.Drawing.Size(101, 123);
            pictureEditPoster.TabIndex = 38;
            // 
            // checkEditIsActive
            // 
            checkEditIsActive.Location = new System.Drawing.Point(261, 416);
            checkEditIsActive.Name = "checkEditIsActive";
            checkEditIsActive.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkEditIsActive.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            checkEditIsActive.Properties.Appearance.Options.UseFont = true;
            checkEditIsActive.Properties.Appearance.Options.UseForeColor = true;
            checkEditIsActive.Properties.Caption = "Active Movie";
            checkEditIsActive.Size = new System.Drawing.Size(99, 21);
            checkEditIsActive.TabIndex = 37;
            // 
            // textEditLanguage
            // 
            textEditLanguage.Location = new System.Drawing.Point(232, 145);
            textEditLanguage.Name = "textEditLanguage";
            textEditLanguage.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditLanguage.Properties.Appearance.Options.UseFont = true;
            textEditLanguage.Size = new System.Drawing.Size(158, 26);
            textEditLanguage.TabIndex = 36;
            // 
            // textEditDuration
            // 
            textEditDuration.Location = new System.Drawing.Point(43, 145);
            textEditDuration.Name = "textEditDuration";
            textEditDuration.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditDuration.Properties.Appearance.Options.UseFont = true;
            textEditDuration.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            textEditDuration.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            textEditDuration.Properties.MaskSettings.Set("mask", "d");
            textEditDuration.Size = new System.Drawing.Size(158, 26);
            textEditDuration.TabIndex = 35;
            // 
            // textEditGenre
            // 
            textEditGenre.Location = new System.Drawing.Point(232, 97);
            textEditGenre.Name = "textEditGenre";
            textEditGenre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditGenre.Properties.Appearance.Options.UseFont = true;
            textEditGenre.Size = new System.Drawing.Size(158, 26);
            textEditGenre.TabIndex = 34;
            // 
            // textEditTitle
            // 
            textEditTitle.EditValue = "";
            textEditTitle.Location = new System.Drawing.Point(43, 97);
            textEditTitle.Name = "textEditTitle";
            textEditTitle.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.649485F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textEditTitle.Properties.Appearance.Options.UseFont = true;
            textEditTitle.Size = new System.Drawing.Size(158, 26);
            textEditTitle.TabIndex = 33;
            // 
            // EditMovieForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(430, 589);
            Controls.Add(panelMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "EditMovieForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "EditMovieForm";
            Load += EditMovieForm_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)textEditForTab.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)comboBoxEditAgeRating.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoEditDescription.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditBanner.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureEditPoster.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkEditIsActive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditLanguage.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditDuration.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditGenre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)textEditTitle.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlEditMovie;
        private DevExpress.XtraEditors.TextEdit textEditForTab;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEditAgeRating;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonConfirmSave;
        private DevExpress.XtraEditors.MemoEdit memoEditDescription;
        private DevExpress.XtraEditors.SimpleButton simpleButtonBanner;
        private DevExpress.XtraEditors.LabelControl labelControlBanner;
        private DevExpress.XtraEditors.PictureEdit pictureEditBanner;
        private DevExpress.XtraEditors.LabelControl labelControlPoster;
        private DevExpress.XtraEditors.SimpleButton simpleButtonUploadPoster;
        private DevExpress.XtraEditors.PictureEdit pictureEditPoster;
        private DevExpress.XtraEditors.CheckEdit checkEditIsActive;
        private DevExpress.XtraEditors.TextEdit textEditLanguage;
        private DevExpress.XtraEditors.TextEdit textEditDuration;
        private DevExpress.XtraEditors.TextEdit textEditGenre;
        private DevExpress.XtraEditors.TextEdit textEditTitle;
    }
}