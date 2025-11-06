/*-----------------------------------------------------------------
File Name       :  TextLogger.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-20
Revision History:  
------------------------------------------------------------------*/

//using iGHS.Shared.Cache;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Enums.Logger;
//using BoomiWebUI.Infrastructure.Enums.GlobalSetting;
using System;
using System.Linq;
//using iGHS.Shared.GlobalSettings;

namespace BoomiWebUI.Infrastructure.Logger
{
    public class TextLogger : BaseLogger, ILogger
    {
        /// <summary>
        /// Logs the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public override void Log(string message, LogType logType = LogType.Error,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "",
            [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "",
            [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
        {

            if (logType == LogType.Error)
            {
                _log.Error(message);
            }
            else if (logType == LogType.Warning)
            {
                _log.Warn(message);
            }
            else {
                _log.Info(message);
            }
            
           // string[] logTypeFromConfig = new GlobalSettingsManager().Get<string>(nameof(GlobalSettingKeys.LogType)).Split(new char[] { '|' });
        ////  if (logTypeFromConfig.Contains(logType.ToString()))
        //    {
              //  _log.Error(message);
          //  }
        }


        /// <summary>
        /// Logs the specified exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public override void Log(Exception exception, LogType logType = LogType.Error, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "",
            [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
        {
            string message =
        "Exception type " + exception.GetType() + Environment.NewLine +
        "Exception message: " + exception.Message + Environment.NewLine +
        "Stack trace: " + exception.StackTrace + Environment.NewLine;
            if (exception.InnerException != null)
            {
                message += "---BEGIN InnerException--- " + Environment.NewLine +
                           "Exception type " + exception.InnerException.GetType() + Environment.NewLine +
                           "Exception message: " + exception.InnerException.Message + Environment.NewLine +
                           "Stack trace: " + exception.InnerException.StackTrace + Environment.NewLine +
                           "---END Inner Exception";
            }
           // string[] logTypeFromConfig = new GlobalSettingsManager().Get<string>(nameof(GlobalSettingKeys.LogType)).Split(new char[] { '|' });
            //if (logTypeFromConfig.Contains(logType.ToString()))
            //{
                _log.Error(message);
            //}
        }
    }

}

