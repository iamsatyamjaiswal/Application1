
using Ninject;
using Ninject.Web.Mvc.FilterBindingSyntax;
using System.Web.Mvc;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Filter;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using BoomiWebUI.Infrastructure.Logger;
using BoomiWebUI.Infrastructure.Filters;

namespace BoomiWebUI.Infrastructure.Startup
{
    public class NinjectBootStrapperExtension
    {
        // private static object services;
        #region Public Static Methods

        public static void Register(IKernel kernel)
        {
            kernel.Bind<ILogger>().To<TextLogger>();
           // kernel.Bind<ISessionHelper>().To<SessionHelper>();
            //kernel.BindFilter<CustomActionFilter>(FilterScope.Global, 1).InRequestScope();
            //kernel.BindFilter<CustomAuthorizationFilter>(FilterScope.Global, 1).InRequestScope();
            //kernel.BindFilter<CustomAuthenticationFilter>(FilterScope.Global, 1).InRequestScope();
            kernel.BindFilter<CustomExceptionFilter>(FilterScope.Global, 1).InRequestScope();
            kernel.BindFilter<AjaxValidateAntiForgeryTokenAttribute>(FilterScope.Global, 1).InRequestScope();
        }

        #endregion

    }
}
