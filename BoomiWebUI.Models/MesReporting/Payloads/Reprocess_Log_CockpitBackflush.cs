using System.Collections.Generic;
using System.Xml.Serialization;
using System.IO;
using BoomiWebUI.Models.MesReporting.DTOs;

namespace BoomiWebUI.Models.MesReporting.Payloads
{
    public class Reprocess_Log_CockpitBackflush
    {
        public int Identifier { get; set; }
        public string Key { get; set; }
        public string TransactionId { get; set; }
        public string CreateDateTime { get; set; }

        private string _errorType;
        private string _desc;
        public string ReprocessContextDescription
        {
            get => _desc;
            set
            {
                _desc = value;
                _errorType = CommonMesReport.DetermineErrorType(_desc, Key);
            }
        }
        public string RequiredAction { get; set; }
        public string TakenActionStatus { get; set; }
        public XML_CockpitBackflush_DTO Payload { get; set; } // Deserialize XML string to this object

        public static List<Reprocess_Log_CockpitBackflush> GetDataModels(List<Reprocess_Log_CockpitBackflush> data)
        {
            List<Reprocess_Log_CockpitBackflush> dataList = new List<Reprocess_Log_CockpitBackflush>();

            foreach (var item in data)
            {
                Reprocess_Log_CockpitBackflush model = new Reprocess_Log_CockpitBackflush
                {
                    Identifier = item.Identifier,
                    Key = item.Key,
                    TransactionId = item.TransactionId,
                    CreateDateTime = item.CreateDateTime,
                    ReprocessContextDescription = item.ReprocessContextDescription,
                    RequiredAction = item.RequiredAction,
                    TakenActionStatus = item.TakenActionStatus,
                    Payload = DeserializeXml<XML_CockpitBackflush_DTO>(item.REPROCESS_REQUEST_MESSAGE) // Deserialize the XML
                };

                dataList.Add(model);
            }

            return dataList;
        }

        public string REPROCESS_REQUEST_MESSAGE { get; set; } // Original XML string (before deserialization)

        public static T DeserializeXml<T>(string xmlString)
        {
            if (string.IsNullOrWhiteSpace(xmlString))
                return default;

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (StringReader reader = new StringReader(xmlString))
            {
                return (T)serializer.Deserialize(reader);
            }
        }

        public string Error_Type { get => _errorType; }

    }
}