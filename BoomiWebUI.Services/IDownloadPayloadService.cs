using BoomiWebUI.BusinessLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
   public interface IDownloadPayloadService
    {
        string GetPayload(string identifier);
    }
    public class DownloadPayloadService : IDownloadPayloadService
    {
        private IDownloadPayloadBusinessLogic downloadPayloadBusinessLogic;
        public DownloadPayloadService(IDownloadPayloadBusinessLogic downloadPayloadBusinessLogic)
        {
            this.downloadPayloadBusinessLogic = downloadPayloadBusinessLogic;
        }
        public string GetPayload(string identifier)
        {
            return downloadPayloadBusinessLogic.GetPayload(identifier);
        }
    }
}
