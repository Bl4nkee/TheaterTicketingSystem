namespace TheaterTicketingSystem.View.Admin.Forms
{
    partial class ImageViewerForm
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
            pictureEditViewer = new DevExpress.XtraEditors.PictureEdit();
            ((System.ComponentModel.ISupportInitialize)pictureEditViewer.Properties).BeginInit();
            SuspendLayout();
            // 
            // pictureEditViewer
            // 
            pictureEditViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureEditViewer.Location = new System.Drawing.Point(0, 0);
            pictureEditViewer.Name = "pictureEditViewer";
            pictureEditViewer.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            pictureEditViewer.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            pictureEditViewer.Size = new System.Drawing.Size(869, 535);
            pictureEditViewer.TabIndex = 0;
            // 
            // ImageViewerForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(869, 535);
            Controls.Add(pictureEditViewer);
            Name = "ImageViewerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureEditViewer.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PictureEdit pictureEditViewer;
    }
}