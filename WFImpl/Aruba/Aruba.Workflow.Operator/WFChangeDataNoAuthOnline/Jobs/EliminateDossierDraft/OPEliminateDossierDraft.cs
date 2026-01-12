using Aruba.Business.DTO;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System;
using System.Collections.Generic;
using System.Configuration;


namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.EliminateDossierDraft
{
    public class OPEliminateDossierDraft : OperationBase<bool, List<Guid?>, NullWorkflowOperationValidator<bool>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPEliminateDossierDraft(bool parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                int hoursElapsedEliminateDossier;
                if (!int.TryParse(ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.HoursElapsedEliminateDossier"], out hoursElapsedEliminateDossier))
                {
                    throw new ConfigurationErrorsException($"The required configuration setting 'ChangeDataNoAuthOnline.HoursElapsedEliminateDossier' is missing or invalid.");
                }
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                Result = procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_EliminateDossier(hoursElapsedEliminateDossier);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_ELIMINATE_DOSSIER.AddPar(e.Message, e.ToString()));
            }
        }

        public override void Reverse()
        {
        }
    }
}
