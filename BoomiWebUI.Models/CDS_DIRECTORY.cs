using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class CDS_DIRECTORY
    {
        //public List<Languages> lstLanguage { get; set; }
        //public List<Department> lstDepartment { get; set; }

      
        public string CDSID { get; set; }

        public string RequestedCDSID { get; set; }
        public string LoginCDSID { get; set; }

        public int GID { get; set; }
        public string FULL_NAME { get; set; }
        public string LEGLNAME { get; set; }
        public string LEGFNAME { get; set; }
        public string LEGMI { get; set; }
        public string EMPTYPE { get; set; } = null;

        public string MGR_CDSID { get; set; }
        public string MGR_FLAG { get; set; }
        public string MRROLE { get; set; }
        public string USERID { get; set; }
        public string NODE { get; set; }


        public string PHONE_NUMBER { get; set; }
        public string FAX { get; set; }
        public string NID { get; set; }
        public string OFFICE { get; set; }
        public int? BLDG_CODE { get; set; } = null;

        public string BuildingCode { get; set; }

        public string DEPTCODE { get; set; }
        public string DEPTNAME { get; set; }
        public string DIVABBR { get; set; }
        public string DIVISION_NAME { get; set; }
        public string ORGANIZATION { get; set; }
        public string TITLE { get; set; }


        public string FUNCTION { get; set; }
        public int PAYLOC { get; set; }
        public int PERLOC { get; set; }
        public int PERCOMP { get; set; }
        public string PERSYSCC { get; set; } 


        public string HOMECC { get; set; }
        public string HOSTCC { get; set; }
        public string BUSUNIT { get; set; }
        public string HRDEPT { get; set; }
        public string PRIMARY_LANG { get; set; }

        public string PRIMARY_LANG_LABEL { get; set; }


        public string PAYTYPE { get; set; }
        public string AUXPHONE { get; set; }
        public string AUXPTYPE { get; set; }
        public string AUXPHON2 { get; set; }
        public string AUXPTYP2 { get; set; }


        public string AUXPHON3 { get; set; }
        public string AUXPTYP3 { get; set; }
        public string PAGERPIN { get; set; }
        public int FLAGUUP { get; set; }
        public int FLAGISE { get; set; }

        public string HRUPDATE_FLAG { get; set; }
        public string NTDOMAIN { get; set; }

        public string ADDITIONAL { get; set; }
        public DateTime UPDATE_DATE { get; set; }
        public string LAST_UPDATE_DATE { get; set; }
        public string UPDATE_CDS { get; set; }

        public int? COMPANY_ID { get; set; } = null;
        public string CompanyID { get; set; }
        public string DESCRIPTION2 { get; set; }
        public string STATUS { get; set; }
        public string MAIL_ADDRESS { get; set; }
        public string BLDG_NAME { get; set; }

        public string STREET_ADDRESS { get; set; }
        public string BLDG_Abbr { get; set; }

        public string COMPANY_NAME { get; set; }

        public string JOB_DESCRIPTION { get; set; }

        public string SPONSER_CDSID { get; set; }

        public string EXPIRATION_DATE { get; set; }

        public string CHERWELL_TICKET { get; set; }

    }
}
