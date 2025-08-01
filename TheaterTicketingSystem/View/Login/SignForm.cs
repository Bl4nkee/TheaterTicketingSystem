using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using BCrypt.Net;
using System.Data.SqlClient;
using DevExpress.CodeParser;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using Dapper;


namespace TheaterTicketingSystem.Forms
{
    public partial class SignForm : DevExpress.XtraEditors.XtraForm
    {

        public SignForm()
        {
            InitializeComponent();

            textEditEmailAddress.EditValue = null;
            textEditPassword.EditValue = null;
            textEditUserName.EditValue = null;

            textEditEmailAddress.SetPlaceholder("Email Address");
            textEditPassword.SetPlaceholder("Password");
            textEditUserName.SetPlaceholder("Username");

        }

        #region Functions

        #endregion

        #region Event Handlers

        private void checkEditShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (textEditPassword.Properties.UseSystemPasswordChar)
            {
                textEditPassword.Properties.UseSystemPasswordChar = false;
            }
            else
            {
                textEditPassword.Properties.UseSystemPasswordChar = true;
            }
        }

        private void simpleButtonSignupNextAndContinue_Click(object sender, EventArgs e)
        {
            string fullName = textEditUserName.Text.Trim();
            string email = textEditEmailAddress.Text.Trim();
            string password = textEditPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                XtraMessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // hashing password gamit ang BCrypt for secure storage
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            // ga create ug object gamit and user sa models
            User newUser = new User
            {
                Username = fullName,
                PasswordHash = hashedPassword,
                RoleID = 2,
                IsLocked = false,
                FailedLoginAttempts = 0,
                LastLogin = null,
                EmailAddress = email,
                DateCreated = DateTime.Now // save the current date and time of creation
            };

            // insert user into database using Dapper
            ConnectionString cs = new ConnectionString(); // global setting

            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                conn.Open();
                // icheck if naa ba syay same nga username before i add
                string checkQuery = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
                int count = conn.ExecuteScalar<int>(checkQuery, new { Username = newUser.Username });

                if (count > 0)
                {
                    XtraMessageBox.Show("Username already taken. Please choose a different one.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // define SQL insert statement with parameters
                string insertQuery = @"
                                    INSERT INTO Users
                                    (Username, PasswordHash, RoleID, IsLocked, FailedLoginAttempts, LastLogin, EmailAddress, DateCreated)
                                    VALUES
                                    (@Username, @PasswordHash, @RoleID, @IsLocked, @FailedLoginAttempts, @LastLogin, @EmailAddress, @DateCreated)";

                try
                {
                    // execute the query with Dapper by passing in the user object
                    int rowsAffected = conn.Execute(insertQuery, newUser);

                    // if successful ang pag insert sa row
                    if (rowsAffected > 0)
                    {
                        XtraMessageBox.Show("Signup successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textEditUserName.EditValue = null;
                        textEditEmailAddress.EditValue = null;
                        textEditPassword.EditValue = null;
                    }
                    else
                    {
                        XtraMessageBox.Show("Signup failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void simpleButtonLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void simpleButtonContact_Click(object sender, EventArgs e)
        {
            ContactForm contactForm = new ContactForm();
            contactForm.Show();
            this.Hide();
        }

        private void simpleButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

    }
}