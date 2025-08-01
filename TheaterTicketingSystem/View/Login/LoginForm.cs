using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.View.Admin.Forms;
using TheaterTicketingSystem.View.Employee.Form;
using TheaterTicketingSystem.View.Employee.UserControl;
using DevExpress.XtraSplashScreen;
using System.Threading;
using TheaterTicketingSystem.Load;
using System.Threading.Tasks;

namespace TheaterTicketingSystem.Forms
{
    public partial class LoginForm : DevExpress.XtraEditors.XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();

            textEditUsername.EditValue = null;
            textEditPassword.EditValue = null;
            textEditUsername.SetPlaceholder("Username");
            textEditPassword.SetPlaceholder("Password");
        }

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

        private void simpleButtonSignUp_Click(object sender, EventArgs e)
        {
            SignForm signForm = new SignForm();
            signForm.Show();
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

        private async void simpleButtonLoginAccount_Click(object sender, EventArgs e)
        {
            string username = textEditUsername.Text.Trim();
            string password = textEditPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                XtraMessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ConnectionString cs = new ConnectionString();
                using (SqlConnection conn = new SqlConnection(cs.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE Username = @Username";
                    User user = conn.QueryFirstOrDefault<User>(query, new { Username = username });

                    if (user == null)
                    {
                        XtraMessageBox.Show("User not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (user.IsLocked)
                    {
                        XtraMessageBox.Show("Your account is locked. Please contact admin.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                    if (!isPasswordCorrect)
                    {
                        user.FailedLoginAttempts++;

                        if (user.FailedLoginAttempts >= 4)
                        {
                            conn.Execute("UPDATE Users SET IsLocked = 1 WHERE UserID = @UserID", new { user.UserID });
                            XtraMessageBox.Show("Account locked after 3 failed attempts.", "Locked Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            conn.Execute("UPDATE Users SET FailedLoginAttempts = @Attempts WHERE UserID = @UserID",
                                new { Attempts = user.FailedLoginAttempts, user.UserID });

                            XtraMessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        return;
                    }

                    CurrentSession.UserID = user.UserID;
                    CurrentSession.Username = user.Username;
                    CurrentSession.Role = user.RoleID == 1 ? "Admin" : "Employee";

                    SplashScreenManager.ShowForm(this, typeof(SplashScreenStartup), true, true);
                    await Task.Delay(1000); // ensure splash loads

                    conn.Execute("UPDATE Users SET FailedLoginAttempts = 0, LastLogin = @Now WHERE UserID = @UserID",
                                 new { Now = DateTime.Now, UserID = user.UserID });

                    this.Hide();

                    Form dashboard = user.RoleID switch
                    {
                        1 => new AdminDashboardForm(),
                        2 => new EmployeeDashboard(),
                        _ => null
                    };

                    if (dashboard == null)
                    {
                        SplashScreenManager.CloseForm();
                        XtraMessageBox.Show("Unknown role. Contact support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Show();
                        return;
                    }

                    dashboard.Load += (s, args) => SplashScreenManager.CloseForm();
                    dashboard.Show();
                }
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm();
                XtraMessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}