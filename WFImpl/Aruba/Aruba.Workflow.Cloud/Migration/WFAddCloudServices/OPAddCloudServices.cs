using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.Cloud
{
    public class OPAddCloudServices : OperationBase<DTO.AddCloudServicesRequest, object, NullWorkflowOperationValidator<DTO.AddCloudServicesRequest>>
    {
        public OPAddCloudServices(DTO.AddCloudServicesRequest parameter) : base(parameter) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /*Nothing to do*/ }

        public override void Run()
        {
            var serviceManager = new ServiceManager();
            using (var wsAdminMasterClient = serviceManager.GetWsAdminMasterClient())
            {
                var result = wsAdminMasterClient.ChangeServiceOwnership(new ServiceReferences.WsAdminMaster.ChangeServiceOwnershipRequest
                {
                    Username = Parameter.UserName,
                    CloudServices = Parameter.CloudServices.Select(s => new ServiceReferences.WsAdminMaster.CloudService
                    {
                        DataCenterID = s.DataCenterID,
                        NewExpiryDate = s.NewExpiryDate,
                        ServiceID = s.ServiceID,
                        ServiceType = s.ServiceType
                    }).ToArray()
                });

                if (!result.Success)
                    throw new Exception(result.ResultMessage);
            }
        }
    }
}
