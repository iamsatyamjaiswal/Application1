using BoomiWebUI.Infrastructure.Common;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace BoomiWebUI.BusinessLogics
{
   public interface IDownloadPayloadBusinessLogic
    {
        string GetPayload(string identifier);
    }
    public class DownloadPayloadBusinessLogic : IDownloadPayloadBusinessLogic
    {
        public string GetPayload(string identifier)
        {
            string payload =null;
            try
            {
                if (!string.IsNullOrEmpty(identifier))
                {
                    string ConnectionString = CommonFunction.GetOracleConnectionString();
                    OracleConnection conn = new OracleConnection(ConnectionString);
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;
                    string query = "";

                    if (!string.IsNullOrEmpty(identifier))
                    {
                        query = "IDENTIFIER ='" + identifier + "'";
                    }                   
                  //  cmd.CommandText = "SELECT PAYLOAD FROM " + ConfigurationManager.AppSettings["CMSFRUN_LOGGING_LOG"] + "  WHERE  " + query + "";
                    cmd.CommandText = "SELECT REPROCESS_REQUEST_MESSAGE FROM " + ConfigurationManager.AppSettings["CMSFRUN_REPROCESS_LOG"] + " WHERE " + query + "";
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                   using(OracleDataReader rd=cmd.ExecuteReader())
                    {
                        while(rd.Read())
                        {
                            if (!rd.IsDBNull(0))
                                payload = rd.GetString(0);
                            else
                                payload = string.Empty;
                        }                       
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return payload;
        }
    }
}
