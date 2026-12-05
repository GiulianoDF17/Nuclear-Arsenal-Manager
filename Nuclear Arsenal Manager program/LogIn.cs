using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void verifyButton_Click(object sender, EventArgs e)
        {
            if (true)   // Verify with database
            {
                securityQuestionLabel.Visible = true;
                securityQuestionTexBox.Visible = true;
                logInButton.Visible = true;
            }
            else
            {
                wrongInfoLabel.Visible = true;
            }
        }

        private void logInButton_Click(object sender, EventArgs e)
        {
            if (true)   // Verify with database
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                wrongAnswerLabel.Visible = true;
            }
        }
    }
}
