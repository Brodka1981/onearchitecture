using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceComplianceSendNotificationsRequest
    {
        public int Year { get; set; }
        public FiberServiceComplianceCommunicationTypes CommunicationType { get; set; }
    }
}
