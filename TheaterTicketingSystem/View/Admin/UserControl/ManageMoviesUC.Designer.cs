namespace TheaterTicketingSystem.View.Admin.UserControl
{
    partial class ManageMoviesUC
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageMoviesUC));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions2 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject5 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject6 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject7 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject8 = new DevExpress.Utils.SerializableAppearanceObject();
            panelMain = new System.Windows.Forms.Panel();
            gridControlManageMovies = new DevExpress.XtraGrid.GridControl();
            gridViewManageMovies = new DevExpress.XtraGrid.Views.Grid.GridView();
            Title = new DevExpress.XtraGrid.Columns.GridColumn();
            Genre = new DevExpress.XtraGrid.Columns.GridColumn();
            Description = new DevExpress.XtraGrid.Columns.GridColumn();
            Duration = new DevExpress.XtraGrid.Columns.GridColumn();
            Language = new DevExpress.XtraGrid.Columns.GridColumn();
            PosterPath = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemPictureEditPoster = new DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit();
            BannerPath = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemPictureEditBanner = new DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit();
            IsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            AgeRating = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumnActions = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemButtonEditActions = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            panelTop = new System.Windows.Forms.Panel();
            simpleButtonAddMovies = new DevExpress.XtraEditors.SimpleButton();
            labelControlManageMovies = new DevExpress.XtraEditors.LabelControl();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControlManageMovies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageMovies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemPictureEditPoster).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemPictureEditBanner).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Controls.Add(gridControlManageMovies);
            panelMain.Controls.Add(panelTop);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(999, 643);
            panelMain.TabIndex = 0;
            // 
            // gridControlManageMovies
            // 
            gridControlManageMovies.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControlManageMovies.Location = new System.Drawing.Point(0, 92);
            gridControlManageMovies.MainView = gridViewManageMovies;
            gridControlManageMovies.Name = "gridControlManageMovies";
            gridControlManageMovies.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemButtonEditActions, repositoryItemPictureEditPoster, repositoryItemPictureEditBanner });
            gridControlManageMovies.Size = new System.Drawing.Size(999, 551);
            gridControlManageMovies.TabIndex = 3;
            gridControlManageMovies.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewManageMovies });
            // 
            // gridViewManageMovies
            // 
            gridViewManageMovies.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { Title, Genre, Description, Duration, Language, PosterPath, BannerPath, IsActive, AgeRating, gridColumnActions });
            gridViewManageMovies.GridControl = gridControlManageMovies;
            gridViewManageMovies.Name = "gridViewManageMovies";
            gridViewManageMovies.OptionsView.ShowGroupPanel = false;
            gridViewManageMovies.DoubleClick += gridViewManageMovies_DoubleClick;
            // 
            // Title
            // 
            Title.AccessibleName = "Title";
            Title.AppearanceCell.Options.UseFont = true;
            Title.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Title.AppearanceHeader.Options.UseFont = true;
            Title.Caption = "Title";
            Title.FieldName = "Title";
            Title.Name = "Title";
            Title.OptionsColumn.AllowEdit = false;
            Title.OptionsColumn.AllowFocus = false;
            Title.Visible = true;
            Title.VisibleIndex = 0;
            Title.Width = 132;
            // 
            // Genre
            // 
            Genre.AccessibleName = "Genre";
            Genre.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Genre.AppearanceHeader.Options.UseFont = true;
            Genre.Caption = "Genre";
            Genre.FieldName = "Genre";
            Genre.Name = "Genre";
            Genre.OptionsColumn.AllowEdit = false;
            Genre.OptionsColumn.AllowFocus = false;
            Genre.Visible = true;
            Genre.VisibleIndex = 1;
            Genre.Width = 109;
            // 
            // Description
            // 
            Description.AccessibleName = "Description";
            Description.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Description.AppearanceHeader.Options.UseFont = true;
            Description.Caption = "Description";
            Description.FieldName = "Description";
            Description.Name = "Description";
            Description.OptionsColumn.AllowEdit = false;
            Description.OptionsColumn.AllowFocus = false;
            Description.Visible = true;
            Description.VisibleIndex = 2;
            Description.Width = 249;
            // 
            // Duration
            // 
            Duration.AccessibleName = "Duration";
            Duration.AppearanceCell.Options.UseTextOptions = true;
            Duration.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            Duration.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Duration.AppearanceHeader.Options.UseFont = true;
            Duration.Caption = "Duration";
            Duration.FieldName = "DurationText";
            Duration.Name = "Duration";
            Duration.OptionsColumn.AllowEdit = false;
            Duration.OptionsColumn.AllowFocus = false;
            Duration.Visible = true;
            Duration.VisibleIndex = 3;
            Duration.Width = 67;
            // 
            // Language
            // 
            Language.AccessibleName = "Language";
            Language.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            Language.AppearanceHeader.Options.UseFont = true;
            Language.Caption = "Language";
            Language.FieldName = "Language";
            Language.Name = "Language";
            Language.OptionsColumn.AllowEdit = false;
            Language.OptionsColumn.AllowFocus = false;
            Language.Visible = true;
            Language.VisibleIndex = 4;
            Language.Width = 74;
            // 
            // PosterPath
            // 
            PosterPath.AccessibleName = "PosterPath";
            PosterPath.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            PosterPath.AppearanceHeader.Options.UseFont = true;
            PosterPath.Caption = "Poster";
            PosterPath.ColumnEdit = repositoryItemPictureEditPoster;
            PosterPath.FieldName = "PosterImage";
            PosterPath.MaxWidth = 20;
            PosterPath.MinWidth = 50;
            PosterPath.Name = "PosterPath";
            PosterPath.OptionsColumn.AllowEdit = false;
            PosterPath.Visible = true;
            PosterPath.VisibleIndex = 5;
            PosterPath.Width = 50;
            // 
            // repositoryItemPictureEditPoster
            // 
            repositoryItemPictureEditPoster.Name = "repositoryItemPictureEditPoster";
            repositoryItemPictureEditPoster.NullText = "No Image";
            repositoryItemPictureEditPoster.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            // 
            // BannerPath
            // 
            BannerPath.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            BannerPath.AppearanceHeader.Options.UseFont = true;
            BannerPath.Caption = "Banner";
            BannerPath.ColumnEdit = repositoryItemPictureEditBanner;
            BannerPath.FieldName = "BannerImage";
            BannerPath.MaxWidth = 20;
            BannerPath.MinWidth = 50;
            BannerPath.Name = "BannerPath";
            BannerPath.OptionsColumn.AllowEdit = false;
            BannerPath.Visible = true;
            BannerPath.VisibleIndex = 6;
            BannerPath.Width = 50;
            // 
            // repositoryItemPictureEditBanner
            // 
            repositoryItemPictureEditBanner.Name = "repositoryItemPictureEditBanner";
            repositoryItemPictureEditBanner.NullText = "No Image";
            repositoryItemPictureEditBanner.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            // 
            // IsActive
            // 
            IsActive.AccessibleName = "IsActive";
            IsActive.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            IsActive.AppearanceHeader.Options.UseFont = true;
            IsActive.Caption = "IsActive";
            IsActive.FieldName = "IsActive";
            IsActive.Name = "IsActive";
            IsActive.OptionsColumn.AllowEdit = false;
            IsActive.OptionsColumn.AllowFocus = false;
            IsActive.OptionsColumn.AllowSize = false;
            IsActive.Visible = true;
            IsActive.VisibleIndex = 7;
            IsActive.Width = 69;
            // 
            // AgeRating
            // 
            AgeRating.AccessibleName = "AgeRating";
            AgeRating.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            AgeRating.AppearanceHeader.Options.UseFont = true;
            AgeRating.Caption = "Age Rating";
            AgeRating.FieldName = "AgeRating";
            AgeRating.Name = "AgeRating";
            AgeRating.OptionsColumn.AllowEdit = false;
            AgeRating.OptionsColumn.AllowFocus = false;
            AgeRating.Visible = true;
            AgeRating.VisibleIndex = 8;
            AgeRating.Width = 77;
            // 
            // gridColumnActions
            // 
            gridColumnActions.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8.164948F, System.Drawing.FontStyle.Bold);
            gridColumnActions.AppearanceHeader.Options.UseFont = true;
            gridColumnActions.Caption = "Actions";
            gridColumnActions.ColumnEdit = repositoryItemButtonEditActions;
            gridColumnActions.FieldName = "gridColumnActions";
            gridColumnActions.Name = "gridColumnActions";
            gridColumnActions.Visible = true;
            gridColumnActions.VisibleIndex = 9;
            gridColumnActions.Width = 104;
            // 
            // repositoryItemButtonEditActions
            // 
            repositoryItemButtonEditActions.AutoHeight = false;
            editorButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("editorButtonImageOptions1.SvgImage");
            editorButtonImageOptions1.SvgImageSize = new System.Drawing.Size(16, 16);
            editorButtonImageOptions2.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("editorButtonImageOptions2.SvgImage");
            editorButtonImageOptions2.SvgImageSize = new System.Drawing.Size(16, 16);
            repositoryItemButtonEditActions.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "Edit", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions2, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "Delete", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repositoryItemButtonEditActions.Name = "repositoryItemButtonEditActions";
            repositoryItemButtonEditActions.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(37, 37, 37);
            panelTop.Controls.Add(simpleButtonAddMovies);
            panelTop.Controls.Add(labelControlManageMovies);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(999, 92);
            panelTop.TabIndex = 2;
            // 
            // simpleButtonAddMovies
            // 
            simpleButtonAddMovies.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            simpleButtonAddMovies.Appearance.BackColor = System.Drawing.Color.FromArgb(186, 23, 27);
            simpleButtonAddMovies.Appearance.Font = new System.Drawing.Font("Dubai", 9.649484F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            simpleButtonAddMovies.Appearance.Options.UseBackColor = true;
            simpleButtonAddMovies.Appearance.Options.UseFont = true;
            simpleButtonAddMovies.Location = new System.Drawing.Point(811, 30);
            simpleButtonAddMovies.Name = "simpleButtonAddMovies";
            simpleButtonAddMovies.Size = new System.Drawing.Size(118, 32);
            simpleButtonAddMovies.TabIndex = 1;
            simpleButtonAddMovies.Text = "ADD MOVIE";
            simpleButtonAddMovies.Click += simpleButtonAddMovies_Click;
            // 
            // labelControlManageMovies
            // 
            labelControlManageMovies.Anchor = System.Windows.Forms.AnchorStyles.Top;
            labelControlManageMovies.Appearance.Font = new System.Drawing.Font("Dubai", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControlManageMovies.Appearance.ForeColor = System.Drawing.Color.White;
            labelControlManageMovies.Appearance.Options.UseFont = true;
            labelControlManageMovies.Appearance.Options.UseForeColor = true;
            labelControlManageMovies.Location = new System.Drawing.Point(392, 24);
            labelControlManageMovies.Name = "labelControlManageMovies";
            labelControlManageMovies.Size = new System.Drawing.Size(215, 45);
            labelControlManageMovies.TabIndex = 0;
            labelControlManageMovies.Text = "MANAGE MOVIES";
            // 
            // ManageMoviesUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "ManageMoviesUC";
            Size = new System.Drawing.Size(999, 643);
            Load += ManageMovies_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControlManageMovies).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewManageMovies).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemPictureEditPoster).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemPictureEditBanner).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemButtonEditActions).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private DevExpress.XtraGrid.GridControl gridControlManageMovies;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewManageMovies;
        private System.Windows.Forms.Panel panelTop;
        private DevExpress.XtraEditors.LabelControl labelControlManageMovies;
        private DevExpress.XtraEditors.SimpleButton simpleButtonAddMovies;
        private DevExpress.XtraGrid.Columns.GridColumn Title;
        private DevExpress.XtraGrid.Columns.GridColumn Genre;
        private DevExpress.XtraGrid.Columns.GridColumn Description;
        private DevExpress.XtraGrid.Columns.GridColumn Duration;
        private DevExpress.XtraGrid.Columns.GridColumn Language;
        private DevExpress.XtraGrid.Columns.GridColumn PosterPath;
        private DevExpress.XtraGrid.Columns.GridColumn IsActive;
        private DevExpress.XtraGrid.Columns.GridColumn AgeRating;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnActions;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEditActions;
        private DevExpress.XtraGrid.Columns.GridColumn BannerPath;
        private DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit repositoryItemPictureEditPoster;
        private DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit repositoryItemPictureEditBanner;
    }
}
