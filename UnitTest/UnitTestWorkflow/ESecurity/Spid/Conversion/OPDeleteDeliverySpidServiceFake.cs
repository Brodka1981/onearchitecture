using System.Linq;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace UnitTestWorkflow.ESecurity.Spid.Conversion
{
    public class OPDeleteDeliverySpidServiceFake 
    {
        private readonly ISpidBusinessFake _spidBl;
        private readonly DeleteSpidServiceRequest Parameter;
        public DeleteSpidServiceResult Result;

        public OPDeleteDeliverySpidServiceFake(ISpidBusinessFake spidBl, DeleteSpidServiceRequest parameter) 
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPDeleteDeliverySpidService", "ISpidBusinessLayer"));

            _spidBl = spidBl;

            Parameter = parameter;

        }

        public void Run()
        {
            Result = new DeleteSpidServiceResult()
            {
                DeleteDeliveryService = new List<DeleteSpidService>()
            };

            if (Parameter.ListOfServiceID.Any())
            {
                bool success;
                int errCode;
                int parentId;
                string errMess;
                GetSpidServiceDetailResult data;
                List<int> listServiceIdToDelete;
                IEnumerable<GetSpidServiceResult> childServices;
                             
                foreach (var serviceID in Parameter.ListOfServiceID)
                {

                    // get service from AruaDelivery
                    data = _spidBl.GetSpidServiceDetail(serviceID);

                    // if not exists
                    if (data == null)
                    {
                        Result.DeleteDeliveryService.Add(new DeleteSpidService()
                        {
                            Exception = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(Parameter.ListOfServiceID, "ListOfServiceID not founded").Message,
                            ServiceID = serviceID,
                            Success = false
                        });
                    }
                    else
                    {
                        listServiceIdToDelete = new List<int>() { serviceID };

                        // if is identity or otp mobile service
                        if (!data.ParentServiceID.HasValue || (data.OTPServiceTypeId.HasValue && data.OTPServiceTypeId.Value.Equals((int)SpidOtpType.SPID_OTP_MOBILE)) )
                        {
                            // get parent
                            parentId = data.ParentServiceID ?? data.ServiceID;

                            // add parent to list
                            if (!listServiceIdToDelete.Contains(parentId))
                                listServiceIdToDelete.Add(parentId);

                            // get childs
                            childServices = _spidBl.GetSpidChildServices(parentId);

                            // add childs to list
                            if (childServices != null && childServices.Any())
                                foreach (var s in childServices)
                                    if (!listServiceIdToDelete.Contains(s.ServiceID))
                                        listServiceIdToDelete.Add(s.ServiceID);
                        }

                        success = false;
                        errCode = 0;
                        errMess = string.Empty;

                        foreach (int childId in listServiceIdToDelete)
                        {
                            success = _spidBl.DeleteSpidServices(childId, out errCode, out errMess);
                            Result.DeleteDeliveryService.Add(new DeleteSpidService()
                            {
                                Exception = !success ? errMess : string.Empty,
                                ServiceID = childId,
                                Success = success
                            });

                            //reset 
                            success = false;
                            errCode = 0;
                            errMess = string.Empty;
                        }
                       
                    }

                }
            }

        }


    }
}
