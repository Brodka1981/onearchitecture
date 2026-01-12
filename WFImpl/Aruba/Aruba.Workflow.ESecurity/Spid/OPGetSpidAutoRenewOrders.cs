using Aruba.Business.DTO;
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
    public class OPGetSpidAutoRenewOrders : OperationBase<SpidAutoRenewSetUp,
                                                          SpidOrderToRenewResult<ServizioAddebitoAutomatico>,
                                                          NullWorkflowOperationValidator<SpidAutoRenewSetUp>>
    {
        private readonly int _idArticleOrder;
        private readonly string _pkOtpMobile;
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public OPGetSpidAutoRenewOrders(
            ISpidBusinessLayer spidBl,
            ISpidProvisioningProvider spidProvider,
            SpidAutoRenewSetUp parameter, // used for registry parameter on messagebroker
            string pkOtpMobile,
            int idArticleOrder
            )
            : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPGetSpidAutoRenewOrders", "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvider == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPGetSpidAutoRenewOrders", "ISpidProvisioningProvider"));
            _spidProvider = spidProvider;

            _pkOtpMobile = pkOtpMobile;
            _idArticleOrder = idArticleOrder;
        }

        public override void Reverse() { }

        public override void Run()
        {
            var serviziAddebitiAutomaticiConfig = _spidBl.GetServiziAddebitiAutomaticiConfig();

            var expireDays = serviziAddebitiAutomaticiConfig
                            .DaysToServiceExpiredAndMailsToSend
                            .DaysToServiceExpiredAndMailsToSend
                            .Where(i => i.DayToServiceExpired.HasValue)
                            .Select(g => g.DayToServiceExpired)
                            .OrderByDescending(o => o);

            Result = new SpidOrderToRenewResult<ServizioAddebitoAutomatico>();

            //Recupero gli ordini che sono scaduti dall'ultima volta che è girata la procedura a ieri
            if (serviziAddebitiAutomaticiConfig.LastDateAllCompleteExecution.HasValue)
            {
                try
                {
                    //ultima data (in negativo)
                    int startExpDate = DateTime.Now.Subtract(serviziAddebitiAutomaticiConfig.LastDateAllCompleteExecution.Value).Days * -1;
                    //(ieri)
                    int endExpDate = -1;

                    //eseguo solo se ci sono dei giorni in da recuperare
                    if (startExpDate < endExpDate)
                        Result.ServiceAutoRenewItems.AddRange(new List<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>>(
                            _spidBl.GetSPIDAutoRenewExpiringServices(startExpDate, endExpDate))
                            );
                }
                catch (Exception ex)
                {
                    Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
                    {
                        Message = string.Format("ERROR getting expired service for last completed executions ({0} days ago). Error: {1}",
                        serviziAddebitiAutomaticiConfig.LastDateAllCompleteExecution,
                        ex.Message),
                    });
                }
            }

            //Recupero quelli che sono scaduti in base alla configurazione delle scadenze
            foreach (int ep in expireDays)
            {
                try
                {
                    var xpServices = _spidBl.GetSPIDAutoRenewExpiringServices(ep, ep + 1);
                    if (xpServices != null && xpServices.Any())
                        Result.ServiceAutoRenewItems.AddRange(xpServices);

                }
                catch (Exception ex)
                {
                    Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
                    {
                        Message = string.Format("ERROR getting expired service for days : {0}. Error: {1}", ep, ex.Message),
                    });
                }
            }

        }

    }
}
