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
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.GlobalSettings; 

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class AddUserForm : DevExpress.XtraEditors.XtraForm
    {
        public event EventHandler UserAdded;
        public AddUserForm()
        {
            InitializeComponent();
            this.Load += AddUserForm_Load;
        }

        #region Functions  
        private void floatingLabel()
        {
            textEditFirstName.EditValue = null;
            textEditMiddleName.EditValue = null;
            textEditLastName.EditValue = null;
            spinEditAge.EditValue = null;
            comboBoxEditSex.EditValue = null;
            textEditEmailAddress.EditValue = null;
            textEditUserName.EditValue = null;
            textEditPassword.EditValue = null;
            comboBoxEditRole.EditValue = null;

            textEditFirstName.SetPlaceholder("First Name");
            textEditMiddleName.SetPlaceholder("Middle Name");
            textEditLastName.SetPlaceholder("Last Name");
            spinEditAge.SetPlaceholder("Age");
            comboBoxEditSex.SetPlaceholder("Sex");
            textEditEmailAddress.SetPlaceholder("Email Address");
            textEditUserName.SetPlaceholder("Username");
            textEditPassword.SetPlaceholder("Password");
            comboBoxEditRole.SetPlaceholder("Role");
        }

        private int GetSelectedRoleID(string roleName)
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                string query = "SELECT RoleID FROM Roles WHERE RoleName = @RoleName";
                return conn.QueryFirstOrDefault<int>(query, new { RoleName = roleName });
            }
        }
        #endregion

        #region Event Handlers
        private void AddUserForm_Load(object sender, EventArgs e)
        {
            floatingLabel();
        }

        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            // TODO: I refresh ang grid after ma add ang user
            try
            {
                string username = textEditUserName.Text.Trim();

                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    // check for duplicate username
                    string checkQuery = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
                    int existingCount = conn.ExecuteScalar<int>(checkQuery, new { Username = username });

                    if (existingCount > 0)
                    {
                        XtraMessageBox.Show("Username already exists. Please choose a different one.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var user = new User
                    {
                        FirstName = textEditFirstName.Text.Trim(),
                        MiddleName = textEditMiddleName.Text.Trim(),
                        LastName = textEditLastName.Text.Trim(),
                        Age = Convert.ToInt32(spinEditAge.EditValue),
                        Sex = comboBoxEditSex.Text.Trim(),
                        EmailAddress = textEditEmailAddress.Text.Trim(),
                        Username = username,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(textEditPassword.Text.Trim()),
                        RoleID = GetSelectedRoleID(comboBoxEditRole.Text.Trim()),
                        DateCreated = DateTime.Now,
                        IsLocked = false,
                        FailedLoginAttempts = 0
                    };  

                    string insertQuery = @"
                                        INSERT INTO Users 
                                            (FirstName, MiddleName, LastName, Age, Sex, EmailAddress, Username, PasswordHash, RoleID, DateCreated, IsLocked, FailedLoginAttempts)
                                        VALUES 
                                            (@FirstName, @MiddleName, @LastName, @Age, @Sex, @EmailAddress, @Username, @PasswordHash, @RoleID, @DateCreated, @IsLocked, @FailedLoginAttempts)";

                    conn.Execute(insertQuery, user);
                }

                XtraMessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UserAdded?.Invoke(this, EventArgs.Empty);
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Error saving user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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