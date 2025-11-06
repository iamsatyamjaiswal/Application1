/*-----------------------------------------------------------------
File Name       :  FilterConfig.cs
Created By      :  Naveen
Created on      :  2017-April-18
Revision History:  
------------------------------------------------------------------*/

using System.Web.Mvc;

namespace BoomiWebUI.Infrastructure.Framework
{
    public class FilterConfig
    {
        /// <summary>
        /// Registers the global filters.
        /// </summary>
        /// <param name="filters">The filters.</param>
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
          //  filters.Add(new CustomExceptionFilter());
            filters.Add(new HandleErrorAttribute());
           // filters.Add(new CustomAutheticationFilter());
            //filters.Add(new CustomAutherizationFilter());
            //filters.Add(new CustomResultFilter());
           // filters.Add(new CustomActionFilter());
        }
    }
}
