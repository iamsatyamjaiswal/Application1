using System;
using System.Web;
using System.Web.Mvc;
using System.Collections;
using System.Data;
using System.Collections.Specialized;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.DataObject;
using System.Data.SqlClient;
using BoomiWebUI.Infrastructure.Enums.Emails;
using System.IO;
using System.IO.Compression;
using System.IO.Packaging;
using System.Collections.Generic;
using BoomiWebUI.Models;

namespace BoomiWebUI.Infrastructure.Helpers
{
    public static class EmailHelper
    {
        #region  Variable
        private static string _SMTPClient = string.Empty;
        private static string _BCCEmail = string.Empty;
        private static string _defaultMailFrom = string.Empty;
        private static string _conString = CommonFunction.GetConnectionString();
       // private static string _uploadPath = CommonFunction.GetUploadPath();
        #endregion

        #region   Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHelper"/> class.
        /// </summary>
        static EmailHelper()
        {
            _SMTPClient = ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.Dafault.SMTPSERVER");
            _BCCEmail = ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.Dafault.BCCEmail");
            _defaultMailFrom = ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.Dafault.MailFrom");
        }

        #endregion

        #region Public Static Methods

       

       
    }
    #endregion
}






