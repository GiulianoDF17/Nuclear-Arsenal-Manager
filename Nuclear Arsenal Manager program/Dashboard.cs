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
        private bool loadingOperations = false;

        public PersonnelRecord NewRecord { get; set; }

        public Dashboard(PersonnelRecord newRecord)
        {
            InitializeComponent();
            NewRecord = newRecord;

            string current = System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            languageComboBox.SelectedIndex = current == "fr" ? 1 : current == "es" ? 2 : 0;

            DataGridView[] grids = { sitesDataGridView, inventoryDataGridView, requestsDataGridView, reportsDataGridView,
                                     transfersDataGridView, operationsAssetsDataGridView, personnelDataGridView };
            foreach (DataGridView grid in grids)
            {
                grid.DataBindingComplete += TranslateHeaders;
                grid.CellFormatting += TranslateCell;
            }
        }

        private readonly string[] inventoryStatuses = { AllStatuses, "Active", "In Storage", "In Transit", "Under Maintenance", "Decommissioned" };
        private readonly string[] newStatuses = { "Active", "In Storage", "Under Maintenance", "Decommissioned" };

        private void languageComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string[] codes = { "en", "fr", "es" };
            System.Threading.Thread.CurrentThread.CurrentUICulture =
                new System.Globalization.CultureInfo(codes[languageComboBox.SelectedIndex]);

            TranslateForm();
            LoadSites();
            LoadCommunications();
            LoadOperations();

            foreach (Profile profile in Application.OpenForms.OfType<Profile>())
            {
                profile.ChangeLanguage();
            }
        }

        private void TranslateForm()
        {
            Translations.Apply(this);
            welcomeLabel.Text = Translations.Get("WELCOME, {0}", NewRecord.FullName.ToUpper());

            FillStatuses(inventoryStatusComboBox, inventoryStatuses);
            FillStatuses(newStatusComboBox, newStatuses);
        }

        private void FillStatuses(ComboBox comboBox, string[] statuses)
        {
            int index = Math.Max(comboBox.SelectedIndex, 0);

            comboBox.Items.Clear();
            foreach (string status in statuses)
            {
                comboBox.Items.Add(Translations.Get(status));
            }

            comboBox.SelectedIndex = index;
        }

        private void TranslateHeaders(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn column in ((DataGridView)sender).Columns)
            {
                column.HeaderText = Translations.Get(column.Name);
            }
        }
        private void TranslateCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string column = ((DataGridView)sender).Columns[e.ColumnIndex].Name;

            if (e.Value is string && (column == "Status" || column == "Position" || column == "Category" || column == "Open Transfer"))
            {
                e.Value = Translations.Get(e.Value.ToString());
                e.FormattingApplied = true;
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            TranslateForm();

            bool canSendRequests = NewRecord.Clearance != Administrator;
            newRequestLabel.Visible = canSendRequests;
            newRequestTextBox.Visible = canSendRequests;
            submitRequestButton.Visible = canSendRequests;

            bool canReview = NewRecord.Clearance != Regular;
            reviewLabel.Visible = canReview;
            approveButton.Visible = canReview;
            rejectButton.Visible = canReview;

            LoadSites();
            LoadCommunications();
            SetUpOperations();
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
                MessageBox.Show(Translations.Get("Database Error: ") + ex.Message);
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
                inventoryLabel.Text = Translations.Get("INVENTORY");
                inventoryDataGridView.DataSource = null;
                inventorySummaryLabel.Text = Translations.Get("NO SITE ASSIGNED");
                return;
            }

            DataGridViewRow siteRow = sitesDataGridView.CurrentRow;
            int siteId = Convert.ToInt32(siteRow.Cells["SiteID"].Value);
            string siteName = siteRow.Cells["Site"].Value.ToString();
            string capacity = siteRow.Cells["Capacity"].Value.ToString();

            inventoryLabel.Text = Translations.Get("INVENTORY: {0}", siteName.ToUpper());

            int statusIndex = inventoryStatusComboBox.SelectedIndex;
            object statusFilter = statusIndex <= 0 ? (object)DBNull.Value : inventoryStatuses[statusIndex];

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
                .Select(group => Translations.Get(group.Key).ToUpper() + ": " + group.Count());

            string summary = Translations.Get(assets.Rows.Count == 1 ? "{0} ASSET" : "{0} ASSETS", assets.Rows.Count)
                + "  |  " + Translations.Get("CAPACITY {0}", capacity);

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
                MessageBox.Show(Translations.Get("Please describe your request in at least 10 characters."), Translations.Get("New Request"),
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestText.Length > 1000)
            {
                MessageBox.Show(Translations.Get("Requests can be at most 1000 characters."), Translations.Get("New Request"),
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
                string sentMessage = NewRecord.Clearance == SiteDirector ? "Your request was sent to the administrator." : "Your request was sent to your site director.";
                MessageBox.Show(Translations.Get(sentMessage), Translations.Get("New Request"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCommunications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Translations.Get("Database Error: ") + ex.Message);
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
                Translations.Get(newStatus == "Approved" ? "Approve request #{0}?" : "Reject request #{0}?", requestId), Translations.Get("Review Request"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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
                            MessageBox.Show(Translations.Get("This request was already reviewed."), Translations.Get("Review Request"),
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
                MessageBox.Show(Translations.Get("Database Error: ") + ex.Message);
            }
        }

        //OPERATIONS TAB

        private bool IsAdministrator()
        {
            return NewRecord.Clearance == Administrator;
        }

        private void SetUpOperations()
        {
            // Regular staff can only see the general site information
            bool canManage = NewRecord.Clearance != Regular;
            panel2.Visible = canManage;
            actionCenterTabControl.Visible = canManage;
            actionCenterLabel.Visible = canManage;

            // Two-person rule: site directors request transfers, the administrator reviews them
            approveTransferButton.Visible = IsAdministrator();
            rejectTransferButton.Visible = IsAdministrator();
            transferToLabel.Visible = !IsAdministrator();
            destinationComboBox.Visible = !IsAdministrator();
            requestTransferButton.Visible = !IsAdministrator();

            newStatusComboBox.SelectedIndex = 0;

            string query = @"SELECT SiteID, SiteName
                             FROM SITES
                             WHERE @IsAdministrator = 1 OR SiteID = @SiteID
                             ORDER BY SiteName";

            DataTable sites = RunQuery(query,
                new SqlParameter("@IsAdministrator", IsAdministrator() ? 1 : 0),
                new SqlParameter("@SiteID", MySiteId()));

            loadingOperations = true;
            FillComboBox(operationsSiteComboBox, sites, "SiteName", "SiteID");
            operationsSiteComboBox.Enabled = sites.Rows.Count > 1;
            loadingOperations = false;

            LoadOperations();
        }

        private void FillComboBox(ComboBox comboBox, DataTable table, string displayColumn, string valueColumn)
        {
            comboBox.DataSource = null;

            if (table.Columns.Contains(valueColumn))
            {
                comboBox.DisplayMember = displayColumn;
                comboBox.ValueMember = valueColumn;
                comboBox.DataSource = table;
            }
        }

        private int? SelectedId(ComboBox comboBox)
        {
            return comboBox.SelectedValue == null ? (int?)null : Convert.ToInt32(comboBox.SelectedValue);
        }

        private DataGridViewRow SelectedRow(DataGridView dataGridView)
        {
            return dataGridView.SelectedRows.Count == 0 ? null : dataGridView.SelectedRows[0];
        }

        private void HideColumns(DataGridView dataGridView, params string[] columns)
        {
            foreach (string column in columns)
            {
                if (dataGridView.Columns.Contains(column))
                {
                    dataGridView.Columns[column].Visible = false;
                }
            }
        }

        private void operationsSiteComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loadingOperations)
            {
                LoadOperations();
            }
        }

        private void refreshOperationsButton_Click(object sender, EventArgs e)
        {
            LoadOperations();
        }

        private void LoadOperations()
        {
            int? siteId = SelectedId(operationsSiteComboBox);

            if (!siteId.HasValue)
            {
                siteRegionLabel.Text = Translations.Get("NO SITE ASSIGNED");
                siteSecurityLabel.Text = "";
                siteCapacityLabel.Text = "";
                siteIncomingLabel.Text = "";
                siteDirectorLabel.Text = "";
                sitePersonnelLabel.Text = "";
                UpdateOperationsButtons();
                return;
            }

            LoadSiteInformation(siteId.Value);

            if (NewRecord.Clearance != Regular)
            {
                LoadTransfers(siteId.Value);
                LoadOperationsAssets(siteId.Value);
                LoadPersonnel(siteId.Value);
            }

            UpdateOperationsButtons();
        }

        private void LoadSiteInformation(int siteId)
        {
            string query = @"SELECT s.Region, s.Capacity, s.SecurityLevel,
                                    (SELECT COUNT(*) FROM ASSETS a WHERE a.CurrentSiteID = s.SiteID) AS AssetCount,
                                    (SELECT COUNT(*) FROM STAFF p WHERE p.SiteID = s.SiteID) AS StaffCount,
                                    (SELECT COUNT(*) FROM TRANSFERS t WHERE t.ToSiteID = s.SiteID AND t.TransferStatus = 'Approved') AS IncomingCount
                             FROM SITES s
                             WHERE s.SiteID = @SiteID";

            DataTable site = RunQuery(query, new SqlParameter("@SiteID", siteId));

            if (site.Rows.Count == 0)
            {
                return;
            }

            DataTable directors = RunQuery("SELECT FullName FROM STAFF WHERE SiteID = @SiteID AND Clearance = 'SITE DIRECTOR' ORDER BY FullName",
                new SqlParameter("@SiteID", siteId));

            string directorNames = string.Join(", ", directors.AsEnumerable().Select(director => director["FullName"].ToString()));

            DataRow row = site.Rows[0];
            siteRegionLabel.Text = Translations.Get("REGION: {0}", row["Region"]);
            siteSecurityLabel.Text = Translations.Get("SECURITY LEVEL: {0}", row["SecurityLevel"]);
            siteCapacityLabel.Text = Translations.Get("CAPACITY: {0} / {1} USED", row["AssetCount"], row["Capacity"]);
            siteIncomingLabel.Text = Translations.Get("INCOMING ASSETS: {0}", row["IncomingCount"]);
            siteDirectorLabel.Text = Translations.Get("DIRECTOR: {0}", directorNames == "" ? Translations.Get("NONE") : directorNames);
            sitePersonnelLabel.Text = Translations.Get("PERSONNEL: {0}", row["StaffCount"]);
        }

        private void LoadTransfers(int siteId)
        {
            string query = @"SELECT t.TransferID AS [ID], a.SerialNumber AS [Asset], f.SiteName AS [From], d.SiteName AS [To], t.TransferStatus AS [Status], t.AssetID, t.ToSiteID, t.RequesterID
                             FROM TRANSFERS t
                             JOIN ASSETS a ON a.AssetID = t.AssetID
                             JOIN SITES f ON f.SiteID = t.FromSiteID
                             JOIN SITES d ON d.SiteID = t.ToSiteID
                             WHERE t.FromSiteID = @SiteID OR t.ToSiteID = @SiteID
                             ORDER BY CASE t.TransferStatus WHEN 'Pending' THEN 1 WHEN 'Approved' THEN 2 ELSE 3 END, t.RequestDate DESC";

            transfersDataGridView.DataSource = RunQuery(query, new SqlParameter("@SiteID", siteId));
            HideColumns(transfersDataGridView, "AssetID", "ToSiteID", "RequesterID");

            if (transfersDataGridView.Columns.Contains("ID"))
            {
                transfersDataGridView.Columns["ID"].FillWeight = 35;
            }

            transfersDataGridView.ClearSelection();
        }

        private void LoadOperationsAssets(int siteId)
        {
            string query = @"SELECT a.AssetID, a.SerialNumber AS [Serial Number], a.AssetName AS [Name], a.Category, a.Status,
                                    CASE WHEN EXISTS (SELECT 1 FROM TRANSFERS t
                                                      WHERE t.AssetID = a.AssetID AND t.TransferStatus IN ('Pending', 'Approved'))
                                         THEN 'Yes' ELSE 'No' END AS [Open Transfer]
                             FROM ASSETS a
                             WHERE a.CurrentSiteID = @SiteID
                             ORDER BY a.SerialNumber";

            operationsAssetsDataGridView.DataSource = RunQuery(query, new SqlParameter("@SiteID", siteId));
            HideColumns(operationsAssetsDataGridView, "AssetID");
            operationsAssetsDataGridView.ClearSelection();

            FillComboBox(destinationComboBox,
                RunQuery("SELECT SiteID, SiteName FROM SITES WHERE SiteID <> @SiteID ORDER BY SiteName", new SqlParameter("@SiteID", siteId)),
                "SiteName", "SiteID");
        }

        private void LoadPersonnel(int siteId)
        {
            string query = @"SELECT StaffID, UserID AS [ID], FullName AS [Full Name], Clearance AS [Position]
                             FROM STAFF
                             WHERE SiteID = @SiteID
                             ORDER BY Clearance DESC, FullName";

            personnelDataGridView.DataSource = RunQuery(query, new SqlParameter("@SiteID", siteId));
            HideColumns(personnelDataGridView, "StaffID");
            personnelDataGridView.ClearSelection();

            // The administrator can move anyone here. Site directors can only take in regular staff without a site
            string availableQuery = @"SELECT p.StaffID, p.UserID, p.FullName, s.SiteName
                                      FROM STAFF p
                                      LEFT JOIN SITES s ON s.SiteID = p.SiteID
                                      WHERE (@IsAdministrator = 1 AND p.Clearance <> 'ADMINISTRATOR' AND (p.SiteID IS NULL OR p.SiteID <> @SiteID))
                                         OR (@IsAdministrator = 0 AND p.Clearance = 'REGULAR' AND p.SiteID IS NULL)
                                      ORDER BY p.FullName";

            DataTable available = RunQuery(availableQuery,
                new SqlParameter("@IsAdministrator", IsAdministrator() ? 1 : 0),
                new SqlParameter("@SiteID", siteId));

            available.Columns.Add("Display", typeof(string));
            foreach (DataRow row in available.Rows)
            {
                string currentSite = row["SiteName"] == DBNull.Value ? Translations.Get("No site") : row["SiteName"].ToString();
                row["Display"] = row["FullName"] + " (" + row["UserID"] + ", " + currentSite + ")";
            }

            FillComboBox(assignStaffComboBox, available, "Display", "StaffID");
        }

        private void transfersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateOperationsButtons();
        }

        private void operationsAssetsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateOperationsButtons();
        }

        private void personnelDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateOperationsButtons();
        }

        private void UpdateOperationsButtons()
        {
            DataGridViewRow transfer = SelectedRow(transfersDataGridView);
            string transferStatus = transfer == null ? "" : transfer.Cells["Status"].Value.ToString();

            bool canReview = IsAdministrator() && transferStatus == "Pending" &&
                             Convert.ToInt32(transfer.Cells["RequesterID"].Value) != NewRecord.StaffId;
            approveTransferButton.Enabled = canReview;
            rejectTransferButton.Enabled = canReview;

            // Only the site that receives the asset (or the administrator) can confirm that it arrived
            completeTransferButton.Enabled = transferStatus == "Approved" &&
                (IsAdministrator() || Convert.ToInt32(transfer.Cells["ToSiteID"].Value) == NewRecord.SiteId);

            DataGridViewRow asset = SelectedRow(operationsAssetsDataGridView);
            bool assetIsFree = asset != null && asset.Cells["Open Transfer"].Value.ToString() == "No";
            updateStatusButton.Enabled = assetIsFree;
            requestTransferButton.Enabled = assetIsFree && asset.Cells["Status"].Value.ToString() != "Decommissioned";

            DataGridViewRow employee = SelectedRow(personnelDataGridView);
            removeStaffButton.Enabled = employee != null &&
                (IsAdministrator() || employee.Cells["Position"].Value.ToString() == Regular);
            assignStaffButton.Enabled = assignStaffComboBox.Items.Count > 0;
        }

        private bool Confirm(string question, string title)
        {
            return MessageBox.Show(question, Translations.Get(title), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Runs the queries and the audit log entry in one transaction.
        // Each query must change exactly one row, otherwise everything is cancelled.
        private void RunOperation(string[] queries, string action, string table, string failureMessage, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    using (SqlTransaction transaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        bool succeeded = true;

                        foreach (string query in queries)
                        {
                            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection, transaction))
                            {
                                // A parameter can only belong to one command, so each command gets copies
                                foreach (SqlParameter parameter in parameters)
                                {
                                    sqlCommand.Parameters.Add((SqlParameter)((ICloneable)parameter).Clone());
                                }

                                if (sqlCommand.ExecuteNonQuery() != 1)
                                {
                                    succeeded = false;
                                    break;
                                }
                            }
                        }

                        if (succeeded)
                        {
                            // ActionTaken is a VARCHAR(100)
                            WriteAuditLog(sqlConnection, transaction, action.Length > 100 ? action.Substring(0, 100) : action, table);
                            transaction.Commit();
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show(Translations.Get(failureMessage), Translations.Get("Operations"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Translations.Get("Database Error: ") + ex.Message);
            }

            // The other tabs show the same data
            LoadSites();
            LoadCommunications();
            LoadOperations();
        }

        private void updateStatusButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow asset = SelectedRow(operationsAssetsDataGridView);
            if (asset == null)
            {
                return;
            }

            string serialNumber = asset.Cells["Serial Number"].Value.ToString();
            string oldStatus = asset.Cells["Status"].Value.ToString();
            string newStatus = newStatuses[newStatusComboBox.SelectedIndex];

            if (oldStatus == newStatus)
            {
                MessageBox.Show(Translations.Get("{0} already has this status.", serialNumber), Translations.Get("Change Status"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!Confirm(Translations.Get("Change {0} from {1} to {2}?", serialNumber, Translations.Get(oldStatus), Translations.Get(newStatus)), "Change Status"))
            {
                return;
            }

            string query = @"UPDATE ASSETS
                             SET Status = @NewStatus
                             WHERE AssetID = @AssetID AND CurrentSiteID = @SiteID
                               AND NOT EXISTS (SELECT 1 FROM TRANSFERS t
                                               WHERE t.AssetID = @AssetID AND t.TransferStatus IN ('Pending', 'Approved'))";

            RunOperation(new[] { query }, "Asset " + serialNumber + ": " + oldStatus + " > " + newStatus, "ASSETS",
                "This asset was moved or has an open transfer.",
                new SqlParameter("@NewStatus", newStatus),
                new SqlParameter("@AssetID", Convert.ToInt32(asset.Cells["AssetID"].Value)),
                new SqlParameter("@SiteID", SelectedId(operationsSiteComboBox).Value));
        }

        private void requestTransferButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow asset = SelectedRow(operationsAssetsDataGridView);
            int? destinationId = SelectedId(destinationComboBox);
            if (asset == null || !destinationId.HasValue || NewRecord.Clearance != SiteDirector)
            {
                return;
            }

            string serialNumber = asset.Cells["Serial Number"].Value.ToString();
            string destination = destinationComboBox.Text;

            if (!Confirm(Translations.Get("Request the transfer of {0} to {1}?", serialNumber, destination), "Request Transfer"))
            {
                return;
            }

            string query = @"INSERT INTO TRANSFERS (AssetID, FromSiteID, ToSiteID, RequesterID)
                             SELECT a.AssetID, a.CurrentSiteID, @ToSiteID, @StaffID
                             FROM ASSETS a
                             WHERE a.AssetID = @AssetID AND a.CurrentSiteID = @SiteID AND a.Status <> 'Decommissioned'
                               AND NOT EXISTS (SELECT 1 FROM TRANSFERS t
                                               WHERE t.AssetID = a.AssetID AND t.TransferStatus IN ('Pending', 'Approved'))";

            RunOperation(new[] { query }, "Requested transfer of " + serialNumber + " to " + destination, "TRANSFERS",
                "This asset was moved, decommissioned or already has an open transfer.",
                new SqlParameter("@ToSiteID", destinationId.Value),
                new SqlParameter("@StaffID", NewRecord.StaffId),
                new SqlParameter("@AssetID", Convert.ToInt32(asset.Cells["AssetID"].Value)),
                new SqlParameter("@SiteID", SelectedId(operationsSiteComboBox).Value));
        }

        private void approveTransferButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow transfer = SelectedRow(transfersDataGridView);
            if (transfer == null || !Confirm(Translations.Get("Approve transfer #{0}?", transfer.Cells["ID"].Value), "Review Transfer"))
            {
                return;
            }

            // The destination must have room for what it stores plus what is already on the way
            string approveQuery = @"UPDATE TRANSFERS
                                    SET TransferStatus = 'Approved', ApproverID = @StaffID, ApprovalDate = GETDATE()
                                    WHERE TransferID = @TransferID AND TransferStatus = 'Pending' AND RequesterID <> @StaffID
                                      AND (SELECT COUNT(*) FROM ASSETS a WHERE a.CurrentSiteID = @ToSiteID)
                                        + (SELECT COUNT(*) FROM TRANSFERS t WHERE t.ToSiteID = @ToSiteID AND t.TransferStatus = 'Approved')
                                        < (SELECT s.Capacity FROM SITES s WHERE s.SiteID = @ToSiteID)";

            string assetQuery = "UPDATE ASSETS SET Status = 'In Transit' WHERE AssetID = @AssetID AND Status <> 'Decommissioned'";

            RunOperation(new[] { approveQuery, assetQuery }, "Approved transfer #" + transfer.Cells["ID"].Value, "TRANSFERS",
                "This transfer was already reviewed, or the destination site is full.", TransferParameters(transfer));
        }

        private void rejectTransferButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow transfer = SelectedRow(transfersDataGridView);
            if (transfer == null || !Confirm(Translations.Get("Reject transfer #{0}?", transfer.Cells["ID"].Value), "Review Transfer"))
            {
                return;
            }

            string query = @"UPDATE TRANSFERS
                             SET TransferStatus = 'Rejected', ApproverID = @StaffID, ApprovalDate = GETDATE()
                             WHERE TransferID = @TransferID AND TransferStatus = 'Pending' AND RequesterID <> @StaffID";

            RunOperation(new[] { query }, "Rejected transfer #" + transfer.Cells["ID"].Value, "TRANSFERS",
                "This transfer was already reviewed.", TransferParameters(transfer));
        }

        private void completeTransferButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow transfer = SelectedRow(transfersDataGridView);
            if (transfer == null || !Confirm(Translations.Get("Confirm that {0} arrived at {1}?", transfer.Cells["Asset"].Value, transfer.Cells["To"].Value), "Confirm Arrival"))
            {
                return;
            }

            string transferQuery = @"UPDATE TRANSFERS
                                     SET TransferStatus = 'Completed', TransferDate = GETDATE()
                                     WHERE TransferID = @TransferID AND TransferStatus = 'Approved'";

            string assetQuery = "UPDATE ASSETS SET CurrentSiteID = @ToSiteID, Status = 'In Storage' WHERE AssetID = @AssetID";

            RunOperation(new[] { transferQuery, assetQuery }, "Completed transfer #" + transfer.Cells["ID"].Value, "TRANSFERS",
                "This transfer was already completed.", TransferParameters(transfer));
        }

        private SqlParameter[] TransferParameters(DataGridViewRow transfer)
        {
            return new[]
            {
                new SqlParameter("@TransferID", Convert.ToInt32(transfer.Cells["ID"].Value)),
                new SqlParameter("@AssetID", Convert.ToInt32(transfer.Cells["AssetID"].Value)),
                new SqlParameter("@ToSiteID", Convert.ToInt32(transfer.Cells["ToSiteID"].Value)),
                new SqlParameter("@StaffID", NewRecord.StaffId)
            };
        }

        private void assignStaffButton_Click(object sender, EventArgs e)
        {
            int? staffId = SelectedId(assignStaffComboBox);
            if (!staffId.HasValue)
            {
                return;
            }

            DataRowView employee = (DataRowView)assignStaffComboBox.SelectedItem;
            string siteName = operationsSiteComboBox.Text;

            if (!Confirm(Translations.Get("Assign {0} to {1}?", employee["FullName"], siteName), "Assign Staff"))
            {
                return;
            }

            string query = @"UPDATE STAFF
                             SET SiteID = @SiteID
                             WHERE StaffID = @StaffID AND (@IsAdministrator = 1 OR (Clearance = 'REGULAR' AND SiteID IS NULL))";

            RunOperation(new[] { query }, "Assigned " + employee["UserID"] + " to " + siteName, "STAFF",
                "This employee was already assigned to a site.",
                new SqlParameter("@SiteID", SelectedId(operationsSiteComboBox).Value),
                new SqlParameter("@StaffID", staffId.Value),
                new SqlParameter("@IsAdministrator", IsAdministrator() ? 1 : 0));
        }

        private void removeStaffButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow employee = SelectedRow(personnelDataGridView);
            string siteName = operationsSiteComboBox.Text;

            if (employee == null || !Confirm(Translations.Get("Remove {0} from {1}? Their account is kept.", employee.Cells["Full Name"].Value, siteName), "Remove Staff"))
            {
                return;
            }

            string query = @"UPDATE STAFF
                             SET SiteID = NULL
                             WHERE StaffID = @StaffID AND SiteID = @SiteID AND (@IsAdministrator = 1 OR Clearance = 'REGULAR')";

            RunOperation(new[] { query }, "Removed " + employee.Cells["ID"].Value + " from " + siteName, "STAFF",
                "This employee is no longer at this site.",
                new SqlParameter("@StaffID", Convert.ToInt32(employee.Cells["StaffID"].Value)),
                new SqlParameter("@SiteID", SelectedId(operationsSiteComboBox).Value),
                new SqlParameter("@IsAdministrator", IsAdministrator() ? 1 : 0));
        }
    }
}