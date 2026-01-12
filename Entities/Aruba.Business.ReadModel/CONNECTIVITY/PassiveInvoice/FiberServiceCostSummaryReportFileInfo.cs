using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceCostSummaryReportFileInfo
    {
        public string Code { get; set; }
        public string FileName { get; set; }
        public DateTime ReferenceDate { get; set; }
        public DateTime UploadedOnUtc { get; set; }
    }
}
