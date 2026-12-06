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

namespace Nuclear_Arsenal_Manager_program
{
    public partial class Dashboard : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SARMS;Integrated Security=True;TrustServerCertificate=True;";

        private const string Administrator = "ADMINISTRATOR";
        private const string SiteDirector = "SITE DIRECTOR";
        private const string Regular = "REGULAR";
        private const string AllStatuses = "ALL STATUSES";

        private bool loadingSites = false;

        public PersonnelRecord NewRecord { get; set; }

        public Dashboard(PersonnelRecord newRecord)
        {
            InitializeComponent();
            NewRecord = newRecord;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            welcomeLabel.Text = "WELCOME, " + NewRecord.FullName.ToUpper();

            bool canSendRequests = NewRecord.Clearance != Administrator;
            newRequestLabel.Visible = canSendRequests;
            newRequestTextBox.Visible = canSendRequests;
            submitRequestButton.Visible = canSendRequests;

            bool canReview = NewRecord.Clearance != Regular;
            reviewLabel.Visible = canReview;
            approveButton.Visible = canReview;
            rejectButton.Visible = canReview;

            inventoryStatusComboBox.SelectedIndex = 0;

            LoadSites();
            LoadCommunications();
        }

        private void profileButton_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile(NewRecord);
            profile.Show();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
        }

        private DataTable RunQuery(string query, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
                {
                    sqlCommand.Parameters.AddRange(parameters);
                    sqlDataAdapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return table;
        }

        private void WriteAuditLog(SqlConnection sqlConnection, SqlTransaction transaction, string action, string table)
        {
            string query = @"INSERT INTO AUDITLOG (StaffID, ActionTaken, TableAffected)
                             VALUES (@StaffID, @ActionTaken, @TableAffected)";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection, transaction))
            {
                sqlCommand.Parameters.AddWithValue("@StaffID", NewRecord.StaffId);
                sqlCommand.Parameters.AddWithValue("@ActionTaken", action);
                sqlCommand.Parameters.AddWithValue("@TableAffected", table);
                sqlCommand.ExecuteNonQuery();
            }
        }

        private object MySiteId()
        {
            return NewRecord.SiteId.HasValue ? (object)NewRecord.SiteId.Value : DBNull.Value;
        }

        private void LoadSites()
        {
            string query = @"SELECT s.SiteID, s.SiteName AS [Site], s.Region, s.Capacity,
                                    s.SecurityLevel AS [Security Level], COUNT(a.AssetID) AS [Assets]
                             FROM SITES s
                             LEFT JOIN ASSETS a ON a.CurrentSiteID = s.SiteID
                             WHERE @IsAdministrator = 1 OR s.SiteID = @SiteID
                             GROUP BY s.SiteID, s.SiteName, s.Region, s.Capacity, s.SecurityLevel
                             ORDER BY s.SiteName";

            DataTable sites = RunQuery(query,
                new SqlParameter("@IsAdministrator", NewRecord.Clearance == Administrator ? 1 : 0),
                new SqlParameter("@SiteID", MySiteId()));

            loadingSites = true;
            sitesDataGridView.DataSource = sites;
            if (sitesDataGridView.Columns.Contains("SiteID"))
            {
                sitesDataGridView.Columns["SiteID"].Visible = false;
            }
            loadingSites = false;

            int rowToSelect = 0;
            for (int i = 0; i < sites.Rows.Count; i++)
            {
                if (NewRecord.SiteId.HasValue && Convert.ToInt32(sites.Rows[i]["SiteID"]) == NewRecord.SiteId.Value)
                {
                    rowToSelect = i;
                }
            }

            if (sitesDataGridView.Rows.Count > 0)
            {
                sitesDataGridView.ClearSelection();
                sitesDataGridView.Rows[rowToSelect].Selected = true;
                sitesDataGridView.CurrentCell = sitesDataGridView.Rows[rowToSelect].Cells["Site"];
            }

            LoadInventory();
        }

        private void sitesDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadingSites)
            {
                LoadInventory();
            }
        }

        private void inventoryStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void refreshSitesButton_Click(object sender, EventArgs e)
        {
            LoadSites();
        }

        private void LoadInventory()
        {
            if (sitesDataGridView.CurrentRow == null)
            {
                inventoryLabel.Text = "INVENTORY";
                inventoryDataGridView.DataSource = null;
                inventorySummaryLabel.Text = "NO SITE ASSIGNED";
                return;
            }

            DataGridViewRow siteRow = sitesDataGridView.CurrentRow;
            int siteId = Convert.ToInt32(siteRow.Cells["SiteID"].Value);
            string siteName = siteRow.Cells["Site"].Value.ToString();
            string capacity = siteRow.Cells["Capacity"].Value.ToString();

            inventoryLabel.Text = "INVENTORY: " + siteName.ToUpper();

            string status = inventoryStatusComboBox.Text;
            object statusFilter = (status == "" || status == AllStatuses) ? (object)DBNull.Value : status;

            string query = @"SELECT SerialNumber AS [Serial Number], AssetName AS [Name], Category, Status
                             FROM ASSETS
                             WHERE CurrentSiteID = @SiteID
                               AND (@Status IS NULL OR Status = @Status)
                             ORDER BY SerialNumber";

            SqlParameter statusParameter = new SqlParameter("@Status", SqlDbType.NVarChar, 50);
            statusParameter.Value = statusFilter;

            DataTable assets = RunQuery(query, new SqlParameter("@SiteID", siteId), statusParameter);
            inventoryDataGridView.DataSource = assets;

            var countsByStatus = assets.AsEnumerable()
                .GroupBy(row => row["Status"].ToString())
                .Select(group => group.Key.ToUpper() + ": " + group.Count());

            string summary = assets.Rows.Count + (assets.Rows.Count == 1 ? " ASSET" : " ASSETS") + "  |  CAPACITY " + capacity;

            if (assets.Rows.Count > 0)
            {
                summary += "  |  " + string.Join(", ", countsByStatus);
            }
            inventorySummaryLabel.Text = summary;
        }

        private void LoadCommunications()
        {
            LoadRequests();
            LoadReports();
        }

        private void refreshCommunicationsButton_Click(object sender, EventArgs e)
        {
            LoadCommunications();
        }

        private void LoadRequests()
        {
            string query = @"SELECT r.RequestID AS [ID], s.FullName AS [From], s.Clearance AS [Position], r.RequestText AS [Request], r.Status, r.DateSubmitted AS [Submitted], r.StaffID AS RequesterStaffID, s.SiteID AS RequesterSiteID
                 FROM REQUESTS r
                 JOIN STAFF s ON s.StaffID = r.StaffID
                 WHERE @Clearance = 'ADMINISTRATOR' OR r.StaffID = @StaffID OR (@Clearance = 'SITE DIRECTOR' AND s.SiteID = @SiteID AND s.Clearance = 'REGULAR')
                 ORDER BY r.DateSubmitted DESC";

            DataTable requests = RunQuery(query,
                new SqlParameter("@Clearance", NewRecord.Clearance),
                new SqlParameter("@StaffID", NewRecord.StaffId),
                new SqlParameter("@SiteID", MySiteId()));

            requestsDataGridView.DataSource = requests;

            foreach (string hidden in new[] { "RequesterStaffID", "RequesterSiteID" })
            {
                if (requestsDataGridView.Columns.Contains(hidden))
                {
                    requestsDataGridView.Columns[hidden].Visible = false;
                }
            }

            if (requestsDataGridView.Columns.Contains("ID"))
            {
                requestsDataGridView.Columns["ID"].FillWeight = 30;
                requestsDataGridView.Columns["Request"].FillWeight = 250;
            }

            requestsDataGridView.ClearSelection();
            UpdateReviewButtons();
        }

        private void LoadReports()
        {
            string query = @"SELECT l.ActionTimestamp AS [Time], s.FullName AS [Staff], l.ActionTaken AS [Action]
                 FROM AUDITLOG l
                 JOIN STAFF s ON s.StaffID = l.StaffID
                 WHERE @Clearance = 'ADMINISTRATOR' OR l.StaffID = @StaffID OR (@Clearance = 'SITE DIRECTOR' AND s.SiteID = @SiteID)
                 ORDER BY l.ActionTimestamp DESC";

            reportsDataGridView.DataSource = RunQuery(query,
                new SqlParameter("@Clearance", NewRecord.Clearance),
                new SqlParameter("@StaffID", NewRecord.StaffId),
                new SqlParameter("@SiteID", MySiteId()));

            if (reportsDataGridView.Columns.Contains("Action"))
            {
                reportsDataGridView.Columns["Action"].FillWeight = 200;
            }
        }

        private void submitRequestButton_Click(object sender, EventArgs e)
        {
            string requestText = newRequestTextBox.Text.Trim();

            if (requestText.Length < 10)
            {
                MessageBox.Show("Please describe your request in at least 10 characters.", "New Request",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestText.Length > 1000)
            {
                MessageBox.Show("Requests can be at most 1000 characters.", "New Request",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    using (SqlTransaction transaction = sqlConnection.BeginTransaction())
                    {
                        string query = @"INSERT INTO REQUESTS (StaffID, RequestText, Status, DateSubmitted)
                                         OUTPUT INSERTED.RequestID
                                         VALUES (@StaffID, @RequestText, 'Pending', GETDATE())";

                        int requestId;
                        using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection, transaction))
                        {
                            sqlCommand.Parameters.AddWithValue("@StaffID", NewRecord.StaffId);
                            sqlCommand.Parameters.AddWithValue("@RequestText", requestText);
                            requestId = (int)sqlCommand.ExecuteScalar();
                        }

                        WriteAuditLog(sqlConnection, transaction, "Submitted request #" + requestId, "REQUESTS");
                        transaction.Commit();
                    }
                }

                newRequestTextBox.Clear();
                string sentTo = NewRecord.Clearance == SiteDirector ? "the administrator" : "your site director";
                MessageBox.Show("Your request was sent to " + sentTo + ".", "New Request", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCommunications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void requestsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateReviewButtons();
        }

        private void UpdateReviewButtons()
        {
            bool canReview = CanReviewSelectedRequest();
            approveButton.Enabled = canReview;
            rejectButton.Enabled = canReview;
        }

        private bool CanReviewSelectedRequest()
        {
            if (requestsDataGridView.SelectedRows.Count == 0)
            {
                return false;
            }

            DataGridViewRow row = requestsDataGridView.SelectedRows[0];

            if (row.Cells["Status"].Value.ToString() != "Pending")
            {
                return false;
            }

            if (Convert.ToInt32(row.Cells["RequesterStaffID"].Value) == NewRecord.StaffId)
            {
                return false;
            }

            if (NewRecord.Clearance == Administrator)
            {
                return true;
            }

            if (NewRecord.Clearance == SiteDirector)
            {
                object requesterSite = row.Cells["RequesterSiteID"].Value;
                return row.Cells["Position"].Value.ToString() == Regular &&
                       requesterSite != DBNull.Value &&
                       NewRecord.SiteId.HasValue &&
                       Convert.ToInt32(requesterSite) == NewRecord.SiteId.Value;
            }

            return false;
        }

        private void approveButton_Click(object sender, EventArgs e)
        {
            ReviewSelectedRequest("Approved");
        }

        private void rejectButton_Click(object sender, EventArgs e)
        {
            ReviewSelectedRequest("Rejected");
        }

        private void ReviewSelectedRequest(string newStatus)
        {
            if (!CanReviewSelectedRequest())
            {
                return;
            }

            int requestId = Convert.ToInt32(requestsDataGridView.SelectedRows[0].Cells["ID"].Value);

            DialogResult answer = MessageBox.Show(
                (newStatus == "Approved" ? "Approve" : "Reject") + " request #" + requestId + "?", "Review Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    using (SqlTransaction transaction = sqlConnection.BeginTransaction())
                    {
                        string query = @"UPDATE REQUESTS
                                         SET Status = @Status, DateReviewed = GETDATE()
                                         WHERE RequestID = @RequestID AND Status = 'Pending'";

                        int rowsChanged;
                        using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection, transaction))
                        {
                            sqlCommand.Parameters.AddWithValue("@Status", newStatus);
                            sqlCommand.Parameters.AddWithValue("@RequestID", requestId);
                            rowsChanged = sqlCommand.ExecuteNonQuery();
                        }

                        if (rowsChanged == 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("This request was already reviewed.", "Review Request",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            WriteAuditLog(sqlConnection, transaction, newStatus + " request #" + requestId, "REQUESTS");
                            transaction.Commit();
                        }
                    }
                }

                LoadCommunications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}