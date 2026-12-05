namespace Nuclear_Arsenal_Manager_program
{
    partial class Profile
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
            this.idLabel = new System.Windows.Forms.Label();
            this.fullNameLabel = new System.Windows.Forms.Label();
            this.clearanceLabel = new System.Windows.Forms.Label();
            this.siteLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idLabel.Location = new System.Drawing.Point(12, 9);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(92, 16);
            this.idLabel.TabIndex = 0;
            this.idLabel.Text = "ID: INSERT ID";
            // 
            // fullNameLabel
            // 
            this.fullNameLabel.AutoSize = true;
            this.fullNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullNameLabel.Location = new System.Drawing.Point(12, 34);
            this.fullNameLabel.Name = "fullNameLabel";
            this.fullNameLabel.Size = new System.Drawing.Size(214, 16);
            this.fullNameLabel.TabIndex = 1;
            this.fullNameLabel.Text = "FULL NAME: INSERT FULL NAME";
            // 
            // clearanceLabel
            // 
            this.clearanceLabel.AutoSize = true;
            this.clearanceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearanceLabel.Location = new System.Drawing.Point(12, 59);
            this.clearanceLabel.Name = "clearanceLabel";
            this.clearanceLabel.Size = new System.Drawing.Size(228, 16);
            this.clearanceLabel.TabIndex = 2;
            this.clearanceLabel.Text = "CLEARANCE: INSERT CLEARANCE";
            // 
            // siteLabel
            // 
            this.siteLabel.AutoSize = true;
            this.siteLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siteLabel.Location = new System.Drawing.Point(12, 84);
            this.siteLabel.Name = "siteLabel";
            this.siteLabel.Size = new System.Drawing.Size(294, 16);
            this.siteLabel.TabIndex = 3;
            this.siteLabel.Text = "SITE: INSERT SITE LOCATION (NAME NOT ID)";
            // 
            // Profile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 111);
            this.Controls.Add(this.siteLabel);
            this.Controls.Add(this.clearanceLabel);
            this.Controls.Add(this.fullNameLabel);
            this.Controls.Add(this.idLabel);
            this.MaximumSize = new System.Drawing.Size(380, 150);
            this.MinimumSize = new System.Drawing.Size(380, 150);
            this.Name = "Profile";
            this.Text = "PROFILE";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label fullNameLabel;
        private System.Windows.Forms.Label clearanceLabel;
        private System.Windows.Forms.Label siteLabel;
    }
}