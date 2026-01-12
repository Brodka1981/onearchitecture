using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPPostDeliveredSpidOtpServices : OperationBase<DTO.PostDeliveredSpidOtpServicesRequest, ReadModel.PostDeliveredSpidOtpServicesResponse, NullWorkflowOperationValidator<DTO.PostDeliveredSpidOtpServicesRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPostDeliveredSpidOtpServices(DTO.PostDeliveredSpidOtpServicesRequest parameter) : base(parameter)
        {
        }


        public override void Run()
        {
            var result = new ReadModel.PostDeliveredSpidOtpServicesResponse();
            result.ServicesReport = new List<ReadModel.PostDeliveredSpidOtpService>();

            var delivery = new DELIVERY_ModelInterface(UserContext);

            foreach (var service in Parameter.Services)
            {
                var errorCode = -1;
                string errorMsg;

                if (delivery.PostDeliveredSpidOtpService(service.ServiceID, service.DurationInMonth, out errorCode, out errorMsg))
                    result.ServicesReport.Add(new ReadModel.PostDeliveredSpidOtpService { ServiceID = service.ServiceID, Success = true });
                else
                    result.ServicesReport.Add(new ReadModel.PostDeliveredSpidOtpService { ServiceID = service.ServiceID, Success = false, Exception = errorMsg });
            }

            this.Result = result;
        }

        public override void Reverse()
        {
        }
    }
}
