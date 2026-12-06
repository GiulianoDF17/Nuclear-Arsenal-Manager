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
    public partial class Profile : Form
    {
        public Profile(PersonnelRecord personnelRecord)
        {
            InitializeComponent();

            idLabel.Text = "ID: " + personnelRecord.UserId;
            fullNameLabel.Text = "FULL NAME: " + personnelRecord.FullName;
            clearanceLabel.Text = "CLEARANCE: " + personnelRecord.Clearance;
            siteLabel.Text = "SITE: " + personnelRecord.SiteName;
        }
    }
}
