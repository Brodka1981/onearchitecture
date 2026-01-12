using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetLastSpidDataFromProvider : OperationBase<int, GetLastSpidDataFromProviderResult, OPGetSpidDataFromSourcesValidator>
    {

        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;
        private readonly bool PermitDelete;

        public override void Reverse() { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public OPGetLastSpidDataFromProvider(ISpidProvisioningProvider spidProvider, ISpidBusinessLayer spidBl, int idAnagraficaTechnorail, bool permitDelete) : base(idAnagraficaTechnorail)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvider == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, "ISpidProvisioningProvider"));
            _spidProvider = spidProvider;

            PermitDelete = permitDelete;
        }

        public override void Run()
        {
            Result = new GetLastSpidDataFromProviderResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                SpidsFromProviderToUpdate = new List<Business.DTO.ExternalServices.Exentrica.Spid>(),
                IdentityServicesToCancel = new List<int>(),
            };

            try
            {
                // nuovo metodo e response obj che torna anche il subaccount
                // preleva le sole identità riferiti agli spid e subaccount, no credenziali
                var serviceDetails = _spidBl.GetSpidServiceAndSubaccountFromCustomerId(Parameter).ToList();

                // verifico se servizio importato/trasferito su altro utente
                // in caso affermativo non devo allineare delivery (rimuovo da serviceDetails)
                // nota, in fase 2 valutare aggiunta di un campo apposito per stoppare l'allineamento
                var serviceDeletedWithSubaccount = serviceDetails
                    .Where(x => x.ServiceStatusID == (int)ServiceStatus.Deleted && !string.IsNullOrEmpty(x.SpidSubAccountName)).ToList();

                // rimuovo tutte le identità "sub" che sono diventate "indipendenti"
                serviceDeletedWithSubaccount.ForEach(x =>
                {
                    var otherSpidByAidp = _spidBl.GetSpidIdentityServiceByIdentityId(x.SpidIdentityId, true)
                                                 .Where(s => !s.CustomerID.Equals(x.CustomerID)
                                                           && s.ServiceID > x.ServiceID);

                    if (otherSpidByAidp.Any())
                        serviceDetails.Remove(x);
                });


                if (serviceDetails == null || !serviceDetails.Any())
                    AddInformation(SeverityType.INFO, MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY_FROM_CUSTOMERID.AddPar(Parameter).Message);
                else
                {
                    // get all identity spid
                    var identities = serviceDetails.Where(s => !s.ParentServiceID.HasValue).Select(s => s.ServiceID).Distinct().ToList();

                    if (identities != null && identities.Any())
                    {
                        string aidp;

                        // loop
                        foreach (var serviceIDIdentity in identities.OrderBy(a => a))
                        {
                            aidp = _spidBl.GetSpidIdentityIdFromServiceId(serviceIDIdentity);

                            if (string.IsNullOrWhiteSpace(aidp))
                                AddInformation(SeverityType.INFO, "AIDP doesn't allocated for ListOfServiceID: ", serviceIDIdentity);
                            else
                            {
                                SpidIdentityStatus identityStatus;

                                try
                                {
                                    identityStatus = _spidProvider.GetIdentityStatus(aidp);
                                }
                                catch (Exception  exc)
                                {
                                    AddInformation(SeverityType.ERROR, " ERROR AIDP ", aidp, " Message: ", exc.Message, " StackTrace: ", exc.StackTrace);
                                    continue;
                                }
                                if (identityStatus == null && PermitDelete)
                                    Result.IdentityServicesToCancel.Add(serviceIDIdentity);
                                else
                                {
                                    try
                                    {
                                        var identification =  _spidBl.GetSpidDevisuType(
                                            serviceDetails.Where(k => k.ServiceID.Equals(serviceIDIdentity))
                                            .Select(o => o.SpidIdentificationTypeId)
                                            .FirstOrDefault());

                                        var spidService = _spidProvider.GetEntireSpidService(aidp, identification);
                                        if (spidService != null)
                                        {
                                            Result.SpidsFromProviderToUpdate.Add(spidService);
                                        }
                                        else
                                        {
                                            AddInformation(SeverityType.WARNING,
                                                string.Format("OPGetLastSpidDataFromProvider - Calling _spidProvider.GetEntireSpidService with parameters aidp: {0}, identification: {1}, has returned null.", aidp, identification));
                                        }
                                    }
                                    catch (Exception exProvider)
                                    {
                                        AddInformation(SeverityType.WARNING, " ERROR AIDP ", aidp, " Message: ", exProvider.Message, " StackTrace: ", exProvider.StackTrace);
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.ERROR, "Message: ", ex.Message, "StackTrace: ", ex.StackTrace);
            }
        }

        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            System.Text.StringBuilder appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.Append(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }

    }
}
