using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPPrivacySaveApproval : OperationBase<List<ReadModel.LegalContractSignature>, List<ReadModel.LegalContractSignature>, NullWorkflowOperationValidator<List<ReadModel.LegalContractSignature>>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPrivacySaveApproval(List<ReadModel.LegalContractSignature> parameter) : base(parameter) { }

        public override void Run()
        {
            foreach (var item in Parameter)
            {
                Result = Parameter;

                if (item.ContractCode == ConfigurationManager.AppSettings["PrivacyContractCode"])
                {
                    try
                    {
                        var serviceManager = new ServiceManager();
                        var privacyService = serviceManager.GetPrivacyService();

                        var hasApproval = privacyService.HasApproval(item.SignatureEmail);
                        if (hasApproval.Success)
                        {
                            if (hasApproval.Value == 2 || hasApproval.Value == 0)
                            {
                                var result = privacyService.SaveApproval(item.SignatureEmail, item.IsSigned, ClientIP);
                                if (!result.Success)
                                {
                                    throw new InvalidOperationException(String.Format("Call to Privacy.asmx service SaveApproval method failed: {0}", result.ResultMessage));
                                }
                            }
                        }
                        else
                        {
                            throw new InvalidOperationException(String.Format("Call to Privacy.asmx service hasApproval method failed: {0}", hasApproval.ResultMessage));
                        }
                    }
                    catch (Exception e)
                    {
                        throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                        {
                            SystemException = e
                        };
                    }
                }
            }


        }

        public override void Reverse()
        {
        }
    }
}