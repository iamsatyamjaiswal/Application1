using System;
using System.Web;
using System.Web.Mvc;
using System.Collections;
using System.Data;
using System.Collections.Specialized;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using BoomiWebUI.Infrastructure.Framework;

namespace BoomiWebUI.Infrastructure.Helpers
{
    public class ConfigurationHelper
    {
        #region  Static Members 
        public static StringDictionary fwConfigList;
        public static StringDictionary configList;
        #endregion

        #region Private Methods

        /// <summary>
        /// Loads the Framework config.
        /// </summary>
        private static void LoadFWconfig()
        {
            try
            {
                string baseDirectoryPath = AppDomain.CurrentDomain.BaseDirectory; //HttpContext.Current.Session["ServerPath"].ToString();  ///HttpContext.Current.Server.MapPath(""); 
                fwConfigList = LoadXML.LoadFiles(baseDirectoryPath + "\\App_LocalResources\\BoomiWebUIFrameworkConfiguration.xml");

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Loads the application configuration.
        /// </summary>
        private static void LoadAppConfiguration()
        {
            try
            {
                string strServerpath = null;
                configList = LoadXML.LoadFiles(strServerpath + "\\" + GetFWConfiguration("MIND.Web.FilePath.Application.Configuration"));
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        #endregion

        #region Public Static Methods

        /// <summary>
        /// Gets the Framework  configuration. 
        /// </summary>
        public static string GetFWConfiguration(string parameter)
        {
            string strValue = null;

            try
            {
                if ((fwConfigList == null) == true)
                {
                    fwConfigList = new StringDictionary();
                    LoadFWconfig();
                }
                strValue = fwConfigList[parameter];

                if (strValue == null)
                {
                    throw new Exception();
                }
                else
                {
                    return strValue;
                }

            }
            catch
            {
                throw new AllExceptions.InvalidConfigurationException(parameter);

            }
        }



        /// <summary>
        /// Get App Configuration Here
        /// </summary>
        public static string GetAppConfiguration(string parameter)
        {
            string strValue = null;

            try
            {
                if ((configList == null) == true)
                {
                    LoadAppConfiguration();
                }

                strValue = configList[parameter];

                if (strValue == null)
                {
                    throw new AllExceptions.InvalidConfigurationException(parameter);
                }
                else
                {
                    return strValue;
                }

            }
            catch
            {
                throw new AllExceptions.InvalidConfigurationException(parameter);
            }
        }



        #endregion
    }
}
