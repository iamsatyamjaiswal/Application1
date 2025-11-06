using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace BoomiWebUI.Models.MesReporting.Reports
{
    public class MES_Report_CockpitBackflush
    {
        public string MES_ID { get; set; }
        public string INTERFACE_KEY { get; set; }
        public int BOOMI_ID { get; set; }
        public string DOMAIN { get; set; }
        public string SITE { get; set; }
        public string PART_NO { get; set; }

        private DateTime _date1;
        public string REPORTDATE
        {
            get
            {
                return _date1.ToString("M/d/yyyy", CultureInfo.InvariantCulture);
            }
            set
            {
                _date1 = DateTime.ParseExact(value, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            }
        }
        public string SHIFT { get; set; }
        public string QTY { get; set; }
        public string LINE { get; set; }
        public string ERROR_DESCRIPTION { get; set; }
        public string BOOMI_TIMESTAMP { get; set; }

        private DateTime _date2;
        public string PLANT_LOCAL_TIMESTAMP
        {
            get
            {
                //fetch timezones from json 
                List<Timezone> lstTimezone = new List<Timezone>();

                // Get the base directory of the running application
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string[] pathSegments = baseDirectory.Split(Path.DirectorySeparatorChar);
                string trimmedPath = string.Join(Path.DirectorySeparatorChar.ToString(), pathSegments, 0, pathSegments.Length - 2);
                string filePath = Path.Combine(baseDirectory, "Scripts", "timezones.json");

                using (StreamReader r = new StreamReader(filePath))
                {
                    string json = r.ReadToEnd();
                    lstTimezone = JsonConvert.DeserializeObject<List<Timezone>>(json);
                }

                // Determine the custom string based on the Key attribute
                string customString = "";
                var result = lstTimezone.Find(zone => zone.Interface_name == INTERFACE_KEY);
                customString = result.ABBRIVATION;

                // Format the date with the fixed format and custom string
                return $"{_date2:dd-MMM-yy hh.mm.ss.ffffff tt} {customString}";
            }
            set
            {
                _date2 = DateTime.ParseExact(value, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            }
        }
        public string ACTION_REQUESTED { get; set; }
        public string ACTION_TAKEN { get; set; }
        public string ACTION_STATUS { get; set; }
        public string QAD_REFERENCE { get; set; }
        public string ERROR_TYPE { get; set; }

    }
}