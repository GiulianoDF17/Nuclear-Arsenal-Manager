using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public partial class LogIn : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SARMS;Integrated Security=True;TrustServerCertificate=True;";
        private int verifiedStaffId;
        private string verifiedUserId = string.Empty;
        private string englishQuestion = string.Empty;

        // Reference of the PersonnelRecord
        public PersonnelRecord NewRecord {  get; set; }

        public LogIn(PersonnelRecord personnelRecord)
        {
            InitializeComponent();
            NewRecord = personnelRecord;

            string current = System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            languageComboBox.SelectedIndex = current == "fr" ? 1 : current == "es" ? 2 : 0;
        }

        private void verifyButton_Click(object sender, EventArgs e)
        {
            string userId = idTextBox.Text.Trim();
            string hashedPassword = ComputeSha256Hash(passwordTextBox.Text.Trim());
            string clearance = positionComboBox.Text.Trim();

            // Fetch SecurityQuestion as well so we can show it to the user
            string query = @"SELECT StaffID, UserID, SecurityQuestion
                                FROM STAFF
                                WHERE UserID = @UserID
                                AND PasswordHash = @PasswordHash
                                AND Clearance = @Clearance";

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@UserID", userId);
                sqlCommand.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                sqlCommand.Parameters.AddWithValue("@Clearance", clearance);

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        if (sqlDataReader.Read())
                        {
                            verifiedStaffId = Convert.ToInt32(sqlDataReader["StaffID"]);
                            verifiedUserId = sqlDataReader["UserID"].ToString();
                            englishQuestion = sqlDataReader["SecurityQuestion"].ToString().Trim();
                            MessageBox.Show("[" + englishQuestion + "]\n" + System.Threading.Thread.CurrentThread.CurrentUICulture.Name + "\n" + SecurityQuestions.Translate(englishQuestion));

                            wrongInfoLabel.Visible = false;
                            securityQuestionLabel.Visible = true;
                            securityQuestionTexBox.Visible = true;
                            logInButton.Visible = true;
                        }
                        else
                        {
                            wrongInfoLabel.Visible = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void logInButton_Click(object sender, EventArgs e)
        {
            string securityAnswer = securityQuestionTexBox.Text.Trim();
            string hashedSecurityAnswer = ComputeSha256Hash(securityQuestionTexBox.Text.Trim());

            // Check both the UserID and their SecurityAnswerHash
            string query = @"SELECT s.StaffID, s.UserID, s.FullName, s.Clearance, s.SecurityQuestion, s.SiteID, st.SiteName
                                FROM STAFF s
                                LEFT JOIN SITES st ON s.SiteID = st.SiteID
                                WHERE UserID = @UserID
                                AND SecurityAnswerHash = @SecurityAnswerHash"; // Get all the info for PersonnelRecord

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@UserID", verifiedUserId);
                sqlCommand.Parameters.AddWithValue("@SecurityAnswerHash", hashedSecurityAnswer);

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        if (sqlDataReader.Read())
                        {
                            // Get the data for PersonnelRecord
                            int staffId = Convert.ToInt32(sqlDataReader["StaffID"]);
                            string userId = sqlDataReader["UserID"].ToString();
                            string fullName = sqlDataReader["FullName"].ToString();
                            string clearance = sqlDataReader["Clearance"].ToString();
                            string securityQuestion = sqlDataReader["SecurityQuestion"].ToString();

                            int? siteId = sqlDataReader["SiteID"] == DBNull.Value ? (int?)null : Convert.ToInt32(sqlDataReader["SiteID"]);
                            string siteName = sqlDataReader["SiteName"] == DBNull.Value ? null : sqlDataReader["SiteName"].ToString();

                            // Set up the user's credentials
                            NewRecord.StaffId = staffId;
                            NewRecord.UserId = userId;
                            NewRecord.FullName = fullName;
                            NewRecord.Clearance = clearance;
                            NewRecord.SecurityQuestion = securityQuestion;
                            NewRecord.SiteId = siteId;
                            NewRecord.SiteName = siteName;

                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            wrongAnswerLabel.Visible = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.GetType().Name + "\n\n" +
                        ex.Message + "\n\n" +
                        ex.StackTrace);
                }
            }
        }

        // Hashes the user's inputted credentials
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // SQL Server HASHBYTES with VARCHAR uses ASCII/UTF8 bytes
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    // "X2" formats each byte as uppercase hex to match SQL CONVERT(..., 2)
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }

        private void languageComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string[] codes = { "en", "fr", "es" };
            System.Threading.Thread.CurrentThread.CurrentUICulture =
                new System.Globalization.CultureInfo(codes[languageComboBox.SelectedIndex]);

            ChangeLanguage();
        }

        // Changes the text on the form without closing it
        // Changes the text, position and size of everything without closing the form
        private void ChangeLanguage()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(LogIn));

            float scaleX = 1, scaleY = 1;
            if (resources.GetObject("$this.AutoScaleDimensions") is SizeF design)
            {
                scaleX = this.CurrentAutoScaleDimensions.Width / design.Width;
                scaleY = this.CurrentAutoScaleDimensions.Height / design.Height;
            }

            this.SuspendLayout();

            foreach (Control control in this.Controls)
            {
                bool keepText = control is TextBox || control is ComboBox || control == securityQuestionLabel;
                string text = resources.GetString(control.Name + ".Text");
                if (!keepText && text != null)
                {
                    control.Text = text;
                }

                if (resources.GetObject(control.Name + ".Size") is Size size)
                {
                    control.Size = new Size((int)(size.Width * scaleX), (int)(size.Height * scaleY));
                }

                if (resources.GetObject(control.Name + ".Location") is Point point)
                {
                    control.Location = new Point((int)(point.X * scaleX), (int)(point.Y * scaleY));
                }
            }

            if (englishQuestion != "")
            {
                securityQuestionLabel.Text = SecurityQuestions.Translate(englishQuestion);
            }

            this.ResumeLayout();
        }
    }
}
