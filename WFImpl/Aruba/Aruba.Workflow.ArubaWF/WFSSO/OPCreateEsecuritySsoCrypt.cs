using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    internal class OPCreateEsecuritySsoCrypt : OperationBase<DTO.SsoRequest, Dictionary<string, string>, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateEsecuritySsoCrypt(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var keycloackReadInterface = new KEYCLOACK_ReadModelInterface();

                var keycloackAccessToken = keycloackReadInterface.GetAccessToken("customerarea.aruba.it", Parameter.UserName, "customerarea.aruba.it");

                var actionParameters = new Dictionary<string, string>
                {
                    { "SSOToken", keycloackAccessToken }
                };

                Result = actionParameters;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        { }
    }
}