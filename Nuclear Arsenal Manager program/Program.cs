using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool keepRunning = true;

            while (keepRunning)
            {
                using (LogIn logIn = new LogIn())
                {
                    if (logIn.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                using (Dashboard dashboard = new Dashboard())
                {
                    if (dashboard.ShowDialog() != DialogResult.Retry)
                    {
                        keepRunning = false;
                    }
                }
            }
        }
    }
}
