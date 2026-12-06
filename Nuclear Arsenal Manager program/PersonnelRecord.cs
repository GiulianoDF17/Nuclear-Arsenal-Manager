using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nuclear_Arsenal_Manager_program
{
    public class PersonnelRecord
    {
        public int StaffId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Clearance { get; set; }
        public string SecurityQuestion { get; set; }
        public int? SiteId { get; set; }
        public string SiteName { get; set; }

        public PersonnelRecord()
        {

        }
    }
}
