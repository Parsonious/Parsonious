using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Parsonious.Models.EDI837;

namespace Parsonious.Services;

public class EDI837Parser
{
    private char _segmentDelimiter = '~';
    private char _elementDelimiter = '*';
    private char _componentDelimiter = ':';

    public EDI837Objects.EDI837Document ParseEDI(string content)
    {
        if (string.IsNullOrEmpty(content))
            return new EDI837Objects.EDI837Document { IsValid = false, ErrorMessage = "Empty content" };

        try
        {
            var document = new EDI837Objects.EDI837Document { IsValid = true };
            var segments = content.Split(_segmentDelimiter, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()).ToList();

            // Check if it's actually an 837 file
            if (segments.Count == 0 || !segments[0].StartsWith("ISA"))
            {
                return new EDI837Objects.EDI837Document
                    { IsValid = false, ErrorMessage = "Not a valid EDI file (missing ISA segment)" };
            }

            // Get delimiters from ISA segment if present
            if (segments[0].Length >= 4)
            {
                _elementDelimiter = segments[0][3];
                if (segments[0].Length >= 106)
                    _componentDelimiter = segments[0][104];
            }

            // Parse segments into a structured document
            foreach (var segment in segments)
            {
                var elements = segment.Split(_elementDelimiter);
                var segmentId = elements[0];

                // Determine segment type and extract information
                document.Segments.Add(new EDI837Objects.EDI837Segment
                {
                    Id = segmentId,
                    Elements = elements.Skip(1).ToList(),
                    RawValue = segment
                });

                // Extract header information
                if (segmentId == "ISA") document.InterchangeHeader = ParseInterchange(elements);
                else if (segmentId == "GS") document.FunctionalGroupHeader = ParseFunctionalGroup(elements);
                else if (segmentId == "ST") document.TransactionSetHeader = ParseTransactionSet(elements);
            }

            // Parse claims if present
            document.Claims = ExtractClaims(document.Segments);

            return document;
        }
        catch (Exception ex)
        {
            return new EDI837Objects.EDI837Document
                { IsValid = false, ErrorMessage = $"Error parsing EDI: {ex.Message}" };
        }
    }

    private EDI837Objects.InterchangeHeader ParseInterchange(string[] elements)
    {
        return new EDI837Objects.InterchangeHeader
        {
            AuthInfoQualifier = elements.Length > 1 ? elements[1] : "",
            AuthInfo = elements.Length > 2 ? elements[2] : "",
            SecurityQualifier = elements.Length > 3 ? elements[3] : "",
            SecurityInfo = elements.Length > 4 ? elements[4] : "",
            SenderIdQualifier = elements.Length > 5 ? elements[5] : "",
            SenderId = elements.Length > 6 ? elements[6] : "",
            ReceiverIdQualifier = elements.Length > 7 ? elements[7] : "",
            ReceiverId = elements.Length > 8 ? elements[8] : "",
            Date = elements.Length > 9 ? elements[9] : "",
            Time = elements.Length > 10 ? elements[10] : "",
            StandardsId = elements.Length > 11 ? elements[11] : "",
            Version = elements.Length > 12 ? elements[12] : "",
            ControlNumber = elements.Length > 13 ? elements[13] : "",
            AckRequested = elements.Length > 14 ? elements[14] : "",
            TestIndicator = elements.Length > 15 ? elements[15] : ""
        };
    }

    private EDI837Objects.FunctionalGroupHeader ParseFunctionalGroup(string[] elements)
    {
        return new EDI837Objects.FunctionalGroupHeader
        {
            FunctionalIdCode = elements.Length > 1 ? elements[1] : "",
            ApplicationSenderId = elements.Length > 2 ? elements[2] : "",
            ApplicationReceiverId = elements.Length > 3 ? elements[3] : "",
            Date = elements.Length > 4 ? elements[4] : "",
            Time = elements.Length > 5 ? elements[5] : "",
            GroupControlNumber = elements.Length > 6 ? elements[6] : "",
            ResponsibleAgencyCode = elements.Length > 7 ? elements[7] : "",
            Version = elements.Length > 8 ? elements[8] : ""
        };
    }

    private EDI837Objects.TransactionSetHeader ParseTransactionSet(string[] elements)
    {
        return new EDI837Objects.TransactionSetHeader
        {
            TransactionSetId = elements.Length > 1 ? elements[1] : "",
            ControlNumber = elements.Length > 2 ? elements[2] : "",
            ImplementationConventionRef = elements.Length > 3 ? elements[3] : ""
        };
    }

    private List<EDI837Objects.Claim> ExtractClaims(List<EDI837Objects.EDI837Segment> segments)
    {
        var claims = new List<EDI837Objects.Claim>();

        // This is a simplified implementation - actual 837 claim parsing is more complex
        // Look for ST/SE pairs to identify transaction sets
        // Within each set, look for CLM segments to identify claims

        EDI837Objects.Claim currentClaim = null;

        foreach (EDI837Objects.EDI837Segment segment in segments)
        {
            if (segment.Id == "CLM")
            {
                currentClaim = new EDI837Objects.Claim
                {
                    PatientControlNumber = segment.Elements.Count > 0 ? segment.Elements[0] : "",
                    TotalClaimChargeAmount = segment.Elements.Count > 1 ? segment.Elements[1] : "",
                    Segments = new List<EDI837Objects.EDI837Segment>()
                };
                claims.Add(currentClaim);
            }

            if (currentClaim != null)
            {
                currentClaim.Segments.Add(segment);

                // Extract patient/provider info
                if (segment.Id == "NM1" && segment.Elements.Count > 1)
                {
                    string entityType = segment.Elements[0];
                    string lastName = segment.Elements.Count > 2 ? segment.Elements[2] : "";
                    string firstName = segment.Elements.Count > 3 ? segment.Elements[3] : "";

                    if (entityType == "IL") // Insured or Patient
                        currentClaim.PatientName = $"{lastName}, {firstName}";
                    else if (entityType == "85") // Billing Provider
                        currentClaim.BillingProviderName = $"{lastName}, {firstName}";
                }
            }
        }

        return claims;
    }
}