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
    public partial class Dashboard : Form
    {
        // Reference of the PersonnelRecord
        public PersonnelRecord NewRecord { get; set; }

        public Dashboard(PersonnelRecord newRecord)
        {
            InitializeComponent();
            NewRecord = newRecord;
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
    }
}
