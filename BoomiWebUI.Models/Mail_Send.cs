using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class Mail_Send
    {
        public string CDSID { get; set; }
        public string FROM_ADDRESS { get; set; }
        public string ALTERNATE_EMAIL { get; set; }

        public string MAIL_ADDRESS { get; set; }

        public string Subject { get; set; }

        public string Message_Body { get; set; }

        public List<CDSFields> lstCdsFields { get; set; }
    }
}
