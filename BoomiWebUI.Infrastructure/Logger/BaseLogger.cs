/*-----------------------------------------------------------------
File Name       :  BaseLogger.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-16
Revision History:  
------------------------------------------------------------------*/

using System;
using log4net;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Enums.Logger;

namespace BoomiWebUI.Infrastructure.Logger
{
    public abstract class BaseLogger
    {
        /// <summary>
        /// The log
        /// </summary>
        protected static ILog _log;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseLogger"/> class.
        /// </summary>
        protected BaseLogger()
        {
            _log = log4net.LogManager.GetLogger(typeof(BaseLogger));
        }


        /// <summary>
        /// Logs the information.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public void LogInfo(string message, LogType logType = LogType.Error, string memberName = "", string sourceFilePath = "",
          int sourceLineNumber = 0)
        {
            Log(message, LogType.Information);
        }

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public void LogError(string message, LogType logType = LogType.Error, string memberName = "", string sourceFilePath = "",
            int sourceLineNumber = 0)
        {
            Log(message, LogType.Error);

        }
        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public void LogError(Exception exception, LogType logType = LogType.Error, string memberName = "", string sourceFilePath = "",
         int sourceLineNumber = 0)
        {
            Log(exception, LogType.Error);

        }


        /// <summary>
        /// Logs the warning.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public void LogWarning(string message, LogType logType = LogType.Error, string memberName = "", string sourceFilePath = "",
            int sourceLineNumber = 0)
        {
            Log(message, LogType.Warning);

        }

        /// <summary>
        /// Logs the specified exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public abstract void Log(Exception exception, LogType logType = LogType.Error, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "",
            [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0);



        /// <summary>
        /// Logs the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="memberName">Name of the member.</param>
        /// <param name="sourceFilePath">The source file path.</param>
        /// <param name="sourceLineNumber">The source line number.</param>
        public abstract void Log(string message, LogType logType = LogType.Error,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "",
            [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "",
            [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0);
    }
}
