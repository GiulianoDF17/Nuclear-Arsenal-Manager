namespace Nuclear_Arsenal_Manager_program
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.communicationsTabControl = new System.Windows.Forms.TabControl();
            this.sitesTabPage = new System.Windows.Forms.TabPage();
            this.inventorySummaryLabel = new System.Windows.Forms.Label();
            this.inventoryDataGridView = new System.Windows.Forms.DataGridView();
            this.inventoryStatusComboBox = new System.Windows.Forms.ComboBox();
            this.inventoryLabel = new System.Windows.Forms.Label();
            this.refreshSitesButton = new System.Windows.Forms.Button();
            this.sitesDataGridView = new System.Windows.Forms.DataGridView();
            this.sitesLabel = new System.Windows.Forms.Label();
            this.communicationsTabPage = new System.Windows.Forms.TabPage();
            this.refreshCommunicationsButton = new System.Windows.Forms.Button();
            this.reportsDataGridView = new System.Windows.Forms.DataGridView();
            this.reportsLabel = new System.Windows.Forms.Label();
            this.rejectButton = new System.Windows.Forms.Button();
            this.approveButton = new System.Windows.Forms.Button();
            this.reviewLabel = new System.Windows.Forms.Label();
            this.submitRequestButton = new System.Windows.Forms.Button();
            this.newRequestTextBox = new System.Windows.Forms.TextBox();
            this.newRequestLabel = new System.Windows.Forms.Label();
            this.requestsDataGridView = new System.Windows.Forms.DataGridView();
            this.requestsLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.logOutButton = new System.Windows.Forms.Button();
            this.profileButton = new System.Windows.Forms.Button();
            this.operationsTabPage = new System.Windows.Forms.TabPage();
            this.siteInformationLabel = new System.Windows.Forms.Label();
            this.actionCenterLabel = new System.Windows.Forms.Label();
            this.actionCenterTabControl = new System.Windows.Forms.TabControl();
            this.inventoryTabPage = new System.Windows.Forms.TabPage();
            this.personnelTabPage = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.communicationsTabControl.SuspendLayout();
            this.sitesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sitesDataGridView)).BeginInit();
            this.communicationsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.reportsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.requestsDataGridView)).BeginInit();
            this.operationsTabPage.SuspendLayout();
            this.actionCenterTabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // communicationsTabControl
            // 
            this.communicationsTabControl.Controls.Add(this.sitesTabPage);
            this.communicationsTabControl.Controls.Add(this.communicationsTabPage);
            this.communicationsTabControl.Controls.Add(this.operationsTabPage);
            this.communicationsTabControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.communicationsTabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.communicationsTabControl.ItemSize = new System.Drawing.Size(200, 25);
            this.communicationsTabControl.Location = new System.Drawing.Point(0, 88);
            this.communicationsTabControl.Name = "communicationsTabControl";
            this.communicationsTabControl.SelectedIndex = 0;
            this.communicationsTabControl.Size = new System.Drawing.Size(1264, 593);
            this.communicationsTabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.communicationsTabControl.TabIndex = 0;
            // 
            // sitesTabPage
            // 
            this.sitesTabPage.Controls.Add(this.inventorySummaryLabel);
            this.sitesTabPage.Controls.Add(this.inventoryDataGridView);
            this.sitesTabPage.Controls.Add(this.inventoryStatusComboBox);
            this.sitesTabPage.Controls.Add(this.inventoryLabel);
            this.sitesTabPage.Controls.Add(this.refreshSitesButton);
            this.sitesTabPage.Controls.Add(this.sitesDataGridView);
            this.sitesTabPage.Controls.Add(this.sitesLabel);
            this.sitesTabPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sitesTabPage.Location = new System.Drawing.Point(4, 29);
            this.sitesTabPage.Name = "sitesTabPage";
            this.sitesTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.sitesTabPage.Size = new System.Drawing.Size(1256, 560);
            this.sitesTabPage.TabIndex = 1;
            this.sitesTabPage.Text = "SITES";
            this.sitesTabPage.UseVisualStyleBackColor = true;
            // 
            // inventorySummaryLabel
            // 
            this.inventorySummaryLabel.AutoSize = true;
            this.inventorySummaryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventorySummaryLabel.Location = new System.Drawing.Point(590, 524);
            this.inventorySummaryLabel.Name = "inventorySummaryLabel";
            this.inventorySummaryLabel.Size = new System.Drawing.Size(134, 16);
            this.inventorySummaryLabel.TabIndex = 0;
            this.inventorySummaryLabel.Text = "NO SITE SELECTED";
            // 
            // inventoryDataGridView
            // 
            this.inventoryDataGridView.AllowUserToAddRows = false;
            this.inventoryDataGridView.AllowUserToDeleteRows = false;
            this.inventoryDataGridView.AllowUserToResizeRows = false;
            this.inventoryDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.inventoryDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.inventoryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.inventoryDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryDataGridView.Location = new System.Drawing.Point(590, 40);
            this.inventoryDataGridView.MultiSelect = false;
            this.inventoryDataGridView.Name = "inventoryDataGridView";
            this.inventoryDataGridView.ReadOnly = true;
            this.inventoryDataGridView.RowHeadersVisible = false;
            this.inventoryDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.inventoryDataGridView.Size = new System.Drawing.Size(656, 470);
            this.inventoryDataGridView.TabIndex = 1;
            // 
            // inventoryStatusComboBox
            // 
            this.inventoryStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.inventoryStatusComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryStatusComboBox.FormattingEnabled = true;
            this.inventoryStatusComboBox.Items.AddRange(new object[] {
            "ALL STATUSES",
            "Active",
            "In Storage",
            "In Transit",
            "Under Maintenance",
            "Decommissioned"});
            this.inventoryStatusComboBox.Location = new System.Drawing.Point(1066, 10);
            this.inventoryStatusComboBox.Name = "inventoryStatusComboBox";
            this.inventoryStatusComboBox.Size = new System.Drawing.Size(180, 24);
            this.inventoryStatusComboBox.TabIndex = 2;
            this.inventoryStatusComboBox.SelectedIndexChanged += new System.EventHandler(this.inventoryStatusComboBox_SelectedIndexChanged);
            // 
            // inventoryLabel
            // 
            this.inventoryLabel.AutoSize = true;
            this.inventoryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryLabel.Location = new System.Drawing.Point(590, 10);
            this.inventoryLabel.Name = "inventoryLabel";
            this.inventoryLabel.Size = new System.Drawing.Size(111, 20);
            this.inventoryLabel.TabIndex = 3;
            this.inventoryLabel.Text = "INVENTORY";
            // 
            // refreshSitesButton
            // 
            this.refreshSitesButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshSitesButton.Location = new System.Drawing.Point(440, 518);
            this.refreshSitesButton.Name = "refreshSitesButton";
            this.refreshSitesButton.Size = new System.Drawing.Size(130, 32);
            this.refreshSitesButton.TabIndex = 4;
            this.refreshSitesButton.Text = "REFRESH";
            this.refreshSitesButton.UseVisualStyleBackColor = true;
            this.refreshSitesButton.Click += new System.EventHandler(this.refreshSitesButton_Click);
            // 
            // sitesDataGridView
            // 
            this.sitesDataGridView.AllowUserToAddRows = false;
            this.sitesDataGridView.AllowUserToDeleteRows = false;
            this.sitesDataGridView.AllowUserToResizeRows = false;
            this.sitesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.sitesDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.sitesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sitesDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sitesDataGridView.Location = new System.Drawing.Point(10, 40);
            this.sitesDataGridView.MultiSelect = false;
            this.sitesDataGridView.Name = "sitesDataGridView";
            this.sitesDataGridView.ReadOnly = true;
            this.sitesDataGridView.RowHeadersVisible = false;
            this.sitesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.sitesDataGridView.Size = new System.Drawing.Size(560, 470);
            this.sitesDataGridView.TabIndex = 5;
            this.sitesDataGridView.SelectionChanged += new System.EventHandler(this.sitesDataGridView_SelectionChanged);
            // 
            // sitesLabel
            // 
            this.sitesLabel.AutoSize = true;
            this.sitesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sitesLabel.Location = new System.Drawing.Point(10, 10);
            this.sitesLabel.Name = "sitesLabel";
            this.sitesLabel.Size = new System.Drawing.Size(61, 20);
            this.sitesLabel.TabIndex = 6;
            this.sitesLabel.Text = "SITES";
            // 
            // communicationsTabPage
            // 
            this.communicationsTabPage.Controls.Add(this.refreshCommunicationsButton);
            this.communicationsTabPage.Controls.Add(this.reportsDataGridView);
            this.communicationsTabPage.Controls.Add(this.reportsLabel);
            this.communicationsTabPage.Controls.Add(this.rejectButton);
            this.communicationsTabPage.Controls.Add(this.approveButton);
            this.communicationsTabPage.Controls.Add(this.reviewLabel);
            this.communicationsTabPage.Controls.Add(this.submitRequestButton);
            this.communicationsTabPage.Controls.Add(this.newRequestTextBox);
            this.communicationsTabPage.Controls.Add(this.newRequestLabel);
            this.communicationsTabPage.Controls.Add(this.requestsDataGridView);
            this.communicationsTabPage.Controls.Add(this.requestsLabel);
            this.communicationsTabPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.communicationsTabPage.Location = new System.Drawing.Point(4, 29);
            this.communicationsTabPage.Name = "communicationsTabPage";
            this.communicationsTabPage.Size = new System.Drawing.Size(1256, 560);
            this.communicationsTabPage.TabIndex = 2;
            this.communicationsTabPage.Text = "COMMUNICATIONS";
            this.communicationsTabPage.UseVisualStyleBackColor = true;
            // 
            // refreshCommunicationsButton
            // 
            this.refreshCommunicationsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshCommunicationsButton.Location = new System.Drawing.Point(1116, 520);
            this.refreshCommunicationsButton.Name = "refreshCommunicationsButton";
            this.refreshCommunicationsButton.Size = new System.Drawing.Size(130, 32);
            this.refreshCommunicationsButton.TabIndex = 0;
            this.refreshCommunicationsButton.Text = "REFRESH";
            this.refreshCommunicationsButton.UseVisualStyleBackColor = true;
            this.refreshCommunicationsButton.Click += new System.EventHandler(this.refreshCommunicationsButton_Click);
            // 
            // reportsDataGridView
            // 
            this.reportsDataGridView.AllowUserToAddRows = false;
            this.reportsDataGridView.AllowUserToDeleteRows = false;
            this.reportsDataGridView.AllowUserToResizeRows = false;
            this.reportsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.reportsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.reportsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reportsDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportsDataGridView.Location = new System.Drawing.Point(10, 335);
            this.reportsDataGridView.MultiSelect = false;
            this.reportsDataGridView.Name = "reportsDataGridView";
            this.reportsDataGridView.ReadOnly = true;
            this.reportsDataGridView.RowHeadersVisible = false;
            this.reportsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.reportsDataGridView.Size = new System.Drawing.Size(1236, 178);
            this.reportsDataGridView.TabIndex = 1;
            // 
            // reportsLabel
            // 
            this.reportsLabel.AutoSize = true;
            this.reportsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportsLabel.Location = new System.Drawing.Point(10, 305);
            this.reportsLabel.Name = "reportsLabel";
            this.reportsLabel.Size = new System.Drawing.Size(232, 20);
            this.reportsLabel.TabIndex = 2;
            this.reportsLabel.Text = "REPORTS (ACTIVITY LOG)";
            // 
            // rejectButton
            // 
            this.rejectButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rejectButton.Location = new System.Drawing.Point(1076, 258);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(170, 32);
            this.rejectButton.TabIndex = 3;
            this.rejectButton.Text = "REJECT";
            this.rejectButton.UseVisualStyleBackColor = true;
            this.rejectButton.Click += new System.EventHandler(this.rejectButton_Click);
            // 
            // approveButton
            // 
            this.approveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.approveButton.Location = new System.Drawing.Point(890, 258);
            this.approveButton.Name = "approveButton";
            this.approveButton.Size = new System.Drawing.Size(170, 32);
            this.approveButton.TabIndex = 4;
            this.approveButton.Text = "APPROVE";
            this.approveButton.UseVisualStyleBackColor = true;
            this.approveButton.Click += new System.EventHandler(this.approveButton_Click);
            // 
            // reviewLabel
            // 
            this.reviewLabel.AutoSize = true;
            this.reviewLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reviewLabel.Location = new System.Drawing.Point(890, 236);
            this.reviewLabel.Name = "reviewLabel";
            this.reviewLabel.Size = new System.Drawing.Size(203, 16);
            this.reviewLabel.TabIndex = 5;
            this.reviewLabel.Text = "REVIEW SELECTED REQUEST";
            // 
            // submitRequestButton
            // 
            this.submitRequestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.submitRequestButton.Location = new System.Drawing.Point(890, 198);
            this.submitRequestButton.Name = "submitRequestButton";
            this.submitRequestButton.Size = new System.Drawing.Size(170, 32);
            this.submitRequestButton.TabIndex = 6;
            this.submitRequestButton.Text = "SUBMIT";
            this.submitRequestButton.UseVisualStyleBackColor = true;
            this.submitRequestButton.Click += new System.EventHandler(this.submitRequestButton_Click);
            // 
            // newRequestTextBox
            // 
            this.newRequestTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newRequestTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newRequestTextBox.Location = new System.Drawing.Point(890, 40);
            this.newRequestTextBox.MaxLength = 1000;
            this.newRequestTextBox.Multiline = true;
            this.newRequestTextBox.Name = "newRequestTextBox";
            this.newRequestTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.newRequestTextBox.Size = new System.Drawing.Size(356, 150);
            this.newRequestTextBox.TabIndex = 7;
            // 
            // newRequestLabel
            // 
            this.newRequestLabel.AutoSize = true;
            this.newRequestLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newRequestLabel.Location = new System.Drawing.Point(890, 10);
            this.newRequestLabel.Name = "newRequestLabel";
            this.newRequestLabel.Size = new System.Drawing.Size(139, 20);
            this.newRequestLabel.TabIndex = 8;
            this.newRequestLabel.Text = "NEW REQUEST";
            // 
            // requestsDataGridView
            // 
            this.requestsDataGridView.AllowUserToAddRows = false;
            this.requestsDataGridView.AllowUserToDeleteRows = false;
            this.requestsDataGridView.AllowUserToResizeRows = false;
            this.requestsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.requestsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.requestsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.requestsDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.requestsDataGridView.Location = new System.Drawing.Point(10, 40);
            this.requestsDataGridView.MultiSelect = false;
            this.requestsDataGridView.Name = "requestsDataGridView";
            this.requestsDataGridView.ReadOnly = true;
            this.requestsDataGridView.RowHeadersVisible = false;
            this.requestsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.requestsDataGridView.Size = new System.Drawing.Size(860, 250);
            this.requestsDataGridView.TabIndex = 9;
            this.requestsDataGridView.SelectionChanged += new System.EventHandler(this.requestsDataGridView_SelectionChanged);
            // 
            // requestsLabel
            // 
            this.requestsLabel.AutoSize = true;
            this.requestsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.requestsLabel.Location = new System.Drawing.Point(10, 10);
            this.requestsLabel.Name = "requestsLabel";
            this.requestsLabel.Size = new System.Drawing.Size(106, 20);
            this.requestsLabel.TabIndex = 10;
            this.requestsLabel.Text = "REQUESTS";
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.Location = new System.Drawing.Point(12, 40);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(191, 25);
            this.welcomeLabel.TabIndex = 1;
            this.welcomeLabel.Text = "WELCOME, USER";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(782, 31);
            this.titleLabel.TabIndex = 2;
            this.titleLabel.Text = "STRATEGIC ARMS READINESS MANAGEMENT SYSTEM";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusLabel.Location = new System.Drawing.Point(12, 65);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(142, 20);
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "STATUS: STABLE";
            // 
            // logOutButton
            // 
            this.logOutButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutButton.Location = new System.Drawing.Point(1122, 48);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(130, 30);
            this.logOutButton.TabIndex = 4;
            this.logOutButton.Text = "END SESSION";
            this.logOutButton.UseVisualStyleBackColor = true;
            this.logOutButton.Click += new System.EventHandler(this.logOutButton_Click);
            // 
            // profileButton
            // 
            this.profileButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profileButton.Location = new System.Drawing.Point(1122, 12);
            this.profileButton.Name = "profileButton";
            this.profileButton.Size = new System.Drawing.Size(130, 30);
            this.profileButton.TabIndex = 5;
            this.profileButton.Text = "PROFILE";
            this.profileButton.UseVisualStyleBackColor = true;
            this.profileButton.Click += new System.EventHandler(this.profileButton_Click);
            // 
            // operationsTabPage
            // 
            this.operationsTabPage.Controls.Add(this.panel2);
            this.operationsTabPage.Controls.Add(this.panel1);
            this.operationsTabPage.Controls.Add(this.actionCenterTabControl);
            this.operationsTabPage.Controls.Add(this.actionCenterLabel);
            this.operationsTabPage.Controls.Add(this.siteInformationLabel);
            this.operationsTabPage.Location = new System.Drawing.Point(4, 29);
            this.operationsTabPage.Name = "operationsTabPage";
            this.operationsTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.operationsTabPage.Size = new System.Drawing.Size(1256, 560);
            this.operationsTabPage.TabIndex = 3;
            this.operationsTabPage.Text = "OPERATIONS";
            this.operationsTabPage.UseVisualStyleBackColor = true;
            // 
            // siteInformationLabel
            // 
            this.siteInformationLabel.AutoSize = true;
            this.siteInformationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteInformationLabel.Location = new System.Drawing.Point(10, 10);
            this.siteInformationLabel.Name = "siteInformationLabel";
            this.siteInformationLabel.Size = new System.Drawing.Size(176, 20);
            this.siteInformationLabel.TabIndex = 6;
            this.siteInformationLabel.Text = "SITE INFORMATION";
            // 
            // actionCenterLabel
            // 
            this.actionCenterLabel.AutoSize = true;
            this.actionCenterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actionCenterLabel.Location = new System.Drawing.Point(420, 10);
            this.actionCenterLabel.Name = "actionCenterLabel";
            this.actionCenterLabel.Size = new System.Drawing.Size(150, 20);
            this.actionCenterLabel.TabIndex = 8;
            this.actionCenterLabel.Text = "ACTION CENTER";
            // 
            // actionCenterTabControl
            // 
            this.actionCenterTabControl.Controls.Add(this.inventoryTabPage);
            this.actionCenterTabControl.Controls.Add(this.personnelTabPage);
            this.actionCenterTabControl.ItemSize = new System.Drawing.Size(200, 25);
            this.actionCenterTabControl.Location = new System.Drawing.Point(420, 40);
            this.actionCenterTabControl.Name = "actionCenterTabControl";
            this.actionCenterTabControl.SelectedIndex = 0;
            this.actionCenterTabControl.Size = new System.Drawing.Size(828, 512);
            this.actionCenterTabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.actionCenterTabControl.TabIndex = 9;
            // 
            // inventoryTabPage
            // 
            this.inventoryTabPage.Location = new System.Drawing.Point(4, 29);
            this.inventoryTabPage.Name = "inventoryTabPage";
            this.inventoryTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.inventoryTabPage.Size = new System.Drawing.Size(820, 479);
            this.inventoryTabPage.TabIndex = 0;
            this.inventoryTabPage.Text = "INVENTORY";
            this.inventoryTabPage.UseVisualStyleBackColor = true;
            // 
            // personnelTabPage
            // 
            this.personnelTabPage.Location = new System.Drawing.Point(4, 29);
            this.personnelTabPage.Name = "personnelTabPage";
            this.personnelTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.personnelTabPage.Size = new System.Drawing.Size(820, 479);
            this.personnelTabPage.TabIndex = 1;
            this.personnelTabPage.Text = "PERSONNEL";
            this.personnelTabPage.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(10, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(390, 244);
            this.panel1.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(10, 304);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(390, 244);
            this.panel2.TabIndex = 11;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.profileButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.communicationsTabControl);
            this.MaximumSize = new System.Drawing.Size(1280, 720);
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "Dashboard";
            this.Text = "Strategic Arms Readiness Management System";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.communicationsTabControl.ResumeLayout(false);
            this.sitesTabPage.ResumeLayout(false);
            this.sitesTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sitesDataGridView)).EndInit();
            this.communicationsTabPage.ResumeLayout(false);
            this.communicationsTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.reportsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.requestsDataGridView)).EndInit();
            this.operationsTabPage.ResumeLayout(false);
            this.operationsTabPage.PerformLayout();
            this.actionCenterTabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl communicationsTabControl;
        private System.Windows.Forms.TabPage sitesTabPage;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TabPage communicationsTabPage;
        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.Button profileButton;
        private System.Windows.Forms.Label sitesLabel;
        private System.Windows.Forms.DataGridView sitesDataGridView;
        private System.Windows.Forms.Button refreshSitesButton;
        private System.Windows.Forms.Label inventoryLabel;
        private System.Windows.Forms.ComboBox inventoryStatusComboBox;
        private System.Windows.Forms.DataGridView inventoryDataGridView;
        private System.Windows.Forms.Label inventorySummaryLabel;
        private System.Windows.Forms.Label requestsLabel;
        private System.Windows.Forms.DataGridView requestsDataGridView;
        private System.Windows.Forms.Label newRequestLabel;
        private System.Windows.Forms.TextBox newRequestTextBox;
        private System.Windows.Forms.Button submitRequestButton;
        private System.Windows.Forms.Label reviewLabel;
        private System.Windows.Forms.Button approveButton;
        private System.Windows.Forms.Button rejectButton;
        private System.Windows.Forms.Label reportsLabel;
        private System.Windows.Forms.DataGridView reportsDataGridView;
        private System.Windows.Forms.Button refreshCommunicationsButton;
        private System.Windows.Forms.TabPage operationsTabPage;
        private System.Windows.Forms.Label siteInformationLabel;
        private System.Windows.Forms.Label actionCenterLabel;
        private System.Windows.Forms.TabControl actionCenterTabControl;
        private System.Windows.Forms.TabPage inventoryTabPage;
        private System.Windows.Forms.TabPage personnelTabPage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}