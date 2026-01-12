using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceComplianceCommunications
    {
        public int FiberServiceComplianceCommunicationId { get; set; }
        public ServiceNotificationsStatuses FiberServiceComplianceCommunicationStatusId { get; set; }
        public int Year { get; set; }
        public DateTime? StartExecutionDateUtc { get; set; }
        public string ErrorMessage { get; set; }
        public FiberServiceComplianceCommunicationTypes CommunicationType { get; set; }
    }
}
