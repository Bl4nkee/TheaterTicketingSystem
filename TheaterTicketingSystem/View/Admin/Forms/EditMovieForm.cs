using Dapper;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.View.Admin.UserControl;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class EditMovieForm : DevExpress.XtraEditors.XtraForm
    {
        // TODO: STUDY
        private Movie _movie;
        private ManageMoviesUC _manageMoviesRef;

        public EditMovieForm(Movie movie, ManageMoviesUC manageMoviesRef)
        {
            InitializeComponent();
            _movie = movie;
            _manageMoviesRef = manageMoviesRef;
            this.Load += EditMovieForm_Load;
        }
        private void EditMovieForm_Load(object sender, EventArgs e)
        {
            textEditTitle.Text = _movie.Title;
            textEditGenre.Text = _movie.Genre;
            textEditDuration.Text = _movie.Duration.ToString();
            textEditLanguage.Text = _movie.Language;
            comboBoxEditAgeRating.Text = _movie.AgeRating;
            memoEditDescription.Text = _movie.Description;
            checkEditIsActive.Checked = _movie.IsActive;

            // Optional: Load PosterPath and BannerPath images if needed
            if (!string.IsNullOrEmpty(_movie.PosterPath) && System.IO.File.Exists(_movie.PosterPath))
            {
                pictureEditPoster.Image = Image.FromFile(_movie.PosterPath);
            }

            if (!string.IsNullOrEmpty(_movie.BannerPath) && System.IO.File.Exists(_movie.BannerPath))
            {
                pictureEditBanner.Image = Image.FromFile(_movie.BannerPath);
            }
        }

        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            // Update movie object
            _movie.Title = textEditTitle.Text.Trim();
            _movie.Genre = textEditGenre.Text.Trim();
            _movie.Description = memoEditDescription.Text.Trim();
            _movie.Duration = int.TryParse(textEditDuration.Text.Trim(), out int dur) ? dur : 0;
            _movie.Language = textEditLanguage.Text.Trim();
            _movie.AgeRating = comboBoxEditAgeRating.Text.Trim();
            _movie.IsActive = checkEditIsActive.Checked;

            // Optional: If you allow users to update PosterPath or BannerPath
            if (pictureEditPoster.Image != null && pictureEditPoster.Tag is string pPath)
                _movie.PosterPath = pPath;

            if (pictureEditBanner.Image != null && pictureEditBanner.Tag is string bPath)
                _movie.BannerPath = bPath;

            // Update in DB using Dapper
            using (SqlConnection conn = new SqlConnection(new ConnectionString().connectionString))
            {
                string query = @"
                                UPDATE Movies SET
                                    Title = @Title,
                                    Genre = @Genre,
                                    Description = @Description,
                                    Duration = @Duration,
                                    Language = @Language,
                                    AgeRating = @AgeRating,
                                    IsActive = @IsActive,
                                    PosterPath = @PosterPath,
                                    BannerPath = @BannerPath
                                WHERE MovieID = @MovieID";

                conn.Execute(query, _movie);
            }

            XtraMessageBox.Show("Movie updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _manageMoviesRef.LoadMovies(); // Refresh grid in ManageMovies
            this.Close();
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simpleButtonBanner_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Banner Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureEditBanner.Image = Image.FromFile(ofd.FileName);
                pictureEditBanner.Tag = ofd.FileName; // store path for database
            }
        }

        private void simpleButtonUploadPoster_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Poster Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureEditPoster.Image = Image.FromFile(ofd.FileName);
                pictureEditPoster.Tag = ofd.FileName; // store path for database
            }
        }
    }
}