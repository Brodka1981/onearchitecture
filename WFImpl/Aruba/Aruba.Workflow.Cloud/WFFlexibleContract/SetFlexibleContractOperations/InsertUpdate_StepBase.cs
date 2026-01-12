using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public abstract class InsertUpdate_StepBase : OperationBase<DTO.SetFlexibleContract_InsertUpdateContext, DTO.SetFlexibleContract_InsertUpdateContext,
            NullWorkflowOperationValidator<DTO.SetFlexibleContract_InsertUpdateContext>>
    {
        private DTO.SetFlexibleContract_InsertUpdateContext _context;

        /*
        *  Le operations che ereditano questa classe saranno ritentabili in caso di errore (wf asincrono).
        *  Per comodità e facilità di scambio dati tra le varie operations è stato pensato di creare una classe
        *  "contesto" (SetFlexibleContract_InsertUpdateContext) che racchiude in sè l'intero stato del wf.
        *  Quando un'operazione viene ritentata (a seguito di un errore per es.) il valore di Parameter sarà
        *  una nuova istanza della classe contesto, mentre il valore Result viene mantenuto tale quale dalla scorsa
        *  esecuzione del wf (viene deserializzato da db dopo il costruttore).
        *  Siccome la prop. Parameter ha il setter privato, ho introdotto una nuova prop. Context.
        */
        public DTO.SetFlexibleContract_InsertUpdateContext Context
        {
            get
            {
                if (_context == null)
                {
                    _context = Result ?? Parameter;
                }
                return _context;
            }
            set
            {
                _context = value;
            }
        }

        protected virtual int ErrorCode { get { return 500; } }
        protected virtual bool DoErrorCallback { get { return true; } }


        protected InsertUpdate_StepBase(DTO.SetFlexibleContract_InsertUpdateContext parameter) 
            : base(parameter)
        {
            Result = parameter;
        }

        public override void Run()
        {
            try
            {
                RunStep();
            }
            catch (Exception ex)
            {
                if (DoErrorCallback && (!CanRetry || CurrentAttemp == MaxAttemps))
                {
                    Context.SysIntCallback = new RM.SysIntDTO
                    {
                        @ref = new RM.SysIntRef { id = Parameter.FlexibleContractId.HasValue ? Parameter.FlexibleContractId?.ToString() : Parameter.Request.@ref?.id },
                        login = Parameter.Request.businessPartner.@ref.commercialContract.login,
                        aru = Parameter.CloudUser?.Username,
                        registryId = Parameter.Request.businessPartner.@ref.commercialContract.id,
                        xCorrelationId = Parameter.Request.xCorrelationId,
                        contractCode = Parameter.Request.contractCode,
                        contractVersion = Parameter.Request.contractVersion,
                        validFrom = Parameter.ValidFrom,
                        validTo = Parameter.ValidTo,
                        error = new RM.SysIntError
                        {
                            code = ErrorCode.ToString(),
                            description = ex.Message
                        }
                    };

                    ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSysIntCallback", Context.SysIntCallback);
                }
                throw;
            }
            finally
            {
                Result = Context;
            }
        }

        protected abstract void RunStep();
    }
}
