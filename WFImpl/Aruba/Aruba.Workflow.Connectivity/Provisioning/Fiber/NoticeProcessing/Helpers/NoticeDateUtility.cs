using System;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers
{
    public static class NoticeDateUtility
    {
        public static DateTime ToLocal(this DateTime date) => date.SpecifyDefaultKind(DateTimeKind.Local).ToLocalTime();

        public static DateTime ToUtc(this DateTime date) => date.SpecifyDefaultKind(DateTimeKind.Local).ToUniversalTime();

        private static DateTime SpecifyDefaultKind(this DateTime date, DateTimeKind kind) => date.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(date, kind) : date;
    }
}