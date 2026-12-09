using System;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public partial class Profile : Form
    {
        private readonly PersonnelRecord record;

        public Profile(PersonnelRecord personnelRecord)
        {
            InitializeComponent();
            record = personnelRecord;
            ChangeLanguage();
        }

        public void ChangeLanguage()
        {
            this.Text = Translations.Get("PROFILE");
            idLabel.Text = Translations.Get("ID: {0}", record.UserId);
            fullNameLabel.Text = Translations.Get("FULL NAME: {0}", record.FullName);
            clearanceLabel.Text = Translations.Get("CLEARANCE: {0}", Translations.Get(record.Clearance));
            siteLabel.Text = Translations.Get("SITE: {0}", record.SiteName);
        }
    }
}