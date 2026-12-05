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
            this.communicationsTabPage = new System.Windows.Forms.TabPage();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.logOutButton = new System.Windows.Forms.Button();
            this.profileButton = new System.Windows.Forms.Button();
            this.communicationsTabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // communicationsTabControl
            // 
            this.communicationsTabControl.Controls.Add(this.sitesTabPage);
            this.communicationsTabControl.Controls.Add(this.communicationsTabPage);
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
            this.sitesTabPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sitesTabPage.Location = new System.Drawing.Point(4, 29);
            this.sitesTabPage.Name = "sitesTabPage";
            this.sitesTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.sitesTabPage.Size = new System.Drawing.Size(1256, 560);
            this.sitesTabPage.TabIndex = 1;
            this.sitesTabPage.Text = "SITES";
            this.sitesTabPage.UseVisualStyleBackColor = true;
            // 
            // communicationsTabPage
            // 
            this.communicationsTabPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.communicationsTabPage.Location = new System.Drawing.Point(4, 29);
            this.communicationsTabPage.Name = "communicationsTabPage";
            this.communicationsTabPage.Size = new System.Drawing.Size(1256, 560);
            this.communicationsTabPage.TabIndex = 2;
            this.communicationsTabPage.Text = "COMMUNICATIONS";
            this.communicationsTabPage.UseVisualStyleBackColor = true;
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
            this.communicationsTabControl.ResumeLayout(false);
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
    }
}