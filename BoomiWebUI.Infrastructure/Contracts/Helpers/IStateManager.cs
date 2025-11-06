/*-----------------------------------------------------------------
File Name       :  IStateManager.cs
Created By      :  Kuldeep Sharma
Created on      :  2017-March-18
Revision History:  
------------------------------------------------------------------*/

namespace BoomiWebUI.Infrastructure.Contracts.Helpers
{
    /// <summary>
    ///     An interface to provide access to a state storage implementation
    /// </summary>
    public interface IStateManager
    {
        #region   Methods

        /// <summary>
        ///     Gets or sets the value associated with the specified key.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The value associated with the specified key.</returns>
        T Get<T>(string key);

        /// <summary>
        ///     Gets a value indicating whether the value associated with the specified key is in the state manager.
        /// </summary>
        /// <param name="key">key</param>
        /// <returns>Result</returns>
        bool IsSet(string key);

        /// <summary>
        ///     Removes the value with the specified key from the state manager.
        /// </summary>
        /// <param name="key">/key</param>
        void Remove(string key);

        #endregion
    }

}