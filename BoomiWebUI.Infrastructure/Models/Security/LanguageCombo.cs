/*-----------------------------------------------------------------
File Name       :  LanguageCombo.cs
Created By      :  Jay Prakash
Created on      :  2017-March-19
Revision History:  
------------------------------------------------------------------*/

namespace BoomiWebUI.Infrastructure.Models.Security
{
    public class LanguageCombo
    {
        #region Private Variable 

        private string id;

        private string value;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
                //NotifyPropertyChanged("Id");
            }
        }

        
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value
        {
            get
            {
                return value;
            }
            set
            {
                this.value = value;
                //NotifyPropertyChanged("Value");
            }
        }

        #endregion

    }
}
