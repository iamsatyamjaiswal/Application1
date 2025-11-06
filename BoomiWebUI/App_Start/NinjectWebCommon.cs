[assembly: WebActivatorEx.PreApplicationStartMethod(typeof(BoomiWebUI.App_Start.NinjectWebCommon), "Start")]
[assembly: WebActivatorEx.ApplicationShutdownMethodAttribute(typeof(BoomiWebUI.App_Start.NinjectWebCommon), "Stop")]

namespace BoomiWebUI.App_Start
{
    using System;
    using System.Web;

    using Microsoft.Web.Infrastructure.DynamicModuleHelper;

    using Ninject;
    using Ninject.Web.Common;
    using BoomiWebUI.BusinessLogics;
    using BoomiWebUI.Infrastructure.Startup;
    using BoomiWebUI.Services;
 

    public static class NinjectWebCommon
    {
        private static readonly Bootstrapper bootstrapper = new Bootstrapper();

        /// <summary>
        /// Starts the application
        /// </summary>
        public static void Start()
        {
            DynamicModuleUtility.RegisterModule(typeof(OnePerRequestHttpModule));
            DynamicModuleUtility.RegisterModule(typeof(NinjectHttpModule));
            bootstrapper.Initialize(CreateKernel);
        }

        /// <summary>
        /// Stops the application.
        /// </summary>
        public static void Stop()
        {
            bootstrapper.ShutDown();
        }

        /// <summary>
        /// Creates the kernel that will manage your application.
        /// </summary>
        /// <returns>The created kernel.</returns>
        private static IKernel CreateKernel()
        {
            var kernel = new StandardKernel();
            try
            {
                kernel.Bind<Func<IKernel>>().ToMethod(ctx => () => new Bootstrapper().Kernel);
                kernel.Bind<IHttpModule>().To<HttpApplicationInitializationHttpModule>();

                RegisterServices(kernel); return kernel;
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Load your modules or register your services here!
        /// </summary>
        /// <param name="kernel">The kernel.</param>
        private static void RegisterServices(IKernel kernel)
        {
            NinjectBootStrapperExtension.Register(kernel);
            //Super duper Home
            kernel.Bind<IReprocessUtilityBusinessLogic>().To<ReprocessUtilityBusinessLogic>();
            kernel.Bind<IReprocessUtilityService>().To<ReprocessUtilityService>();

            kernel.Bind<IDownloadPayloadBusinessLogic>().To<DownloadPayloadBusinessLogic>();
            kernel.Bind<IDownloadPayloadService>().To<DownloadPayloadService>();

            kernel.Bind<ITransactionSummaryBusinessLogic>().To<TransactionSummaryBusinessLogic>();
            kernel.Bind<ITransactionSummaryService>().To<TransactionSummaryService>();

            kernel.Bind<IPassThroughBusinessLogic>().To<PassThroughBusinessLogic>();
            kernel.Bind<IPassThroughService>().To<PassThroughService>();

            kernel.Bind<IDefaultBusiness>().To<DefaultBusiness>();
            kernel.Bind<IDefaultService>().To<DefaultService>();

            kernel.Bind<IMESReportingBussinessLogic>().To<MESReportingBussinessLogic>();
            kernel.Bind<IMESReportingServices>().To<MESReportingServices>();

            kernel.Bind<IMESReportingAccessBussinessLogic>().To<MESReportingAccessBussinessLogic>();
            kernel.Bind<IMESReportingAccessServices>().To<MESReportingAccessServices>();

            kernel.Bind<IWebUiAdminUserRoleMasterBusinessLogics>().To<WebUiAdminUserRoleMasterBusinessLogics>();
            kernel.Bind<IWebUiAdminUserRoleMasterService>().To<WebUiAdminUserRoleMasterService>();

        }


    }
}

