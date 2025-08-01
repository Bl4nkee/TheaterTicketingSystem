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
using System.Data.SqlClient;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using DevExpress.CodeParser;
using TheaterTicketingSystem.View.Admin.Forms;
using System.IO;

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class ManageMoviesUC : DevExpress.XtraEditors.XtraUserControl
    {
        public ManageMoviesUC()
        {
            InitializeComponent();
            this.Load += ManageMovies_Load;
        }

        #region Functions
        // TODO: study kay mao ni ang pag refresh after sa pag add
        public void LoadMovies()
        {

            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                try
                {
                    string query = @"
                                    SELECT MovieID, Title, Genre, Description, Duration, Language, PosterPath, BannerPath, IsActive, AgeRating
                                    FROM Movies";
                    List<Movie> movies = conn.Query<Movie>(query).ToList();

                    gridControlManageMovies.DataSource = movies;
                    gridViewManageMovies.BestFitColumns();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Failed to load movies: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteMovie(int movieId)
        {
            try
            {
                ConnectionString cs = new ConnectionString();
                using (SqlConnection conn = new SqlConnection(cs.connectionString))
                {
                    string query = "DELETE FROM Movies WHERE MovieID = @MovieID";
                    conn.Execute(query, new { MovieID = movieId });
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Failed to delete movie: " + ex.Message);
            }
        }
        #endregion

        #region Event Handlers
        private void ManageMovies_Load(object sender, EventArgs e)
        {
            LoadMovies();
            gridViewManageMovies.DoubleClick -= gridViewManageMovies_DoubleClick;
            gridViewManageMovies.DoubleClick += gridViewManageMovies_DoubleClick;

            repositoryItemButtonEditActions.ButtonClick -= repositoryItemButtonEditActions_ButtonClick;
            repositoryItemButtonEditActions.ButtonClick += repositoryItemButtonEditActions_ButtonClick;

        }

        private void simpleButtonAddMovies_Click(object sender, EventArgs e)
        {
            AddMovieForm addMovieForm = new AddMovieForm(this);
            addMovieForm.ShowDialog();
        }

        private void repositoryItemButtonEditActions_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var movie = gridViewManageMovies.GetRow(gridViewManageMovies.FocusedRowHandle) as Movie;
            if (movie == null) return;

            if (e.Button.Index == 0) // First button: Edit
            {
                EditMovieForm editMovieForm = new EditMovieForm(movie, this);
                editMovieForm.ShowDialog();
            }
            else if (e.Button.Index == 1) // Second button: Delete
            {
                DialogResult result = XtraMessageBox.Show($"Are you sure you want to delete '{movie.Title}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DeleteMovie(movie.MovieID);
                    LoadMovies(); // Refresh your grid after deletion
                }
            }
        }
        #endregion

        private void gridViewManageMovies_DoubleClick(object sender, EventArgs e)
        {
            var hitInfo = gridViewManageMovies.CalcHitInfo(gridControlManageMovies.PointToClient(Control.MousePosition));
            if (!hitInfo.InRowCell) return;

            var column = hitInfo.Column;
            var movie = gridViewManageMovies.GetRow(hitInfo.RowHandle) as Movie;

            if (movie == null) return;

            string imagePath = null;

            if (column.FieldName == "PosterImage")
                imagePath = movie.PosterPath;
            else if (column.FieldName == "BannerImage")
                imagePath = movie.BannerPath;

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                ImageViewerForm viewer = new ImageViewerForm(imagePath);
                viewer.ShowDialog();
            }
            else
            {
                XtraMessageBox.Show("Image not found or path is empty.");
            }
        }
    }
}
