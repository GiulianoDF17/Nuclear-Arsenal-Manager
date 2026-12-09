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
            this.operationsTabPage = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.transfersLabel = new System.Windows.Forms.Label();
            this.transfersDataGridView = new System.Windows.Forms.DataGridView();
            this.approveTransferButton = new System.Windows.Forms.Button();
            this.rejectTransferButton = new System.Windows.Forms.Button();
            this.completeTransferButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.operationsSiteComboBox = new System.Windows.Forms.ComboBox();
            this.siteRegionLabel = new System.Windows.Forms.Label();
            this.siteSecurityLabel = new System.Windows.Forms.Label();
            this.siteCapacityLabel = new System.Windows.Forms.Label();
            this.siteIncomingLabel = new System.Windows.Forms.Label();
            this.siteDirectorLabel = new System.Windows.Forms.Label();
            this.sitePersonnelLabel = new System.Windows.Forms.Label();
            this.refreshOperationsButton = new System.Windows.Forms.Button();
            this.actionCenterTabControl = new System.Windows.Forms.TabControl();
            this.inventoryTabPage = new System.Windows.Forms.TabPage();
            this.operationsAssetsDataGridView = new System.Windows.Forms.DataGridView();
            this.changeStatusLabel = new System.Windows.Forms.Label();
            this.newStatusComboBox = new System.Windows.Forms.ComboBox();
            this.updateStatusButton = new System.Windows.Forms.Button();
            this.transferToLabel = new System.Windows.Forms.Label();
            this.destinationComboBox = new System.Windows.Forms.ComboBox();
            this.requestTransferButton = new System.Windows.Forms.Button();
            this.assetRulesLabel = new System.Windows.Forms.Label();
            this.personnelTabPage = new System.Windows.Forms.TabPage();
            this.personnelDataGridView = new System.Windows.Forms.DataGridView();
            this.assignStaffLabel = new System.Windows.Forms.Label();
            this.assignStaffComboBox = new System.Windows.Forms.ComboBox();
            this.assignStaffButton = new System.Windows.Forms.Button();
            this.removeStaffLabel = new System.Windows.Forms.Label();
            this.removeStaffButton = new System.Windows.Forms.Button();
            this.actionCenterLabel = new System.Windows.Forms.Label();
            this.siteInformationLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.logOutButton = new System.Windows.Forms.Button();
            this.profileButton = new System.Windows.Forms.Button();
            this.languageComboBox = new System.Windows.Forms.ComboBox();
            this.communicationsTabControl.SuspendLayout();
            this.sitesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sitesDataGridView)).BeginInit();
            this.communicationsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.reportsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.requestsDataGridView)).BeginInit();
            this.operationsTabPage.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transfersDataGridView)).BeginInit();
            this.panel1.SuspendLayout();
            this.actionCenterTabControl.SuspendLayout();
            this.inventoryTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.operationsAssetsDataGridView)).BeginInit();
            this.personnelTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.personnelDataGridView)).BeginInit();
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
            // panel2
            // 
            this.panel2.Controls.Add(this.transfersLabel);
            this.panel2.Controls.Add(this.transfersDataGridView);
            this.panel2.Controls.Add(this.approveTransferButton);
            this.panel2.Controls.Add(this.rejectTransferButton);
            this.panel2.Controls.Add(this.completeTransferButton);
            this.panel2.Location = new System.Drawing.Point(10, 304);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(390, 244);
            this.panel2.TabIndex = 11;
            // 
            // transfersLabel
            // 
            this.transfersLabel.AutoSize = true;
            this.transfersLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.transfersLabel.Location = new System.Drawing.Point(0, 0);
            this.transfersLabel.Name = "transfersLabel";
            this.transfersLabel.Size = new System.Drawing.Size(116, 20);
            this.transfersLabel.TabIndex = 0;
            this.transfersLabel.Text = "TRANSFERS";
            // 
            // transfersDataGridView
            // 
            this.transfersDataGridView.AllowUserToAddRows = false;
            this.transfersDataGridView.AllowUserToDeleteRows = false;
            this.transfersDataGridView.AllowUserToResizeRows = false;
            this.transfersDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.transfersDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.transfersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.transfersDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.transfersDataGridView.Location = new System.Drawing.Point(0, 28);
            this.transfersDataGridView.MultiSelect = false;
            this.transfersDataGridView.Name = "transfersDataGridView";
            this.transfersDataGridView.ReadOnly = true;
            this.transfersDataGridView.RowHeadersVisible = false;
            this.transfersDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.transfersDataGridView.Size = new System.Drawing.Size(390, 176);
            this.transfersDataGridView.TabIndex = 1;
            this.transfersDataGridView.SelectionChanged += new System.EventHandler(this.transfersDataGridView_SelectionChanged);
            // 
            // approveTransferButton
            // 
            this.approveTransferButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.approveTransferButton.Location = new System.Drawing.Point(0, 212);
            this.approveTransferButton.Name = "approveTransferButton";
            this.approveTransferButton.Size = new System.Drawing.Size(110, 28);
            this.approveTransferButton.TabIndex = 2;
            this.approveTransferButton.Text = "APPROVE";
            this.approveTransferButton.UseVisualStyleBackColor = true;
            this.approveTransferButton.Click += new System.EventHandler(this.approveTransferButton_Click);
            // 
            // rejectTransferButton
            // 
            this.rejectTransferButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rejectTransferButton.Location = new System.Drawing.Point(120, 212);
            this.rejectTransferButton.Name = "rejectTransferButton";
            this.rejectTransferButton.Size = new System.Drawing.Size(110, 28);
            this.rejectTransferButton.TabIndex = 3;
            this.rejectTransferButton.Text = "REJECT";
            this.rejectTransferButton.UseVisualStyleBackColor = true;
            this.rejectTransferButton.Click += new System.EventHandler(this.rejectTransferButton_Click);
            // 
            // completeTransferButton
            // 
            this.completeTransferButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completeTransferButton.Location = new System.Drawing.Point(240, 212);
            this.completeTransferButton.Name = "completeTransferButton";
            this.completeTransferButton.Size = new System.Drawing.Size(150, 28);
            this.completeTransferButton.TabIndex = 4;
            this.completeTransferButton.Text = "CONFIRM ARRIVAL";
            this.completeTransferButton.UseVisualStyleBackColor = true;
            this.completeTransferButton.Click += new System.EventHandler(this.completeTransferButton_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.operationsSiteComboBox);
            this.panel1.Controls.Add(this.siteRegionLabel);
            this.panel1.Controls.Add(this.siteSecurityLabel);
            this.panel1.Controls.Add(this.siteCapacityLabel);
            this.panel1.Controls.Add(this.siteIncomingLabel);
            this.panel1.Controls.Add(this.siteDirectorLabel);
            this.panel1.Controls.Add(this.sitePersonnelLabel);
            this.panel1.Controls.Add(this.refreshOperationsButton);
            this.panel1.Location = new System.Drawing.Point(10, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(390, 244);
            this.panel1.TabIndex = 10;
            // 
            // operationsSiteComboBox
            // 
            this.operationsSiteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.operationsSiteComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operationsSiteComboBox.FormattingEnabled = true;
            this.operationsSiteComboBox.Location = new System.Drawing.Point(0, 0);
            this.operationsSiteComboBox.Name = "operationsSiteComboBox";
            this.operationsSiteComboBox.Size = new System.Drawing.Size(390, 24);
            this.operationsSiteComboBox.TabIndex = 0;
            this.operationsSiteComboBox.SelectedIndexChanged += new System.EventHandler(this.operationsSiteComboBox_SelectedIndexChanged);
            // 
            // siteRegionLabel
            // 
            this.siteRegionLabel.AutoEllipsis = true;
            this.siteRegionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteRegionLabel.Location = new System.Drawing.Point(0, 38);
            this.siteRegionLabel.Name = "siteRegionLabel";
            this.siteRegionLabel.Size = new System.Drawing.Size(390, 18);
            this.siteRegionLabel.TabIndex = 1;
            this.siteRegionLabel.Text = "REGION:";
            // 
            // siteSecurityLabel
            // 
            this.siteSecurityLabel.AutoEllipsis = true;
            this.siteSecurityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteSecurityLabel.Location = new System.Drawing.Point(0, 66);
            this.siteSecurityLabel.Name = "siteSecurityLabel";
            this.siteSecurityLabel.Size = new System.Drawing.Size(390, 18);
            this.siteSecurityLabel.TabIndex = 2;
            this.siteSecurityLabel.Text = "SECURITY LEVEL:";
            // 
            // siteCapacityLabel
            // 
            this.siteCapacityLabel.AutoEllipsis = true;
            this.siteCapacityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteCapacityLabel.Location = new System.Drawing.Point(0, 94);
            this.siteCapacityLabel.Name = "siteCapacityLabel";
            this.siteCapacityLabel.Size = new System.Drawing.Size(390, 18);
            this.siteCapacityLabel.TabIndex = 3;
            this.siteCapacityLabel.Text = "CAPACITY:";
            // 
            // siteIncomingLabel
            // 
            this.siteIncomingLabel.AutoEllipsis = true;
            this.siteIncomingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteIncomingLabel.Location = new System.Drawing.Point(0, 122);
            this.siteIncomingLabel.Name = "siteIncomingLabel";
            this.siteIncomingLabel.Size = new System.Drawing.Size(390, 18);
            this.siteIncomingLabel.TabIndex = 4;
            this.siteIncomingLabel.Text = "INCOMING ASSETS:";
            // 
            // siteDirectorLabel
            // 
            this.siteDirectorLabel.AutoEllipsis = true;
            this.siteDirectorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteDirectorLabel.Location = new System.Drawing.Point(0, 150);
            this.siteDirectorLabel.Name = "siteDirectorLabel";
            this.siteDirectorLabel.Size = new System.Drawing.Size(390, 18);
            this.siteDirectorLabel.TabIndex = 5;
            this.siteDirectorLabel.Text = "DIRECTOR:";
            // 
            // sitePersonnelLabel
            // 
            this.sitePersonnelLabel.AutoEllipsis = true;
            this.sitePersonnelLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sitePersonnelLabel.Location = new System.Drawing.Point(0, 178);
            this.sitePersonnelLabel.Name = "sitePersonnelLabel";
            this.sitePersonnelLabel.Size = new System.Drawing.Size(390, 18);
            this.sitePersonnelLabel.TabIndex = 6;
            this.sitePersonnelLabel.Text = "PERSONNEL:";
            // 
            // refreshOperationsButton
            // 
            this.refreshOperationsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshOperationsButton.Location = new System.Drawing.Point(260, 210);
            this.refreshOperationsButton.Name = "refreshOperationsButton";
            this.refreshOperationsButton.Size = new System.Drawing.Size(130, 28);
            this.refreshOperationsButton.TabIndex = 7;
            this.refreshOperationsButton.Text = "REFRESH";
            this.refreshOperationsButton.UseVisualStyleBackColor = true;
            this.refreshOperationsButton.Click += new System.EventHandler(this.refreshOperationsButton_Click);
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
            this.inventoryTabPage.Controls.Add(this.operationsAssetsDataGridView);
            this.inventoryTabPage.Controls.Add(this.changeStatusLabel);
            this.inventoryTabPage.Controls.Add(this.newStatusComboBox);
            this.inventoryTabPage.Controls.Add(this.updateStatusButton);
            this.inventoryTabPage.Controls.Add(this.transferToLabel);
            this.inventoryTabPage.Controls.Add(this.destinationComboBox);
            this.inventoryTabPage.Controls.Add(this.requestTransferButton);
            this.inventoryTabPage.Controls.Add(this.assetRulesLabel);
            this.inventoryTabPage.Location = new System.Drawing.Point(4, 29);
            this.inventoryTabPage.Name = "inventoryTabPage";
            this.inventoryTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.inventoryTabPage.Size = new System.Drawing.Size(820, 479);
            this.inventoryTabPage.TabIndex = 0;
            this.inventoryTabPage.Text = "INVENTORY";
            this.inventoryTabPage.UseVisualStyleBackColor = true;
            // 
            // operationsAssetsDataGridView
            // 
            this.operationsAssetsDataGridView.AllowUserToAddRows = false;
            this.operationsAssetsDataGridView.AllowUserToDeleteRows = false;
            this.operationsAssetsDataGridView.AllowUserToResizeRows = false;
            this.operationsAssetsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.operationsAssetsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.operationsAssetsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.operationsAssetsDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operationsAssetsDataGridView.Location = new System.Drawing.Point(10, 10);
            this.operationsAssetsDataGridView.MultiSelect = false;
            this.operationsAssetsDataGridView.Name = "operationsAssetsDataGridView";
            this.operationsAssetsDataGridView.ReadOnly = true;
            this.operationsAssetsDataGridView.RowHeadersVisible = false;
            this.operationsAssetsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.operationsAssetsDataGridView.Size = new System.Drawing.Size(800, 360);
            this.operationsAssetsDataGridView.TabIndex = 0;
            this.operationsAssetsDataGridView.SelectionChanged += new System.EventHandler(this.operationsAssetsDataGridView_SelectionChanged);
            // 
            // changeStatusLabel
            // 
            this.changeStatusLabel.AutoSize = true;
            this.changeStatusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changeStatusLabel.Location = new System.Drawing.Point(10, 384);
            this.changeStatusLabel.Name = "changeStatusLabel";
            this.changeStatusLabel.Size = new System.Drawing.Size(122, 16);
            this.changeStatusLabel.TabIndex = 1;
            this.changeStatusLabel.Text = "CHANGE STATUS";
            // 
            // newStatusComboBox
            // 
            this.newStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.newStatusComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newStatusComboBox.FormattingEnabled = true;
            this.newStatusComboBox.Items.AddRange(new object[] {
            "Active",
            "In Storage",
            "Under Maintenance",
            "Decommissioned"});
            this.newStatusComboBox.Location = new System.Drawing.Point(10, 406);
            this.newStatusComboBox.Name = "newStatusComboBox";
            this.newStatusComboBox.Size = new System.Drawing.Size(200, 24);
            this.newStatusComboBox.TabIndex = 2;
            // 
            // updateStatusButton
            // 
            this.updateStatusButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateStatusButton.Location = new System.Drawing.Point(220, 404);
            this.updateStatusButton.Name = "updateStatusButton";
            this.updateStatusButton.Size = new System.Drawing.Size(130, 28);
            this.updateStatusButton.TabIndex = 3;
            this.updateStatusButton.Text = "UPDATE";
            this.updateStatusButton.UseVisualStyleBackColor = true;
            this.updateStatusButton.Click += new System.EventHandler(this.updateStatusButton_Click);
            // 
            // transferToLabel
            // 
            this.transferToLabel.AutoSize = true;
            this.transferToLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.transferToLabel.Location = new System.Drawing.Point(430, 384);
            this.transferToLabel.Name = "transferToLabel";
            this.transferToLabel.Size = new System.Drawing.Size(172, 16);
            this.transferToLabel.TabIndex = 4;
            this.transferToLabel.Text = "REQUEST TRANSFER TO";
            // 
            // destinationComboBox
            // 
            this.destinationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.destinationComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.destinationComboBox.FormattingEnabled = true;
            this.destinationComboBox.Location = new System.Drawing.Point(430, 406);
            this.destinationComboBox.Name = "destinationComboBox";
            this.destinationComboBox.Size = new System.Drawing.Size(200, 24);
            this.destinationComboBox.TabIndex = 5;
            // 
            // requestTransferButton
            // 
            this.requestTransferButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.requestTransferButton.Location = new System.Drawing.Point(640, 404);
            this.requestTransferButton.Name = "requestTransferButton";
            this.requestTransferButton.Size = new System.Drawing.Size(170, 28);
            this.requestTransferButton.TabIndex = 6;
            this.requestTransferButton.Text = "REQUEST";
            this.requestTransferButton.UseVisualStyleBackColor = true;
            this.requestTransferButton.Click += new System.EventHandler(this.requestTransferButton_Click);
            // 
            // assetRulesLabel
            // 
            this.assetRulesLabel.AutoSize = true;
            this.assetRulesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetRulesLabel.Location = new System.Drawing.Point(10, 448);
            this.assetRulesLabel.Name = "assetRulesLabel";
            this.assetRulesLabel.Size = new System.Drawing.Size(424, 16);
            this.assetRulesLabel.TabIndex = 7;
            this.assetRulesLabel.Text = "Assets with an open transfer are locked until it is rejected or completed.";
            // 
            // personnelTabPage
            // 
            this.personnelTabPage.Controls.Add(this.personnelDataGridView);
            this.personnelTabPage.Controls.Add(this.assignStaffLabel);
            this.personnelTabPage.Controls.Add(this.assignStaffComboBox);
            this.personnelTabPage.Controls.Add(this.assignStaffButton);
            this.personnelTabPage.Controls.Add(this.removeStaffLabel);
            this.personnelTabPage.Controls.Add(this.removeStaffButton);
            this.personnelTabPage.Location = new System.Drawing.Point(4, 29);
            this.personnelTabPage.Name = "personnelTabPage";
            this.personnelTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.personnelTabPage.Size = new System.Drawing.Size(820, 479);
            this.personnelTabPage.TabIndex = 1;
            this.personnelTabPage.Text = "PERSONNEL";
            this.personnelTabPage.UseVisualStyleBackColor = true;
            // 
            // personnelDataGridView
            // 
            this.personnelDataGridView.AllowUserToAddRows = false;
            this.personnelDataGridView.AllowUserToDeleteRows = false;
            this.personnelDataGridView.AllowUserToResizeRows = false;
            this.personnelDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.personnelDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.personnelDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.personnelDataGridView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.personnelDataGridView.Location = new System.Drawing.Point(10, 10);
            this.personnelDataGridView.MultiSelect = false;
            this.personnelDataGridView.Name = "personnelDataGridView";
            this.personnelDataGridView.ReadOnly = true;
            this.personnelDataGridView.RowHeadersVisible = false;
            this.personnelDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.personnelDataGridView.Size = new System.Drawing.Size(800, 360);
            this.personnelDataGridView.TabIndex = 0;
            this.personnelDataGridView.SelectionChanged += new System.EventHandler(this.personnelDataGridView_SelectionChanged);
            // 
            // assignStaffLabel
            // 
            this.assignStaffLabel.AutoSize = true;
            this.assignStaffLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assignStaffLabel.Location = new System.Drawing.Point(10, 384);
            this.assignStaffLabel.Name = "assignStaffLabel";
            this.assignStaffLabel.Size = new System.Drawing.Size(171, 16);
            this.assignStaffLabel.TabIndex = 1;
            this.assignStaffLabel.Text = "ADD STAFF TO THIS SITE";
            // 
            // assignStaffComboBox
            // 
            this.assignStaffComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.assignStaffComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assignStaffComboBox.FormattingEnabled = true;
            this.assignStaffComboBox.Location = new System.Drawing.Point(10, 406);
            this.assignStaffComboBox.Name = "assignStaffComboBox";
            this.assignStaffComboBox.Size = new System.Drawing.Size(370, 24);
            this.assignStaffComboBox.TabIndex = 2;
            // 
            // assignStaffButton
            // 
            this.assignStaffButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assignStaffButton.Location = new System.Drawing.Point(390, 404);
            this.assignStaffButton.Name = "assignStaffButton";
            this.assignStaffButton.Size = new System.Drawing.Size(130, 28);
            this.assignStaffButton.TabIndex = 3;
            this.assignStaffButton.Text = "ASSIGN";
            this.assignStaffButton.UseVisualStyleBackColor = true;
            this.assignStaffButton.Click += new System.EventHandler(this.assignStaffButton_Click);
            // 
            // removeStaffLabel
            // 
            this.removeStaffLabel.AutoSize = true;
            this.removeStaffLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removeStaffLabel.Location = new System.Drawing.Point(640, 384);
            this.removeStaffLabel.Name = "removeStaffLabel";
            this.removeStaffLabel.Size = new System.Drawing.Size(154, 16);
            this.removeStaffLabel.TabIndex = 4;
            this.removeStaffLabel.Text = "SELECTED EMPLOYEE";
            // 
            // removeStaffButton
            // 
            this.removeStaffButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removeStaffButton.Location = new System.Drawing.Point(640, 404);
            this.removeStaffButton.Name = "removeStaffButton";
            this.removeStaffButton.Size = new System.Drawing.Size(170, 28);
            this.removeStaffButton.TabIndex = 5;
            this.removeStaffButton.Text = "REMOVE FROM SITE";
            this.removeStaffButton.UseVisualStyleBackColor = true;
            this.removeStaffButton.Click += new System.EventHandler(this.removeStaffButton_Click);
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
            // languageComboBox
            // 
            this.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languageComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.languageComboBox.FormattingEnabled = true;
            this.languageComboBox.Items.AddRange(new object[] {
            "English",
            "Français",
            "Español"});
            this.languageComboBox.Location = new System.Drawing.Point(980, 49);
            this.languageComboBox.Name = "languageComboBox";
            this.languageComboBox.Size = new System.Drawing.Size(130, 28);
            this.languageComboBox.TabIndex = 6;
            this.languageComboBox.SelectionChangeCommitted += new System.EventHandler(this.languageComboBox_SelectionChangeCommitted);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.languageComboBox);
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
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transfersDataGridView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.actionCenterTabControl.ResumeLayout(false);
            this.inventoryTabPage.ResumeLayout(false);
            this.inventoryTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.operationsAssetsDataGridView)).EndInit();
            this.personnelTabPage.ResumeLayout(false);
            this.personnelTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.personnelDataGridView)).EndInit();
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
        private System.Windows.Forms.ComboBox operationsSiteComboBox;
        private System.Windows.Forms.Label siteRegionLabel;
        private System.Windows.Forms.Label siteSecurityLabel;
        private System.Windows.Forms.Label siteCapacityLabel;
        private System.Windows.Forms.Label siteIncomingLabel;
        private System.Windows.Forms.Label siteDirectorLabel;
        private System.Windows.Forms.Label sitePersonnelLabel;
        private System.Windows.Forms.Button refreshOperationsButton;
        private System.Windows.Forms.Label transfersLabel;
        private System.Windows.Forms.DataGridView transfersDataGridView;
        private System.Windows.Forms.Button approveTransferButton;
        private System.Windows.Forms.Button rejectTransferButton;
        private System.Windows.Forms.Button completeTransferButton;
        private System.Windows.Forms.DataGridView operationsAssetsDataGridView;
        private System.Windows.Forms.Label changeStatusLabel;
        private System.Windows.Forms.ComboBox newStatusComboBox;
        private System.Windows.Forms.Button updateStatusButton;
        private System.Windows.Forms.Label transferToLabel;
        private System.Windows.Forms.ComboBox destinationComboBox;
        private System.Windows.Forms.Button requestTransferButton;
        private System.Windows.Forms.Label assetRulesLabel;
        private System.Windows.Forms.DataGridView personnelDataGridView;
        private System.Windows.Forms.Label assignStaffLabel;
        private System.Windows.Forms.ComboBox assignStaffComboBox;
        private System.Windows.Forms.Button assignStaffButton;
        private System.Windows.Forms.Label removeStaffLabel;
        private System.Windows.Forms.Button removeStaffButton;
        private System.Windows.Forms.ComboBox languageComboBox;
    }
}