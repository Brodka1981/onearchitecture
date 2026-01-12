using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFOutgoingMigrationOlo2oloEventNotice
    {
        public string Olo2oloOrderCode { get; set; }
        public string EventType { get; set; }
        public string RecipientOperatorCode { get; set; }
        public string RecipientName { get; set; }
        public DateTime? RequestDate { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public List<string> DirectoryNumbers { get; set; }
        public string SessionCode { get; set; }
        public string FormalErrorStatus { get; set; }
        public string FormalErrorCode { get; set; }
        public string FormalErrorMessage { get; set; }
        public string ManagementErrorStatus { get; set; }
        public string ManagementErrorCode { get; set; }
        public string ManagementErrorMessage { get; set; }
        public string AdditionalErrors { get; set; }
        public int? DaysToSessionCodeValidity { get; set; }
        public DateTime? WaitingStartDate { get; set; }
        public DateTime? WaitingEndDate { get; set; }
    }

    public static class OFOutgoingMigrationOlo2oloEventNoticeEventType
    {
        public static readonly string[] ValidOptions = { NewRequest, FormalVerification, Interruption };

        public const string NewRequest = "1";
        public const string FormalVerification = "2";
        public const string Interruption = "4";
    }

    public static class OFOutgoingMigrationOlo2oloEventNoticeFormalErrorStatus
    {
        public static readonly string[] ValidOptions = { No, Yes };

        public const string No = "N";
        public const string Yes = "Y";
    }

    public static class OFOutgoingMigrationOlo2oloEventNoticeManagementErrorStatus
    {
        public static readonly string[] ValidOptions = { No, Yes };

        public const string No = "N";
        public const string Yes = "Y";
    }
}