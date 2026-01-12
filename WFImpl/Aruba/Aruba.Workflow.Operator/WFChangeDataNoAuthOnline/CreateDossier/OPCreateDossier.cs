using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;

using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline
{
    public class OPCreateDossier : OperationBase<DTO.RequestChangeDataNoAuthOnline, DTO.ResponseChangeDataNoAuthOnline, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthOnline>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateDossier(DTO.RequestChangeDataNoAuthOnline parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var utils = new RequestChangeDataNoAuthOnlineUtils();
                utils.CreateDossierReq_Validate(Parameter);

                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);

                var requestId = procedureInterne_ModelInterface.RequestChangeDataNoAuthOnline_CreateNewDossier(Parameter);
                if (requestId.HasValue)
                {
                    Result = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier
                                                                    { DossierGuid = requestId.Value }).Dossiers.FirstOrDefault();
                }

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_CREATE_DOSSIER.AddPar(e.Message), e.ToStringEx());
            }
        }

        public override void Reverse()
        {
        }
    }

}