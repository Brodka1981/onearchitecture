using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPSpidAutoRenewRemainderGet : OperationBase<int, 
                                                             SpidOrderToRenewResult<ServizioAddebitoAutomatico>, 
                                                             NullWorkflowOperationValidator<int>
                                                            >
    {
        private readonly int _remainderDaysLimit;
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;

        public OPSpidAutoRenewRemainderGet(ISpidBusinessLayer spidBl, ISpidProvisioningProvider spidProvider, int parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPSpidAutoRenewRemainderGet", "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvider == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPSpidAutoRenewRemainderGet", "ISpidProvisioningProvider"));
            _spidProvider = spidProvider;

            _remainderDaysLimit = parameter;
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new SpidOrderToRenewResult<ServizioAddebitoAutomatico>();

            try
            {

                //Getting expiring orders
                var xpServices = _spidBl.GetSPIDAutoRenewExpiringServices(_remainderDaysLimit, _remainderDaysLimit + 1);

                if (xpServices != null && xpServices.Any())
                {

                    xpServices.ForEach(item =>
                    {
                        // Reset
                        int parentServiceId = item.ParentServiceId ?? item.IDService;

                        SpidDevisuType identificationType;
                        List<SpidServiceData> serviceDatas = null;
                        RenewLockingCondition cond = null;
                        Business.DTO.ExternalServices.Exentrica.Spid spidUpdated = null;
                        SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> responseCheck = item;

                        try
                        {

                            responseCheck.CanRenew = true;

                            // recupero tutti i servizi tramite idanagrafica
                            serviceDatas = _spidBl.GetSpidServiceFromCustomerId(responseCheck.IDAnagrafica);

                            // se non trovo
                            if (serviceDatas == null || !serviceDatas.Any())
                                throw new Exception("No services found for CustomerID:" + responseCheck.IDAnagrafica);

                            // recupero solo l'intera identità del servizio in esame
                            var principalService = serviceDatas.Where(a => !a.ParentServiceId.HasValue && a.ServiceID.Equals(parentServiceId) && !string.IsNullOrWhiteSpace(a.SpidId)).FirstOrDefault();

                            if (principalService == null)
                                throw new Exception("No ParentServiceID found for ServiceId:" + parentServiceId);

                            // prelevo il tipo di identificazione
                            identificationType = _spidBl.GetSpidIdentificationTypeFromParentServiceID(parentServiceId);

                            // prelevo l'identità da SPID BE
                            spidUpdated = _spidProvider.GetEntireSpidService(principalService.SpidId, identificationType);

                            // calcolo le condizioni di rinnovo
                            cond = _spidBl.GetSpidRenewLockingConditions(responseCheck.IDService, responseCheck.ArticleID, spidUpdated);

                            // verifico se è possibile proseguire col rinnovo
                            responseCheck = _spidBl.CheckRenewService(responseCheck, cond, spidUpdated.SpidIdentityRenewabilityData);

                        }
                        catch (Exception ex)
                        {
                            var errorMessage = String.Format("ERROR getting duration for the checking renew conditions for service: {0}. Error: {1} : StackTrace : {2}", responseCheck.IDService, ex.Message, ex.StackTrace);

                            responseCheck.CanRenew = false;
                            responseCheck.CanRenewLockingMessage = errorMessage;

                            Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
                            {
                                Message = errorMessage,
                                ServiceId = responseCheck.IDService
                            });
                        }

                        Result.ServiceAutoRenewItems.Add(responseCheck);

                    });

                }

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_SEND_RENEW_REMINDER_GET, ex);
            }

        }
    }
}
