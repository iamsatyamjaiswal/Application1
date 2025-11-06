/*-----------------------------------------------------------------
File Name       :  BaseResponse.cs
Created By      :  Nisha
Created on      :  2017-March-16
Revision History:  
------------------------------------------------------------------*/



namespace BoomiWebUI.Infrastructure.Models.BaseMessages
{
    /// <summary>
    /// Create Enum for Status Class
    /// </summary>
    public enum Status
    {
        Success,
        Failure
    }
    public abstract class BaseResponse
    {
        #region  Properties 

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets the status message.
        /// </summary>
        /// <value>
        /// The status message.
        /// </value>
        public string StatusMessage { get; set; }

        #endregion

    }
}