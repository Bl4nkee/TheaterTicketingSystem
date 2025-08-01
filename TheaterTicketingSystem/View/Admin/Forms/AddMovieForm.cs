using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using DevExpress.CodeParser;
using System.Data.SqlClient;
using TheaterTicketingSystem.View.Admin.UserControl;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class AddMovieForm : DevExpress.XtraEditors.XtraForm
    {

        private string posterPath = "";
        private string bannerPath = "";

        private ManageMoviesUC _manageMovies;

        public AddMovieForm()
        {
            InitializeComponent();
            floatingLabel();
        }

        public AddMovieForm(ManageMoviesUC manageMovies)
        {
            InitializeComponent();
            _manageMovies = manageMovies;
            floatingLabel();
        }

        #region Functions
        private void floatingLabel()
        {
            textEditTitle.EditValue = null;
            textEditGenre.EditValue = null;
            textEditDuration.EditValue = null;
            textEditLanguage.EditValue = null;
            comboBoxEditAgeRating.EditValue = null;
            memoEditDescription.EditValue = null;

            textEditTitle.SetPlaceholder("Title");
            textEditGenre.SetPlaceholder("Genre");
            textEditDuration.SetPlaceholder("Duration");
            textEditLanguage.SetPlaceholder("Language");
            comboBoxEditAgeRating.SetPlaceholder("Age Rating");
            memoEditDescription.SetPlaceholder("Description");
        }
        #endregion

        #region Event Handlers
        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        // TODO: Study
        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            try
            {
                string title = textEditTitle.Text.Trim();
                string genre = textEditGenre.Text.Trim();
                string description = memoEditDescription.Text.Trim();
                int duration = Convert.ToInt32(textEditDuration.Text.Trim());
                string language = textEditLanguage.Text.Trim();
                string ageRating = comboBoxEditAgeRating.SelectedItem?.ToString() ?? "";
                bool isActive = checkEditIsActive.Checked;

                // Optional: validate required fields here...

                // Get paths from PictureEdit.Tag
                string posterPath = pictureEditPoster.Tag?.ToString() ?? "";
                string bannerPath = pictureEditBanner.Tag?.ToString() ?? "";

                // Create movie object
                Movie newMovie = new Movie
                {
                    Title = title,
                    Genre = genre,
                    Description = description,
                    Duration = duration,
                    Language = language,
                    PosterPath = posterPath,
                    BannerPath = bannerPath,
                    IsActive = isActive,
                    AgeRating = ageRating
                };

                // Save to database using Dapper
                ConnectionString cs = new ConnectionString();
                using (SqlConnection conn = new SqlConnection(cs.connectionString))
                {
                    string insertQuery = @"
                                        INSERT INTO Movies (Title, Genre, Description, Duration, Language, PosterPath, BannerPath, IsActive, AgeRating)
                                        VALUES (@Title, @Genre, @Description, @Duration, @Language, @PosterPath, @BannerPath, @IsActive, @AgeRating)";

                    int rows = conn.Execute(insertQuery, newMovie);
                    if (rows > 0)
                    {
                        XtraMessageBox.Show("Movie saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // refresh the movie list in ManageMovies
                        _manageMovies?.LoadMovies();

                        this.Close(); // or this.Hide();
                    }
                    else
                    {
                        XtraMessageBox.Show("Failed to save movie.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        #endregion
    }
}