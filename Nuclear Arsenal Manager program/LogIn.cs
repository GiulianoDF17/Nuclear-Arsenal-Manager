using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public partial class LogIn : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SARMS;Integrated Security=True;TrustServerCertificate=True;";
        private string verifiedUserId = string.Empty;

        public LogIn()
        {
            InitializeComponent();
        }

        private void verifyButton_Click(object sender, EventArgs e)
        {
            string id = idTextBox.Text.Trim();
            string hashedPassword = ComputeSha256Hash(passwordTextBox.Text.Trim());
            string clearance = positionComboBox.Text.Trim();

            // Fetch SecurityQuestion as well so we can show it to the user
            string query = @"SELECT UserID, SecurityQuestion
                     FROM STAFF
                     WHERE UserID = @UserID
                       AND PasswordHash = @PasswordHash
                       AND Clearance = @Clearance";

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@UserID", id);
                sqlCommand.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                sqlCommand.Parameters.AddWithValue("@Clearance", clearance);

                try
                {
                    sqlConnection.Open();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        if (sqlDataReader.Read())
                        {
                            verifiedUserId = sqlDataReader["UserID"].ToString();
                            securityQuestionLabel.Text = sqlDataReader["SecurityQuestion"].ToString();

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
            wrongAnswerLabel.Visible = false;

            string hashedSecurityAnswer = ComputeSha256Hash(securityQuestionTexBox.Text.Trim());

            // Check both the UserID and their SecurityAnswerHash
            string query = @"SELECT UserID
                     FROM STAFF
                     WHERE UserID = @UserID
                       AND SecurityAnswerHash = @SecurityAnswerHash";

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
                    MessageBox.Show("Database Error: " + ex.Message);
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
    }
}
