using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public partial class SignUp : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SARMS;Integrated Security=True;TrustServerCertificate=True;";

        // Filled in after a successful sign up so the log in form can pre-fill the ID and position
        public string CreatedUserId { get; private set; } = string.Empty;
        public string CreatedClearance { get; private set; } = string.Empty;

        public SignUp()
        {
            InitializeComponent();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {
            LoadSites();
        }

        // Fills the site drop-down with the sites from the SITES table
        private void LoadSites()
        {
            string query = "SELECT SiteID, SiteName FROM SITES ORDER BY SiteName";

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(query, sqlConnection))
                {
                    DataTable sites = new DataTable();
                    sqlDataAdapter.Fill(sites);

                    siteComboBox.DisplayMember = "SiteName";
                    siteComboBox.ValueMember = "SiteID";
                    siteComboBox.DataSource = sites;
                    siteComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        // Administrators are not tied to a site, so the site drop-down is turned off for them
        private void positionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isAdministrator = positionComboBox.Text == "ADMINISTRATOR";
            siteComboBox.Enabled = !isAdministrator;

            if (isAdministrator)
            {
                siteComboBox.SelectedIndex = -1;
            }
        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            errorLabel.Visible = false;

            string fullName = Regex.Replace(fullNameTextBox.Text.Trim(), @"\s+", " ");
            string password = passwordTextBox.Text.Trim();
            string confirmPassword = confirmPasswordTextBox.Text.Trim();
            string clearance = positionComboBox.Text.Trim();
            string securityQuestion = securityQuestionComboBox.Text.Trim();
            string securityAnswer = securityAnswerTextBox.Text.Trim();

            string error = ValidateInput(fullName, password, confirmPassword, clearance, securityQuestion, securityAnswer);
            if (error != null)
            {
                ShowError(error);
                return;
            }

            object siteId = DBNull.Value;
            if (clearance != "ADMINISTRATOR")
            {
                siteId = siteComboBox.SelectedValue;
            }

            try
            {
                string newUserId = CreateStaff(fullName, ComputeSha256Hash(password), clearance,
                                               securityQuestion, ComputeSha256Hash(securityAnswer), siteId);

                if (newUserId == null)
                {
                    // CreateStaff already showed the reason
                    return;
                }

                CreatedUserId = newUserId;
                CreatedClearance = clearance;

                MessageBox.Show("Account created.\n\nYour ID is: " + newUserId +
                                "\n\nWrite it down. You will need it to log in.",
                                "Sign Up Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        // Returns an error message, or null when every field is valid
        private string ValidateInput(string fullName, string password, string confirmPassword,
                                     string clearance, string securityQuestion, string securityAnswer)
        {
            if (fullName == "" || password == "" || confirmPassword == "" || clearance == "" ||
                securityQuestion == "" || securityAnswer == "")
            {
                return "ALL FIELDS ARE REQUIRED";
            }

            // Full name: letters, spaces, hyphens and apostrophes, first and last name
            if (fullName.Length > 100 || !Regex.IsMatch(fullName, @"^[\p{L}][\p{L}'\-]*( [\p{L}][\p{L}'\-]*)+$"))
            {
                return "ENTER A FIRST AND LAST NAME (LETTERS ONLY)";
            }

            // Password strength
            if (password.Length < 8)
            {
                return "PASSWORD MUST BE AT LEAST 8 CHARACTERS";
            }
            if (password.Length > 64)
            {
                return "PASSWORD MUST BE 64 CHARACTERS OR LESS";
            }
            if (!Regex.IsMatch(password, "[A-Z]") || !Regex.IsMatch(password, "[a-z]") ||
                !Regex.IsMatch(password, "[0-9]") || !Regex.IsMatch(password, "[^a-zA-Z0-9]"))
            {
                return "PASSWORD NEEDS AN UPPERCASE, A LOWERCASE, A NUMBER AND A SYMBOL";
            }
            if (password != confirmPassword)
            {
                return "PASSWORDS DO NOT MATCH";
            }

            // Position must be one of the drop-down choices
            if (clearance != "REGULAR" && clearance != "SITE DIRECTOR" && clearance != "ADMINISTRATOR")
            {
                return "CHOOSE A POSITION";
            }

            // Everyone except the administrator must belong to a site
            if (clearance != "ADMINISTRATOR" && siteComboBox.SelectedValue == null)
            {
                return "CHOOSE A SITE";
            }

            if (securityQuestionComboBox.SelectedIndex < 0)
            {
                return "CHOOSE A SECURITY QUESTION";
            }

            if (securityAnswer.Length < 2 || securityAnswer.Length > 100)
            {
                return "SECURITY ANSWER MUST BE 2 TO 100 CHARACTERS";
            }

            return null;
        }

        // Adds the new staff member and returns their generated UserID (null if it was refused)
        private string CreateStaff(string fullName, string passwordHash, string clearance,
                                   string securityQuestion, string securityAnswerHash, object siteId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();

                // A transaction so two people signing up at once can't get the same ID
                using (SqlTransaction transaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable))
                {
                    // Each site can only have one site director
                    if (clearance == "SITE DIRECTOR")
                    {
                        string directorQuery = @"SELECT COUNT(*) FROM STAFF WITH (UPDLOCK, HOLDLOCK)
                                                 WHERE Clearance = 'SITE DIRECTOR' AND SiteID = @SiteID";

                        using (SqlCommand directorCommand = new SqlCommand(directorQuery, sqlConnection, transaction))
                        {
                            directorCommand.Parameters.AddWithValue("@SiteID", siteId);

                            if ((int)directorCommand.ExecuteScalar() > 0)
                            {
                                transaction.Rollback();
                                ShowError("THIS SITE ALREADY HAS A SITE DIRECTOR");
                                return null;
                            }
                        }
                    }

                    // IDs follow the existing pattern: ADM-001, DIR-001, STF-001...
                    string prefix = clearance == "ADMINISTRATOR" ? "ADM" : clearance == "SITE DIRECTOR" ? "DIR" : "STF";

                    string nextNumberQuery = @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(UserID, 5, 10) AS INT)), 0) + 1
                                               FROM STAFF WITH (UPDLOCK, HOLDLOCK)
                                               WHERE UserID LIKE @Prefix + '-%'";

                    int nextNumber;
                    using (SqlCommand nextNumberCommand = new SqlCommand(nextNumberQuery, sqlConnection, transaction))
                    {
                        nextNumberCommand.Parameters.AddWithValue("@Prefix", prefix);
                        nextNumber = (int)nextNumberCommand.ExecuteScalar();
                    }

                    string newUserId = prefix + "-" + nextNumber.ToString("D3");

                    string insertQuery = @"INSERT INTO STAFF (UserID, PasswordHash, FullName, Clearance, SecurityQuestion, SecurityAnswerHash, SiteID)
                                           OUTPUT INSERTED.StaffID
                                           VALUES (@UserID, @PasswordHash, @FullName, @Clearance, @SecurityQuestion, @SecurityAnswerHash, @SiteID)";

                    int newStaffId;
                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, sqlConnection, transaction))
                    {
                        insertCommand.Parameters.AddWithValue("@UserID", newUserId);
                        insertCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        insertCommand.Parameters.AddWithValue("@FullName", fullName);
                        insertCommand.Parameters.AddWithValue("@Clearance", clearance);
                        insertCommand.Parameters.AddWithValue("@SecurityQuestion", securityQuestion);
                        insertCommand.Parameters.AddWithValue("@SecurityAnswerHash", securityAnswerHash);
                        insertCommand.Parameters.AddWithValue("@SiteID", siteId);

                        newStaffId = (int)insertCommand.ExecuteScalar();
                    }

                    // Record the new account in the audit log
                    string auditQuery = @"INSERT INTO AUDITLOG (StaffID, ActionTaken, TableAffected)
                                          VALUES (@StaffID, 'Account created (sign up)', 'STAFF')";

                    using (SqlCommand auditCommand = new SqlCommand(auditQuery, sqlConnection, transaction))
                    {
                        auditCommand.Parameters.AddWithValue("@StaffID", newStaffId);
                        auditCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return newUserId;
                }
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.Visible = true;
        }

        // Same hashing as the log in form so the new account can log in right away
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }
    }
}