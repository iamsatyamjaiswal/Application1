using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace BoomiWebUI.Infrastructure.Filter
{
  //  [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class AjaxValidateAntiForgeryTokenAttribute : FilterAttribute/*, IAuthorizationFilter*/
    {
       //public void OnAuthorization(AuthorizationContext filterContext)
       // {
       //     //try
       //     //{
       //     //    if (filterContext.HttpContext.Request.HttpMethod=="POST") // if it is ajax request.
       //     //    {
       //     //        this.ValidateRequestHeader(filterContext.HttpContext.Request); // run the validation.
       //     //    }
                
       //     //}
       //     //catch (HttpAntiForgeryException e)
       //     //{

       //     // //   throw e;

       //     // //   filterContext.HttpContext.Server.Transfer("~/Error");
       //     //    throw new HttpAntiForgeryException("Validation Failed,some malecisus activity occure.");

       //     //}
       // }

     //private void ValidateRequestHeader(HttpRequestBase request)
     //   {
     //       string cookieToken = string.Empty;
     //       string formToken = string.Empty;
     //       string tokenValue = request.Headers["VerificationToken"]; // read the header key and validate the tokens.
     //       if (!string.IsNullOrEmpty(tokenValue))
     //       {
     //           string[] tokens = tokenValue.Split(',');
     //           if (tokens.Length == 2)
     //           {
     //               cookieToken = tokens[0].Trim();
     //               formToken = tokens[1].Trim();
     //           }
     //       }

     //       System.Web.Helpers.AntiForgery.Validate(cookieToken, formToken); // this validates the request token.
     //   }
    }
}