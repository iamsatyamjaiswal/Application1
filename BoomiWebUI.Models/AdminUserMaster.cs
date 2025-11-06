using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
  public class AdminUserMaster
    {
        public int ID { get; set; }
        public string CDSID { get; set; }
        public string Role_Name { get; set; }
        public int Role_Id { get; set; }
        public string BuildingCode { get; set; }
        public string BuildingName { get; set; }
    }
}
