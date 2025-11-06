/*-----------------------------------------------------------------
File Name       :  ICacheHelper.cs
Created By      :  Kuldeep Sharma
Created on      :  2017-March-16
Revision History:  
------------------------------------------------------------------*/

using System.Web.Caching;

namespace BoomiWebUI.Infrastructure.Contracts.Helpers
{
    public interface ICacheHelper : IStateManager
    {
        #region   Properties  

        Cache Cache { get; set; }

        #endregion

        #region   Methods 

        /// <summary>
        ///     Adds the specified key and object to the Session.
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="data">Data</param>
        /// <param name="overWrite"></param>
        void Set(string key, object data, bool overWrite = true);

        #endregion
    }
}