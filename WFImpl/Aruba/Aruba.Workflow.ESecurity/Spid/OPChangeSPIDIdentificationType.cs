using System;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Esecurity.Interfaces;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPChangeSPIDIdentificationType : OperationBase<ChangeSPIDIdentificationTypeRequest, ChangeSPIDIdentificationTypeResponse, NullWorkflowOperationValidator<ChangeSPIDIdentificationTypeRequest>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public OPChangeSPIDIdentificationType(ISpidBusinessLayer spidBl, ChangeSPIDIdentificationTypeRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPChangeSPIDIdentificationType", "ISpidBusinessLayer"));

            _spidBl = spidBl;
        }

        public override void Run()
        {
            bool opSuccess;
            int errorCode;
            string errMessage;
            string identificationKey;
            GetSpidServiceDetailResult data;
            Result = new ChangeSPIDIdentificationTypeResponse()
            {
                ListResult = new System.Collections.Generic.List<SPIDIdentificationTypeChanged>(),
            };

            foreach (var serviceID in Parameter.ListOfServiceID)
            {
                try
                {
                    opSuccess = true;
                    errorCode = 0;
                    errMessage = string.Empty;
                    identificationKey = _spidBl.GetIdentificationLabel(_spidBl.GetIdentificationType(Parameter.NewIdentificationTypeId));
                    data = _spidBl.GetSpidServiceDetail(serviceID);

                    if (data == null)
                        errMessage = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(serviceID, "ListOfServiceID not founded").Message;
                    // is not identity or otp mobile
                    else if (!string.IsNullOrWhiteSpace(data.SpidID) || data.OTPServiceTypeId.Equals((int)SpidOtpType.SPID_OTP_MOBILE))
                    {
                        opSuccess = _spidBl.ChangeIdentificationType(
                            data.ParentServiceID ?? data.ServiceID // or get parent or is parent
                            , identificationKey
                            , out errorCode
                            , out errMessage);
                    }
                }
                catch (Exception ex)
                {
                    opSuccess = false;
                    errorCode = -1;
                    errMessage = string.Concat(MessageCodesESecurity.ERR_SPID_CHANGE_IDENTIFICATIONTYPE_ERROR.Message, "-", ex.Message);

                }

                Result.ListResult.Add(new SPIDIdentificationTypeChanged()
                {
                    Success = opSuccess,
                    ServiceID = serviceID,
                    ErrorCode = opSuccess ? "0" : errorCode.ToString(),
                    ErrorMessage = errMessage,
                });

            }

        }

    }
}
