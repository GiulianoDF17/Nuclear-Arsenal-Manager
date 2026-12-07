namespace Nuclear_Arsenal_Manager_program
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            this.titleLabel = new System.Windows.Forms.Label();
            this.idTextBox = new System.Windows.Forms.TextBox();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.positionComboBox = new System.Windows.Forms.ComboBox();
            this.securityQuestionLabel = new System.Windows.Forms.Label();
            this.logInButton = new System.Windows.Forms.Button();
            this.warningLabel = new System.Windows.Forms.Label();
            this.securityQuestionTexBox = new System.Windows.Forms.TextBox();
            this.idLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.positionLabel = new System.Windows.Forms.Label();
            this.logInLabel = new System.Windows.Forms.Label();
            this.verifyButton = new System.Windows.Forms.Button();
            this.wrongInfoLabel = new System.Windows.Forms.Label();
            this.wrongAnswerLabel = new System.Windows.Forms.Label();
            this.languageComboBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            resources.ApplyResources(this.titleLabel, "titleLabel");
            this.titleLabel.Name = "titleLabel";
            // 
            // idTextBox
            // 
            this.idTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.idTextBox, "idTextBox");
            this.idTextBox.Name = "idTextBox";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.passwordTextBox, "passwordTextBox");
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.UseSystemPasswordChar = true;
            // 
            // positionComboBox
            // 
            this.positionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.positionComboBox, "positionComboBox");
            this.positionComboBox.FormattingEnabled = true;
            this.positionComboBox.Items.AddRange(new object[] {
            resources.GetString("positionComboBox.Items"),
            resources.GetString("positionComboBox.Items1"),
            resources.GetString("positionComboBox.Items2")});
            this.positionComboBox.Name = "positionComboBox";
            // 
            // securityQuestionLabel
            // 
            resources.ApplyResources(this.securityQuestionLabel, "securityQuestionLabel");
            this.securityQuestionLabel.Name = "securityQuestionLabel";
            // 
            // logInButton
            // 
            resources.ApplyResources(this.logInButton, "logInButton");
            this.logInButton.Name = "logInButton";
            this.logInButton.UseVisualStyleBackColor = true;
            this.logInButton.Click += new System.EventHandler(this.logInButton_Click);
            // 
            // warningLabel
            // 
            resources.ApplyResources(this.warningLabel, "warningLabel");
            this.warningLabel.Name = "warningLabel";
            // 
            // securityQuestionTexBox
            // 
            this.securityQuestionTexBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.securityQuestionTexBox, "securityQuestionTexBox");
            this.securityQuestionTexBox.Name = "securityQuestionTexBox";
            // 
            // idLabel
            // 
            resources.ApplyResources(this.idLabel, "idLabel");
            this.idLabel.Name = "idLabel";
            // 
            // passwordLabel
            // 
            resources.ApplyResources(this.passwordLabel, "passwordLabel");
            this.passwordLabel.Name = "passwordLabel";
            // 
            // positionLabel
            // 
            resources.ApplyResources(this.positionLabel, "positionLabel");
            this.positionLabel.Name = "positionLabel";
            // 
            // logInLabel
            // 
            resources.ApplyResources(this.logInLabel, "logInLabel");
            this.logInLabel.Name = "logInLabel";
            // 
            // verifyButton
            // 
            resources.ApplyResources(this.verifyButton, "verifyButton");
            this.verifyButton.Name = "verifyButton";
            this.verifyButton.UseVisualStyleBackColor = true;
            this.verifyButton.Click += new System.EventHandler(this.verifyButton_Click);
            // 
            // wrongInfoLabel
            // 
            resources.ApplyResources(this.wrongInfoLabel, "wrongInfoLabel");
            this.wrongInfoLabel.ForeColor = System.Drawing.Color.Red;
            this.wrongInfoLabel.Name = "wrongInfoLabel";
            // 
            // wrongAnswerLabel
            // 
            resources.ApplyResources(this.wrongAnswerLabel, "wrongAnswerLabel");
            this.wrongAnswerLabel.ForeColor = System.Drawing.Color.Red;
            this.wrongAnswerLabel.Name = "wrongAnswerLabel";
            // 
            // languageComboBox
            // 
            this.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languageComboBox.FormattingEnabled = true;
            this.languageComboBox.Items.AddRange(new object[] {
            resources.GetString("languageComboBox.Items"),
            resources.GetString("languageComboBox.Items1"),
            resources.GetString("languageComboBox.Items2")});
            resources.ApplyResources(this.languageComboBox, "languageComboBox");
            this.languageComboBox.Name = "languageComboBox";
            this.languageComboBox.SelectionChangeCommitted += new System.EventHandler(this.languageComboBox_SelectionChangeCommitted);
            // 
            // LogIn
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.languageComboBox);
            this.Controls.Add(this.wrongAnswerLabel);
            this.Controls.Add(this.wrongInfoLabel);
            this.Controls.Add(this.verifyButton);
            this.Controls.Add(this.logInLabel);
            this.Controls.Add(this.positionLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.securityQuestionTexBox);
            this.Controls.Add(this.warningLabel);
            this.Controls.Add(this.logInButton);
            this.Controls.Add(this.securityQuestionLabel);
            this.Controls.Add(this.positionComboBox);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.idTextBox);
            this.Controls.Add(this.titleLabel);
            this.Name = "LogIn";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.TextBox idTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.ComboBox positionComboBox;
        private System.Windows.Forms.Label securityQuestionLabel;
        private System.Windows.Forms.Button logInButton;
        private System.Windows.Forms.Label warningLabel;
        private System.Windows.Forms.TextBox securityQuestionTexBox;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.Label logInLabel;
        private System.Windows.Forms.Button verifyButton;
        private System.Windows.Forms.Label wrongInfoLabel;
        private System.Windows.Forms.Label wrongAnswerLabel;
        private System.Windows.Forms.ComboBox languageComboBox;
    }
}

