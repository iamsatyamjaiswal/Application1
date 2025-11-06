using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
    public interface IPassThroughService
    {
        PassThrough GetDetailsByKey(string key);
        string EnableDisableData(string key, string actionflag);
    }
    public class PassThroughService : IPassThroughService
    {

        IPassThroughBusinessLogic passThroughBusinessLogic;
        #region Constructor
        public PassThroughService(IPassThroughBusinessLogic passThroughBusinessLogic)
        {
            this.passThroughBusinessLogic = passThroughBusinessLogic;
        }

        public string EnableDisableData(string key, string actionflag)
        {
            return passThroughBusinessLogic.EnableDisableData(key, actionflag);
        }
        #endregion
        public PassThrough GetDetailsByKey(string key)
        {
            try
            {
                return passThroughBusinessLogic.GetDetailsByKey(key);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
