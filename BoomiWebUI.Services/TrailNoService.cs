using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{

    public interface ITrailNoService
    {
        List<TrialNo> GetTrailNoData(string identifier);
       
    }
    public class TrailNoService : ITrailNoService
    {

        ITrialNoBussinessLogic TrialNoBussinessLogic;
        #region Constructor
        public TrailNoService(ITrialNoBussinessLogic TrialNoBussinessLogic)
        {
            this.TrialNoBussinessLogic = TrialNoBussinessLogic;
        }
        #endregion
        public List<TrialNo> GetTrailNoData(string identifier)
        {
            return TrialNoBussinessLogic.GetTrailNoData(identifier);

            //List<TrailNo> lstInterface = new List<TrailNo>();
            //lstInterface = TrialNoBussinessLogic.GetTrailNoData(identifier);
            //return lstInterface;
        }
    }
}
