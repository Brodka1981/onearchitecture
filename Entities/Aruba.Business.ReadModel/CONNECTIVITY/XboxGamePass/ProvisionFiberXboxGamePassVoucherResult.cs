using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProvisionFiberXboxGamePassVoucherResult
    {
        public bool IsJobCompleted { get; set; }
        public bool? IsProcessingContinued { get; set; }
        public string InitialProcessingStatus { get; set; }
        public string ResultProcessingStatus { get; set; }

        public List<string> ErrorLog { get; set; }
        public List<string> ApiCommLog { get; set; }
    }
}