using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFIncomingMigrationOlo2oloEventNotice
    {
        public string Olo2oloOrderCode { get; set; }
        public string EventType { get; set; }
        public string RecipientOperatorCode { get; set; }
        public string RecipientOrderCode { get; set; }
        public string RecipientOloCode { get; set; }
        public string RecipientName { get; set; }
        public string DonatorOloCode { get; set; }
        public string DonatorName { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public string RequestStatus { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusReasonMessage { get; set; }
        public int? DaysToSessionCodeValidity { get; set; }
        public string SessionCode { get; set; }
        public DateTime? RequestDate { get; set; }
        public List<string> DirectoryNumbers { get; set; }
        public DateTime? ProcessingDate { get; set; }
        public DateTime? WaitingStartDate { get; set; }
        public DateTime? WaitingEndDate { get; set; }
    }

    public static class OFIncomingMigrationOlo2oloEventNoticeEventType
    {
        public static readonly string[] ValidOptions = { FormalVerification, ManagementVerification };

        public const string FormalVerification = "2";
        public const string ManagementVerification = "3";
    }

    public static class OFIncomingMigrationOlo2oloEventNoticeRequestStatus
    {
        public static readonly string[] ValidOptions = { OK, KO };

        public const string OK = "0";
        public const string KO = "1";
    }
}