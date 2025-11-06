/*-----------------------------------------------------------------
File Name       :  ApplicationDate.cs
Created By      :  Navin Kumar  
Created on      :  Sep-2017
Revision History:  
------------------------------------------------------------------*/

using System;

namespace BoomiWebUI.Infrastructure.Common
{
    /// <summary>
    /// used to maintain application date
    /// </summary>
    public class ApplicationDate
    {

        #region  Private Members 

        /// <summary>
        /// The date format
        /// </summary>
        private static string dateFormat;
       
        /// <summary>
        /// The date seperator
        /// </summary>
        private static string dateSeperator;
        
        /// <summary>
        /// The ymd
        /// </summary>
        private static string ymd;

        #endregion

        #region  Constructor 

        // Cannot create an instance of this class        
        /// <summary>
        /// Prevents a default instance of the <see cref="ApplicationDate"/> class from being created.
        /// </summary>
        private ApplicationDate()
        {
        }

        #endregion


        #region  Properties 

        /// <summary>
        /// Gets or sets the base date format.
        /// </summary>
        /// <value>
        /// The base date format.
        /// </value>
        /// <exception cref="System.Exception">
        /// Invalid format
        /// or
        /// CannotResetVariableException
        /// </exception>
        public static string BaseDateFormat
        {
            // DateFormat
            get { return dateFormat; }

            set
            {
                if (dateFormat == null)
                {
                    ymd = value.Substring(0, 1).ToUpper();

                    switch (ymd)
                    {
                        case "Y":
                            dateFormat = "yyyy-MM-dd";
                            break;
                        case "M":
                            dateFormat = "MM-dd-yyyy";
                            break;
                        case "D":
                            dateFormat = "dd-MM-yyyy";
                            break;
                        default:
                            throw new Exception("Invalid format");
                    }

                    dateSeperator = value.ToUpper().Replace("YYYY", "").Replace("MM", "").Replace("DD", "").Substring(0, 1);
                }
                else
                {
                    throw new Exception("CannotResetVariableException");/// CannotResetVariableException("DateFormat");
                }
            }
        }


        /// <summary>
        /// Gets the base date time format.
        /// </summary>
        /// <value>
        /// The base date time format.
        /// </value>
        public static string BaseDateTimeFormat
        {
            // DateTime Format
            get { return ApplicationDate.BaseDateFormat + " HH:mm:ss"; }
        }



        /// <summary>
        /// Gets the current SQL.
        /// </summary>
        /// <value>
        /// The current SQL.
        /// </value>
        public static string CurrentSql
        {
            // SQL Equivalent
            get
            {
                string strReturn = null;

                switch (ymd.ToUpper())
                {
                    case "Y":
                        strReturn = (dateSeperator == "-" ? "120" : "111");
                        break;
                    case "M":
                        strReturn = (dateSeperator == "-" ? "110" : "101");
                        break;
                    case "D":
                        strReturn = (dateSeperator == "-" ? "105" : "103");
                        break;
                }

                return strReturn;
            }
        }

        /// <summary>
        /// Gets the current cr.
        /// </summary>
        /// <value>
        /// The current cr.
        /// </value>
        public static string CurrentCR
        {
            // Crystal Report Equivalent
            get
            {
                string strReturn = null;

                switch (ymd.ToUpper())
                {
                    case "Y":
                        strReturn = "0";
                        break;
                    case "D":
                        strReturn = "1";
                        break;
                    case "M":
                        strReturn = "2";
                        break;
                    default:
                        strReturn = "0";
                        break;
                }

                return strReturn;
            }
        }


        /// <summary>
        /// Gets the current vb.
        /// </summary>
        /// <value>
        /// The current vb.
        /// </value>
        public static string CurrentVB
        {
            // VB Equivalent
            get { return dateFormat; }
        }


        /// <summary>
        /// Gets the current date.
        /// </summary>
        /// <value>
        /// The current date.
        /// </value>
        public static string CurrentDate
        {
            // Date in Current Format
            get { return string.Format(ApplicationDate.BaseDateFormat, DateTime.Now); }
        }


        /// <summary>
        /// Gets the current time.
        /// </summary>
        /// <value>
        /// The current time.
        /// </value>
        public static string CurrentTime
        {
            // Current Time in HH:mm Format
            get { return string.Format("HH:mm", DateTime.Now); }
        }

        #endregion


        #region  Methods 

        /// <summary>
        /// Dates to current.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <returns></returns>
        public static string DateToCurrent(System.DateTime dt)
        {
            // Date type to Current Format
            string strDt = null;

            switch (ymd.ToUpper())
            {
                case "Y":
                    strDt = dt.Year.ToString().Substring(2) + dateSeperator + dt.Month.ToString().PadLeft(2, '0') + dateSeperator + dt.Day.ToString().PadLeft(2, '0');
                    break;
                case "D":
                    strDt = dt.Day.ToString().PadLeft(2, '0') + dateSeperator + dt.Month.ToString().PadLeft(2, '0') + dateSeperator + dt.Year.ToString().Substring(2);
                    break;
                case "M":
                    strDt = dt.Month.ToString().PadLeft(2, '0') + dateSeperator + dt.Day.ToString().PadLeft(2, '0') + dateSeperator + dt.Year.ToString().Substring(2);
                    break;
            }

            return strDt;
        }


        /// <summary>
        /// Currents to date.
        /// </summary>
        /// <param name="strDate">The string.</param>
        /// <returns></returns>
        public static System.DateTime CurrentToDate(string strDate)
        {
            // Current Format to Date type
            System.DateTime dt = default(System.DateTime);

            string[] finalDate = strDate.Split(Convert.ToChar(dateSeperator));

            switch (ymd.ToUpper())
            {
                case "Y":
                    dt = Convert.ToDateTime(finalDate[0] + dateSeperator + finalDate[1] + dateSeperator + finalDate[2]);

                    //dt = DateSerial(aDt(0), aDt(1), aDt(2));
                    break;
                case "D":
                    dt = Convert.ToDateTime(finalDate[2] + dateSeperator + finalDate[1] + dateSeperator + finalDate[0]);

                    break;
                case "M":
                    dt = Convert.ToDateTime(finalDate[2] + dateSeperator + finalDate[0] + dateSeperator + finalDate[1]);
                    //dt = DateSerial(aDt(2), aDt(0), aDt(1));
                    break;
            }

            return dt;
        }



        /// <summary>
        /// Dates to SQL.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <returns></returns>
        public static string DateToSQL(System.DateTime dt)
        {
            // Date type to SQL Format
            return dt.Year.ToString().Substring(2) + dateSeperator + dt.Month.ToString().PadLeft(2, '0') + dateSeperator + dt.Day.ToString().PadLeft(2, '0');
        }


        /// <summary>
        /// Currents to SQL.
        /// </summary>
        /// <param name="startDate">The string dt.</param>
        /// <returns></returns>
        public static string CurrentToSQL(string startDate)
        {
            // Current Format to SQL Format
            // string[] aDt = Strings.Split(str, _dateSeperator);

            string[] finalDate = startDate.Split(Convert.ToChar(dateSeperator));
            string strDate = null;

            switch (ymd.ToUpper())
            {
                case "Y":
                    strDate = finalDate[0] + dateSeperator + finalDate[1] + dateSeperator + finalDate[2];
                    break;
                case "D":
                    strDate = finalDate[2] + dateSeperator + finalDate[1] + dateSeperator + finalDate[0];
                    break;
                case "M":
                    strDate = finalDate[2] + dateSeperator + finalDate[0] + dateSeperator + finalDate[1];
                    break;
            }

            return strDate;
        }


        /// <summary>
        /// Currents to MMM yyyy.
        /// </summary>
        /// <param name="startDate">The string.</param>
        /// <returns></returns>
        public static string CurrentToMmmYyyy(string startDate)
        {
            // Current Format to Year and Month
            System.DateTime dtDate = ApplicationDate.CurrentToDate(startDate);
            string strDt = null;

            switch (ymd.ToUpper())
            {
                case "Y":
                    strDt = dtDate.ToString("yyyy") + dateSeperator + dtDate.ToString("MMM");
                    break;
                case "D":
                    strDt = dtDate.ToString("MMM") + dateSeperator + dtDate.ToString("yyyy");
                    break;
                case "M":
                    strDt = dtDate.ToString("MMM") + dateSeperator + dtDate.ToString("yyyy");
                    break;
            }

            return strDt;
        }



        /// <summary>
        /// Currents to MMM dd.
        /// </summary>
        /// <param name="startDate">The string.</param>
        /// <returns></returns>
        public static string CurrentToMmmDd(string startDate)
        {
            // Current Format to Day and Month
            System.DateTime dtDate = ApplicationDate.CurrentToDate(startDate);
            string strDt = null;

            switch (ymd.ToUpper())
            {
                case "Y":
                    strDt = dtDate.ToString("MMM") + dateSeperator + dtDate.ToString("dd");
                    break;
                case "D":
                    strDt = dtDate.ToString("dd") + dateSeperator + dtDate.ToString("MMM");
                    break;
                case "M":
                    strDt = dtDate.ToString("MMM") + dateSeperator + dtDate.ToString("dd");
                    break;
            }

            return strDt;
        }

        #endregion

    }

}
