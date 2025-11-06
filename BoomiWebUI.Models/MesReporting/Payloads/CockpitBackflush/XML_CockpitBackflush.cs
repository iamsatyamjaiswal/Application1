using System.Collections.Generic;
using System.Xml.Serialization;
using BoomiWebUI.Models.MesReporting;
namespace BoomiWebUI.Models.MesReporting.Payloads.CockpitBackflush
{
    [XmlRoot(ElementName = "ServiceInterface")]
    public class XML_CockpitBackflush
    {
        [XmlElement(ElementName = "ServiceHeader")]
        public ServiceHeader ServiceHeader { get; set; }

        [XmlElement(ElementName = "TimeTrackingsHeader")]
        public TimeTrackingsHeader TimeTrackingsHeader { get; set; }

        [XmlElement(ElementName = "RoutingInfo")]
        public RoutingInfo RoutingInfo { get; set; }

        [XmlElement(ElementName = "BatchService")]
        public BatchService BatchService { get; set; }

        [XmlElement(ElementName = "WebService")]
        public WebService WebService { get; set; }

        [XmlElement(ElementName = "CMSFInfo")]
        public CMSFInfo CMSFInfo { get; set; }

        [XmlElement(ElementName = "Payload")]
        public Payload Payload { get; set; }
    }

    public class ServiceHeader
    {
        [XmlElement(ElementName = "Key")]
        public string Key { get; set; }

        [XmlElement(ElementName = "SourceSystem")]
        public string SourceSystem { get; set; }

        [XmlElement(ElementName = "SourceApplication")]
        public string SourceApplication { get; set; }

        [XmlElement(ElementName = "DestinationSystem")]
        public string DestinationSystem { get; set; }

        [XmlElement(ElementName = "TransactionID")]
        public string TransactionID { get; set; }

        [XmlElement(ElementName = "ReturnCode")]
        public string ReturnCode { get; set; }
    }

    public class TimeTrackingsHeader
    {
        [XmlElement(ElementName = "FrontEndDeliveryChannelName")]
        public string FrontEndDeliveryChannelName { get; set; }

        [XmlElement(ElementName = "TransactionInTime")]
        public string TransactionInTime { get; set; }

        [XmlElement(ElementName = "TransactionOutTime")]
        public string TransactionOutTime { get; set; }

        [XmlElement(ElementName = "TransactionElapsedTime")]
        public string TransactionElapsedTime { get; set; }

        [XmlElement(ElementName = "NumberOfEAIReprocesses")]
        public string NumberOfEAIReprocesses { get; set; }

        [XmlElement(ElementName = "EAIReprocessesIdentifierReferences")]
        public string EAIReprocessesIdentifierReferences { get; set; }

        [XmlElement(ElementName = "ComponentTimeTracking")]
        public List<ComponentTimeTracking> ComponentTimeTracking { get; set; }
    }

    public class ComponentTimeTracking
    {
        [XmlElement(ElementName = "ComponentName")]
        public string ComponentName { get; set; }

        [XmlElement(ElementName = "ComponentInTime")]
        public string ComponentInTime { get; set; }

        [XmlElement(ElementName = "ComponentOutTime")]
        public string ComponentOutTime { get; set; }
    }

    public class RoutingInfo
    {
        [XmlElement(ElementName = "FromAppReplyToID")]
        public string FromAppReplyToID { get; set; }

        [XmlElement(ElementName = "TransactionPattern")]
        public string TransactionPattern { get; set; }

        [XmlElement(ElementName = "Sync")]
        public string Sync { get; set; }

        [XmlElement(ElementName = "JMSMessageDestinations")]
        public string JMSMessageDestinations { get; set; }

        [XmlElement(ElementName = "MessageSelector")]
        public MessageSelector MessageSelector { get; set; }

        [XmlElement(ElementName = "CorrelationID")]
        public string CorrelationID { get; set; }

        [XmlElement(ElementName = "JMSPriority")]
        public string JMSPriority { get; set; }
    }

    public class MessageSelector
    {
        [XmlElement(ElementName = "MessageSelectorNames")]
        public string MessageSelectorNames { get; set; }

        [XmlElement(ElementName = "MessageSelectorValues")]
        public string MessageSelectorValues { get; set; }
    }

    public class BatchService
    {
        [XmlElement(ElementName = "LocalDirectory")]
        public string LocalDirectory { get; set; }

        [XmlElement(ElementName = "LocalFileNames")]
        public string LocalFileNames { get; set; }
    }

    public class WebService
    {
        [XmlElement(ElementName = "WebServiceOutbound")]
        public WebServiceOutbound WebServiceOutbound { get; set; }
    }

    public class WebServiceOutbound
    {
        [XmlElement(ElementName = "EndPointLocation")]
        public string EndPointLocation { get; set; }

        [XmlElement(ElementName = "EndPointTimeoutSeconds")]
        public int EndPointTimeoutSeconds { get; set; }
    }

    public class CMSFInfo
    {
        [XmlElement(ElementName = "LogInfo")]
        public LogInfo LogInfo { get; set; }
    }

    public class LogInfo
    {
        [XmlElement(ElementName = "ComponentLogTracking")]
        public ComponentLogTracking ComponentLogTracking { get; set; }
    }

    public class ComponentLogTracking
    {
        [XmlElement(ElementName = "ComponentName")]
        public string ComponentName { get; set; }

        [XmlElement(ElementName = "Attributes")]
        public Attributes Attributes { get; set; }
    }

    public class Attributes
    {
        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "Attribute")]
        public List<Attribute> Attribute { get; set; }
    }

    public class Attribute
    {
        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "Value")]
        public string Value { get; set; }
    }

    public class Payload
    {
        [XmlElement(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Envelope Envelope { get; set; }
    }

    public class Envelope
    {
        [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Header Header { get; set; }

        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }

    public class Header
    {
        [XmlElement(ElementName = "To", Namespace = "http://www.w3.org/2005/08/addressing")]
        public string To { get; set; }

        [XmlElement(ElementName = "MessageID", Namespace = "http://www.w3.org/2005/08/addressing")]
        public string MessageID { get; set; }

        [XmlElement(ElementName = "ReplyTo", Namespace = "http://www.w3.org/2005/08/addressing")]
        public ReplyTo ReplyTo { get; set; }

        [XmlElement(ElementName = "ReferenceParameters", Namespace = "http://www.w3.org/2005/08/addressing")]
        public ReferenceParameters ReferenceParameters { get; set; }
    }

    public class ReplyTo
    {
        [XmlElement(ElementName = "Address", Namespace = "http://www.w3.org/2005/08/addressing")]
        public string Address { get; set; }
    }

    public class ReferenceParameters
    {
        [XmlElement(ElementName = "suppressResponseDetail", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public string SuppressResponseDetail { get; set; }
    }

    public class Body
    {
        [XmlElement(ElementName = "recordBackflush", Namespace = "urn:schemas-qad-com:xml-services")]
        public RecordBackflush RecordBackflush { get; set; }
    }

    public class RecordBackflush
    {
        [XmlElement(ElementName = "dsSessionContext", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public DsSessionContext DsSessionContext { get; set; }

        [XmlElement(ElementName = "dsBackflush", Namespace = "urn:schemas-qad-com:xml-services")]
        public DsBackflush DsBackflush { get; set; }
    }

    public class DsSessionContext
    {
        [XmlElement(ElementName = "ttContext", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public List<TtContext> TtContext { get; set; }
    }

    public class TtContext
    {
        [XmlElement(ElementName = "propertyQualifier", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public string PropertyQualifier { get; set; }

        [XmlElement(ElementName = "propertyName", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public string PropertyName { get; set; }

        [XmlElement(ElementName = "propertyValue", Namespace = "urn:schemas-qad-com:xml-services:common")]
        public string PropertyValue { get; set; }
    }

    public class DsBackflush
    {
        [XmlElement(ElementName = "backflush", Namespace = "urn:schemas-qad-com:xml-services")]
        public Backflush Backflush { get; set; }
    }

    public class Backflush
    {
        [XmlElement(ElementName = "operation", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Operation { get; set; }

        [XmlElement(ElementName = "emp", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Emp { get; set; }

        [XmlElement(ElementName = "effDate", Namespace = "urn:schemas-qad-com:xml-services")]
        public string EffDate { get; set; }

        [XmlElement(ElementName = "shift", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Shift { get; set; }

        [XmlElement(ElementName = "site", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Site { get; set; }

        [XmlElement(ElementName = "itemBackflush", Namespace = "urn:schemas-qad-com:xml-services")]
        public List<ItemBackflush> ItemBackflush { get; set; }
    }

    public class ItemBackflush
    {
        [XmlElement(ElementName = "part", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Part { get; set; }

        [XmlElement(ElementName = "op", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Op { get; set; }

        [XmlElement(ElementName = "line", Namespace = "urn:schemas-qad-com:xml-services")]
        public string Line { get; set; }

        [XmlElement(ElementName = "qtyProc", Namespace = "urn:schemas-qad-com:xml-services")]
        public string QtyProc { get; set; }

        [XmlElement(ElementName = "lMesid", Namespace = "urn:schemas-qad-com:xml-services")]
        public string LMesid { get; set; }

        [XmlElement(ElementName = "yn", Namespace = "urn:schemas-qad-com:xml-services")]
        public bool Yn { get; set; }
    }
}
