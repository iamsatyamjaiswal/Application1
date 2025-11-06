using BoomiWebUI.DataObject;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BoomiWebUI.Infrastructure.Helpers
{
    public class ExceptionHelper : IDisposable
    {

        #region  Variable
        private bool disposed;
        private static string conString = CommonFunction.GetConnectionString();
        #endregion

        #region   Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHelper"/> class.
        /// </summary>
        public ExceptionHelper()
        {
            disposed = false;
        }

        #endregion

        #region Public Static Methods

        /// <summary>
        /// Method For Save Exception Detail In DB 
        /// </summary>
        public static void SaveExceptionDetailInDB(Exception ex, string userID=null)
        {

            //SqlParameter[] oparams = new SqlParameter[5];
            //using (SqlHelper sqlHelper = new SqlHelper(conString))
            //{
            //    string reqUrl = HttpContext.Current.Request.Url.ToString();
            //    oparams[0] = new SqlParameter("@EXCEPTIONMSG", ex.Message.ToString());
            //    oparams[1] = new SqlParameter("@EXCEPTIONTYPE", ex.GetType().Name.ToString());
            //    oparams[2] = new SqlParameter("@EXCEPTIONSOURCE", ex.StackTrace.ToString());
            //    oparams[3] = new SqlParameter("@EXCEPTIONURL", reqUrl);
            //    oparams[4] = new SqlParameter("@USERID", userID);
            //    sqlHelper.ExecuteNonQuery("Proc_IT_Save_Exception_Detail", ref oparams);
            //}
        }
        #endregion

        #region IDisposable Implementation 

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            GC.SuppressFinalize(this);
        }
        #endregion

        #region   DeConstructor 

        /// <summary>
        /// Finalizes an instance of the <see cref="CustomBoomiWebUI"/> class.
        /// </summary>
        ~ExceptionHelper()
        {
            this.Dispose();
        }
        #endregion


    }
}
