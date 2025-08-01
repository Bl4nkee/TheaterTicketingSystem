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

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class EditManageUsersForm : DevExpress.XtraEditors.XtraForm
    {
        private User _user;

        public EditManageUsersForm(User user)
        {
            InitializeComponent();
            _user = user;
            this.Load += EditManageUsersForm_Load;
        }

        #region Functions
        private string GetRoleNameByID(int roleId)
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                return conn.QueryFirstOrDefault<string>("SELECT RoleName FROM Roles WHERE RoleID = @ID", new { ID = roleId });
            }
        }

        private int GetRoleIDByName(string roleName)
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                return conn.QueryFirstOrDefault<int>("SELECT RoleID FROM Roles WHERE RoleName = @Name", new { Name = roleName });
            }
        }

        #endregion

        #region Event Handlers
        private void EditManageUsersForm_Load(object sender, EventArgs e)
        {
            
            if (_user != null)
            {
                textEditFirstName.Text = _user.FirstName;
                textEditMiddleName.Text = _user.MiddleName;
                textEditLastName.Text = _user.LastName;
                spinEditAge.EditValue = _user.Age;
                comboBoxEditSex.Text = _user.Sex;
                textEditEmailAddress.Text = _user.EmailAddress;
                textEditUserName.Text = _user.Username;
                comboBoxEditRole.Text = GetRoleNameByID(_user.RoleID);
                comboBoxEditIsLocked.Text = _user.IsLocked ? "Locked" : "Unlocked";
            }
        }

        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            try
            {
                _user.FirstName = textEditFirstName.Text.Trim();
                _user.MiddleName = textEditMiddleName.Text.Trim();
                _user.LastName = textEditLastName.Text.Trim();
                _user.Age = Convert.ToInt32(spinEditAge.EditValue);
                _user.Sex = comboBoxEditSex.Text.Trim();
                _user.EmailAddress = textEditEmailAddress.Text.Trim();
                _user.Username = textEditUserName.Text.Trim();
                _user.RoleID = GetRoleIDByName(comboBoxEditRole.Text.Trim());
                _user.IsLocked = comboBoxEditIsLocked.Text == "Locked";

                 using (var conn = new SqlConnection(new ConnectionString().connectionString))
                                {
                                    string query = @"
                                                 UPDATE Users
                                                 SET FirstName = @FirstName,
                                                     MiddleName = @MiddleName,
                                                     LastName = @LastName,
                                                     Age = @Age,
                                                     Sex = @Sex,
                                                     EmailAddress = @EmailAddress,
                                                     Username = @Username,
                                                     RoleID = @RoleID,
                                                     IsLocked = @IsLocked
                                                 WHERE UserID = @UserID";

                    conn.Execute(query, _user);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Error updating user: " + ex.Message);
            }
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        #endregion





    }
}