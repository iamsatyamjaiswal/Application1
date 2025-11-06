using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class RegisterData
    {
        public int TRIES { get; set; }

        public string HINT { get; set; }

        public string CDSID { get; set; }

        public string PIN { get; set; }

        public string ALTERNATE_EMAIL { get; set; }

        public string MAIL_ADDRESS { get; set; }

        public string MOBILE_PROVIDER { get; set; }

        public string MOBILE_PHONE { get; set; }

        public char MANAGER_RESET { get; set; }

        public string QUESTION { get; set; }

        public string ANSWER { get; set; }

        public string COWORKER { get; set; }

        public string EMPTYPE { get; set; }

        public bool isEurpean_user { get; set; }

        public bool isEurpean_user_BType { get; set; }


        public string Submitter { get; set; }

    }
}
