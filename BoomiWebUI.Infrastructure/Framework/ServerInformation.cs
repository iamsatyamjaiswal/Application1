/*-----------------------------------------------------------------
File Name       :  ServerInformation.cs
Created By      :  Naveen
Created on      :  2017-April-18
Revision History:  
------------------------------------------------------------------*/
using System;
using System.Web;

namespace BoomiWebUI.Infrastructure.Framework
{
    public class ServerInformation
    {
        #region  Private Members 
        private static HttpServerUtility httpServer;
        private static string applicationName;
        private static string applicationDebug;
        private static string logFolder;
        private static string tempFolder;
        private static string reportFolder;
        private static string logFolderAbsolute;
        private static string tempFolderAbsolute;
        private static string reportFolderAbsolute;
        private static string dbServerName;
        private static string dbName;
        private static string dbUser;
        private static string dbPassword;
        private static string sessionFlag;

        #endregion

        #region  Constructor 

        /// <summary>
        /// Prevents a default instance of the <see cref="ServerInformation"/> class from being created.
        /// </summary>
        private ServerInformation()
        {


        }
        #endregion

        #region  Public Properties 

        /// <summary>
        /// Gets or sets a value indicating whether [session flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [session flag]; otherwise, <c>false</c>.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">sessionFlag</exception>
        public static bool SessionFlag
        {
            get
            {
                if (sessionFlag == null)
                {
                    return false;
                }
                else
                {
                    return Convert.ToBoolean(sessionFlag);
                }
            }
            set
            {
                if (sessionFlag == null)
                {
                    sessionFlag = value.ToString();
                }
                else
                {
                    throw new  AllExceptions.CannotResetVariableException("sessionFlag");
                }
            }
        }

        /// <summary>
        /// Gets or sets the HTTP server.
        /// </summary>
        /// <value>
        /// The HTTP server.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">HttpServer</exception>
        public static HttpServerUtility HttpServer
        {
            get { return httpServer; }
            set
            {
                if (httpServer == null)
                {
                    httpServer = value;
                }
                else
                {
                    throw new AllExceptions.CannotResetVariableException("HttpServer");
                }
            }
        }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">ApplicationName</exception>
        public static string ApplicationName
        {
            get { return applicationName; }
            set
            {
                if (applicationName == null)
                {
                    applicationName = value;
                }
                else
                {
                    throw new AllExceptions.CannotResetVariableException("ApplicationName");
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [application debug].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [application debug]; otherwise, <c>false</c>.
        /// </value>
        public static bool ApplicationDebug
        {
            get { return Convert.ToBoolean(applicationDebug); }
            set { applicationDebug = value.ToString(); }
        }

        /// <summary>
        /// Gets or sets the log folder.
        /// </summary>
        /// <value>
        /// The log folder.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">LogFolder</exception>
        public static string LogFolder
        {
            get { return logFolder; }
            set
            {
                if (logFolder == null)
                {
                    logFolder = value;
                    logFolder = logFolder + (logFolder.EndsWith("/") ? "" : "/");
                    //  _logFolderAbsolute = HttpServer.MapPath(_logFolder)
                    logFolderAbsolute = HttpRuntime.AppDomainAppPath + logFolder.Replace("/", "\\");
                    //System.Web.HttpContext.Current.Request.PhysicalApplicationPath & _logFolder.Replace("/", "\")
                }
                else
                {
                    throw new AllExceptions.CannotResetVariableException("LogFolder");
                }
            }
        }

        /// <summary>
        /// Gets the log folder absolute.
        /// </summary>
        /// <value>
        /// The log folder absolute.
        /// </value>
        public static string LogFolderAbsolute
        {
            get { return logFolderAbsolute; }
        }

        /// <summary>
        /// Gets or sets the temporary folder.
        /// </summary>
        /// <value>
        /// The temporary folder.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">TempFolder</exception>
        public static string TempFolder
        {
            get { return tempFolder; }
            set
            {
                if (tempFolder == null)
                {
                    tempFolder = value;
                    tempFolder = tempFolder + (tempFolder.EndsWith("/") ? "" : "/");
                    //_tempFolderAbsolute = HttpServer.MapPath(_tempFolder)
                    tempFolderAbsolute = HttpRuntime.AppDomainAppPath + tempFolder.Replace("/", "\\");
                    //  System.Web.HttpContext.Current.Request.PhysicalApplicationPath & _tempFolder.Replace("/", "\")
                }
                else
                {
                    throw new AllExceptions.CannotResetVariableException("TempFolder");
                }
            }
        }

        /// <summary>
        /// Gets the temporary folder absolute.
        /// </summary>
        /// <value>
        /// The temporary folder absolute.
        /// </value>
        public static string TempFolderAbsolute
        {
            get { return tempFolderAbsolute; }
        }

        /// <summary>
        /// Gets or sets the report folder.
        /// </summary>
        /// <value>
        /// The report folder.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">reportFolder</exception>
        public static string ReportFolder
        {
            get { return reportFolder; }
            set
            {
                if (reportFolder == null)
                {
                    reportFolder = value;
                    reportFolder = reportFolder + (reportFolder.EndsWith("/") ? "" : "/");
                    //_reportFolderAbsolute = HttpServer.MapPath(_reportFolder)
                    reportFolderAbsolute = HttpRuntime.AppDomainAppPath + reportFolder.Replace("/", "\\");
                    // System.Web.HttpContext.Current.Request.PhysicalApplicationPath & _reportFolder.Replace("/", "\")
                }
                else
                {
                    throw new AllExceptions.CannotResetVariableException("reportFolder");
                }
            }
        }

        /// <summary>
        /// Gets the report folder absolute.
        /// </summary>
        /// <value>
        /// The report folder absolute.
        /// </value>
        public static string ReportFolderAbsolute
        {
            get { return reportFolderAbsolute; }
        }

        /// <summary>
        /// Gets or sets the name of the database server.
        /// </summary>
        /// <value>
        /// The name of the database server.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">DBServerName</exception>
        public static string DBServerName
        {
            get
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    return (string)HttpContext.Current.Session["DBServerName"];
                }
                else
                {
                    return dbServerName;
                }
            }
            set
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    HttpContext.Current.Session["DBServerName"] = value;
                }
                else
                {
                    if (dbServerName == null)
                    {
                        dbServerName = value.ToString();
                    }
                    else
                    {
                        throw new AllExceptions.CannotResetVariableException("DBServerName");
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the name of the database.
        /// </summary>
        /// <value>
        /// The name of the database.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">DBName</exception>
        public static string DBName
        {
            get
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    return (string)HttpContext.Current.Session["DBName"];
                }
                else
                {
                    return dbName;
                }
            }
            set
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    HttpContext.Current.Session["DBName"] = value;
                }
                else
                {
                    if (dbName == null)
                    {
                        dbName = value;
                    }
                    else
                    {
                        throw new AllExceptions.CannotResetVariableException("DBName");
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the database user.
        /// </summary>
        /// <value>
        /// The database user.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">DBUser</exception>
        public static string DBUser
        {
            get
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    return (string)HttpContext.Current.Session["DBUser"];
                }
                else
                {
                    return dbUser;
                }
            }
            set
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    HttpContext.Current.Session["DBUser"] = value;
                }
                else
                {
                    if (dbUser == null)
                    {
                        dbUser = value;
                    }
                    else
                    {
                        throw new AllExceptions.CannotResetVariableException("DBUser");
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the database password.
        /// </summary>
        /// <value>
        /// The database password.
        /// </value>
        /// <exception cref="BoomiWebUI.Infrastructure.AllExceptions.CannotResetVariableException">DBPassword</exception>
        public static string DBPassword
        {

            get
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    return (string)HttpContext.Current.Session["DBPassword"];
                }
                else
                {
                    return dbPassword;
                }
            }
            set
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    HttpContext.Current.Session["DBPassword"] = value;
                }
                else
                {
                    if (dbPassword == null)
                    {
                        dbPassword = value;
                    }
                    else
                    {
                        throw new AllExceptions.CannotResetVariableException("DBPassword");
                    }
                }
            }
        }

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        public static string ConnectionString
        {
            get
            {
                if (Convert.ToBoolean(SessionFlag))
                {
                    return "Server=" + HttpContext.Current.Session["DBServerName"] + ";Initial Catalog=" + HttpContext.Current.Session["DBName"] + ";UID=" + HttpContext.Current.Session["DBUser"] + ";Pwd= " + HttpContext.Current.Session["DBPassword"] + ";Integrated BoomiWebUI=FALSE" + ";Pooling=true; Min Pool Size=3; Max Pool Size=200; connection reset = true";

                }
                else
                {
                    return "Server=" + dbServerName + ";Initial Catalog=" + dbName + ";UID=" + dbUser + ";Pwd= " + dbPassword + ";Integrated BoomiWebUI=FALSE" + ";Pooling=true; Min Pool Size=3; Max Pool Size=200; connection reset = true";
                }
            }
        }

        public static string LoginUserImage { get; set; }
        //public static string DateFormat { get { return "dd/MM/yyyy"} }
        #endregion

    }
}
