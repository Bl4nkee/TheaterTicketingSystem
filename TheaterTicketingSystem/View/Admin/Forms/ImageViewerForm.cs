using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class ImageViewerForm : DevExpress.XtraEditors.XtraForm
    {
        public ImageViewerForm(string imagePath)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                pictureEditViewer.Image = Image.FromFile(imagePath);
            }
        }
    }
}