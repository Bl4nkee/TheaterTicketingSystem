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

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class ManageUsersUC : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler UserAdded;
        public ManageUsersUC()
        {
            InitializeComponent();
            this.Load += ManageUsersUC_Load;
            repositoryItemButtonEditActions.ButtonClick += repositoryItemButtonEditActions_ButtonClick;
            LoadUsers();
        }

        #region Functions
        public void LoadUsers()
        {
            ConnectionString cs = new ConnectionString();

            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                try
                {
                    string query = @"
                                    SELECT 
                                        u.UserID,
                                        u.Username,
                                        u.PasswordHash,
                                        u.RoleID,
                                        u.IsLocked,
                                        u.FailedLoginAttempts,
                                        u.LastLogin,
                                        u.EmailAddress,
                                        u.DateCreated,
                                        u.FirstName,
                                        u.MiddleName,
                                        u.LastName,
                                        u.Age,
                                        u.Sex,
                                        r.RoleName
                                    FROM Users u
                                    INNER JOIN Roles r ON u.RoleID = r.RoleID";

                    var users = conn.Query<User>(query).ToList();

                    gridControlManageUsers.DataSource = users;
                    gridViewManageUsers.BestFitColumns();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Failed to load users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteUser(int userId)
        {
            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                conn.Execute("DELETE FROM Users WHERE UserID = @UserID", new { UserID = userId });
            }
        }

        #endregion

        #region Event Handlers
        private void ManageUsersUC_Load(object sender, EventArgs e)
        {
        }

        private void simpleButtonAddUser_Click(object sender, EventArgs e)
        {
            AddUserForm addUserForm = new AddUserForm();
            addUserForm.ShowDialog();

        }

        private void repositoryItemButtonEditActions_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var user = gridViewManageUsers.GetRow(gridViewManageUsers.FocusedRowHandle) as User;
            if (user == null) return;

            if (e.Button.Index == 0) // Edit button
            {
                EditManageUsersForm editManageUsersForm = new EditManageUsersForm(user);
                editManageUsersForm.ShowDialog();

                if (editManageUsersForm.DialogResult == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            else if (e.Button.Index == 1) // Delete button
            {
                DialogResult result = XtraMessageBox.Show($"Are you sure you want to delete user '{user.Username}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DeleteUser(user.UserID);
                    LoadUsers();
                }
            }
        }
        #endregion

        // TODO: STUDY
        private void gridViewManageUsers_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "IsLocked")
            {
                e.DisplayText = string.Empty; // hide default true/false
            }
        }
        // TODO: STUDY
        private void gridViewManageUsers_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {

        }
    }
}

