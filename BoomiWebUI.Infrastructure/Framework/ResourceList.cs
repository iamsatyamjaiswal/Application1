/*-----------------------------------------------------------------
File Name       :  ResourceList.cs
Created By      :  Naveen
Created on      :  2017-April-18
Revision History:  
------------------------------------------------------------------*/

using System.Collections.Generic;
using System.Collections.Specialized;


namespace BoomiWebUI.Infrastructure.Framework
{
    public class ResourceList : System.Collections.CollectionBase
    {
        #region Variable and Objects

        private Dictionary<int, StringDictionary> objCollection = new Dictionary<int, StringDictionary>();

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceList"/> class.
        /// </summary>
        public ResourceList()
        {
            //objCollection = new Collection();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Addobjects the specified resource list.
        /// </summary>
        /// <param name="resourceList">The resource list.</param>
        public void Addobject(StringDictionary resourceList)
        {
            int intindex = objCollection.Count;
            objCollection.Add(intindex, resourceList);
        }

        /// <summary>
        /// Getstrings the value.
        /// </summary>
        /// <param name="intLanguage">The int language.</param>
        /// <param name="KeyValue">The keyval.</param>
        /// <returns></returns>
        public string GetstringValue(int intLanguage, string KeyValue)
        {
            try
            {
                StringDictionary tempDectionary = (StringDictionary)objCollection[intLanguage];
                return tempDectionary[KeyValue];
            }
            catch
            {
                return "";
            }
        }

        #endregion

    }
}
