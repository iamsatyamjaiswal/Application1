using BoomiWebUI.Models.MesReporting.DTOs;
using BoomiWebUI.Models.MesReporting.Payloads.BackflushScrap;
using BoomiWebUI.Models.MesReporting.Payloads.CockpitBackflush;
using BoomiWebUI.Models.MesReporting.Payloads.SerialLabel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace BoomiWebUI.Models.MesReporting.Payloads
{
    public class Reprocess_Log
    {
        public int Identifier { get; set; }
        public string Key { get; set; }
        public string TransactionId { get; set; }
        public string CreateDateTime { get; set; }

        private string _errorType;
        private string _desc;

        // Property with custom setter logic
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

        // Base class or interface for Payload
        

        // Read-only property to get error type
        public string Error_Type
        {
            get => _errorType;
            set => _errorType = value; // Allows setting error type when deserializing
        }

        // Property to hold the original XML string
        public string REPROCESS_REQUEST_MESSAGE { get; set; }
        public object Payload { get; set; }

        public void DeserializePayload()
        {
            if (string.IsNullOrEmpty(REPROCESS_REQUEST_MESSAGE))
            {
                throw new ArgumentException("REPROCESS_REQUEST_MESSAGE cannot be null or empty.");
            }

            try
            {
                if(Key.Contains("CockpitBackflush"))
                {
                    Payload = DeserializeXml<XML_CockpitBackflush>(REPROCESS_REQUEST_MESSAGE);
                }
                else if (Key.Contains("BackflushScrap"))
                {
                    Payload = DeserializeXml<XML_BackflushScrap>(REPROCESS_REQUEST_MESSAGE);
                }
                else if (Key.Contains("SerialLabel"))
                {
                    Payload = DeserializeXml<XML_SerialLabel>(REPROCESS_REQUEST_MESSAGE);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Deserialization error for Key '{Key}': {ex.Message}");
            }
        }

        // Static method to deserialize XML to the appropriate type based on the Key value
        private T DeserializeXml<T>(string xmlData)
        {
            if (string.IsNullOrWhiteSpace(xmlData))
            {
                Console.WriteLine("XML data is null or empty.");
                return default(T);
            }

            try
            {
                using (StringReader stringReader = new StringReader(xmlData))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(T));
                    return (T)serializer.Deserialize(stringReader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Deserialization error: {ex.Message}");
                // Log inner exception if available
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return default(T);
            }
        }
    }
}
