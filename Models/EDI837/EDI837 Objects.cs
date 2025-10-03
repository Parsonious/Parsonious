namespace Parsonious.Models.EDI837;

public class EDI837Objects
{
    public class EDI837Document
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public InterchangeHeader InterchangeHeader { get; set; } = new InterchangeHeader();
        public FunctionalGroupHeader FunctionalGroupHeader { get; set; } = new FunctionalGroupHeader();
        public TransactionSetHeader TransactionSetHeader { get; set; } = new TransactionSetHeader();
        public List<EDI837Segment> Segments { get; set; } = new List<EDI837Segment>();
        public List<Claim> Claims { get; set; } = new List<Claim>();
    }

    public class EDI837Segment
    {
        public string Id { get; set; }
        public List<string> Elements { get; set; } = new List<string>();
        public string RawValue { get; set; }
    }

    public class InterchangeHeader
    {
        public string AuthInfoQualifier { get; set; }
        public string AuthInfo { get; set; }
        public string SecurityQualifier { get; set; }
        public string SecurityInfo { get; set; }
        public string SenderIdQualifier { get; set; }
        public string SenderId { get; set; }
        public string ReceiverIdQualifier { get; set; }
        public string ReceiverId { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string StandardsId { get; set; }
        public string Version { get; set; }
        public string ControlNumber { get; set; }
        public string AckRequested { get; set; }
        public string TestIndicator { get; set; }
    }

    public class FunctionalGroupHeader
    {
        public string FunctionalIdCode { get; set; }
        public string ApplicationSenderId { get; set; }
        public string ApplicationReceiverId { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string GroupControlNumber { get; set; }
        public string ResponsibleAgencyCode { get; set; }
        public string Version { get; set; }
    }

    public class TransactionSetHeader
    {
        public string TransactionSetId { get; set; }
        public string ControlNumber { get; set; }
        public string ImplementationConventionRef { get; set; }
    }

    public class Claim
    {
        public string PatientControlNumber { get; set; }
        public string TotalClaimChargeAmount { get; set; }
        public string PatientName { get; set; }
        public string BillingProviderName { get; set; }
        public List<EDI837Segment> Segments { get; set; } = new List<EDI837Segment>();
    }
}