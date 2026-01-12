using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Redirect.DAL;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPEnqueueSslCertificatesRenovation : OperationBase<EnqueueSslCertificatesRenovation, EnqueueSslCertificatesRenovationResult, NullWorkflowOperationValidator<EnqueueSslCertificatesRenovation>>
    {
        private readonly ArubaDeliveryFullDAL _arubaDeliveryFullDAL;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPEnqueueSslCertificatesRenovation(EnqueueSslCertificatesRenovation parameter)
            : base(parameter)
        {
            this.Result = new EnqueueSslCertificatesRenovationResult();
            _arubaDeliveryFullDAL = new ArubaDeliveryFullDAL();
        }

        public override void Run()
        {
            try
            {
                this.Result.AddTiming(this.Parameter.DomainName);
                var installItemsLog = "";
                var allActiveItemsLog = "";
                var currentInstallationItemsLog = "";
                var canRenew = false;
                var recentlyAutomaticRenewRequest = false;

                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                var log = new SslCertificateRenewLog()
                {
                    ProcessId = this.Parameter.ProcessId,
                    DomainName = this.Parameter.DomainName,
                    ServiceId = this.Parameter.ServiceID,
                    StartTime = DateTime.UtcNow,
                    HasError = false
                };

                try
                {
                    var _hostingTypeRecognizer = new ServiceWrapper.HostingTypeRecognizer();
                    var DELIVERY_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    // Controllo che non ci siano già state esecuzioni del workflow per lo stesso service id negli ultimi 3 giorni
                    var recentLogsCount = _arubaDeliveryFullDAL.GetNumberOfRecentSslCertificateRenewLog(this.Parameter.ServiceID, this.Parameter.DomainName, Convert.ToInt32(ConfigurationManager.AppSettings["WFEnqueueSslCertificatesRenovation_LastExec_Days"]));

#if DEBUG
                    recentLogsCount = 0;
#endif
                    // Non ci devono essere già richieste di rinnovo automatico pendenti
                    if (recentLogsCount == 0)
                    {
                        var technorailDAL = new ArubaTechnorailDAL();
                        var ordineHosting = technorailDAL.ArubaTechnorailContext
                            .USP_SSLRenew_OrdineHosting(this.Parameter.DomainName)
                            .SingleOrDefault();

                        this.Result.AddTiming(this.Parameter.DomainName);

                        /*  1) L'ordine non è null  
                            2) La data scadenza è valida(dovrebbe sempre esserla) 
                            3) Non siamo al limite del grace period
                        NB: il limite è -1 giorno rispetto a quando gira la console della revoca automatica */

                        if (ordineHosting != null && ordineHosting.DataScadenza.HasValue)
                        {
                            canRenew = OperationsCommon.DomainCanRenew(this.Parameter.DomainName, ordineHosting.DataScadenza.Value.Date);

                            if (canRenew) /// TRUE
                            {
                                // get old certificate
                                var sslCertificateServicesResult = DELIVERY_ReadModelInterface.GetSslCertificateService(this.Parameter.ServiceID);
                                this.Result.DomainBlocked = technorailDAL.Is_DomainBlocked_By_OrderID(ordineHosting.IDOrdine);
                                // Check if certificate is provisioned (get domains with installed certificates) --- Nothing
                                var oldItems = DELIVERY_ReadModelInterface.GetSslCertificateInstallServices(null, null, null, this.Parameter.ServiceID);

                                List<SslCertificateRenewal.Installation> installItems = oldItems
                                        .Where(s => s.SslCertificateInstallServiceStatusID ==
                                                (int)SslCertificateInstallServiceStatus.Provisioned
                                            || s.SslCertificateInstallServiceStatusID ==
                                                (int)SslCertificateInstallServiceStatus.ProvisioningError)
                                        .Select(p => new SslCertificateRenewal.Installation()
                                        {
                                            DomainName = sslCertificateServicesResult.DomainName,
                                            HostingType = (SslCertificateInstallServiceHostingType)p.SslCertificateInstallServiceHostingTypeID,
                                            IdDominio = p.IdDominio,
                                            IdDominioTerzoLivello = p.IdDominioTerzoLivello,
                                            IdArticolo = p.IdArticolo,
                                            DomainName_Installing = p.DomainName
                                        })
                                        .Distinct()
                                        .ToList();

                                List<USP_SSLGetInstallDomainsByDomainName_Result> activeItems = technorailDAL.ArubaTechnorailContext
                                        .USP_SSLGetInstallDomainsByDomainName(this.Parameter.DomainName).ToList();
                                var redirectItems = oldItems.Where(a => a.SslCertificateInstallServiceHostingTypeID == (int)SslCertificateInstallServiceHostingType.Redirect
                                    || a.HostyngType == SslCertificateInstallServiceHostingType.Redirect.ToString()).ToList();
                                if (redirectItems.Any())
                                {
                                    // Add redirect Here
                                    var dalRedirect = new ArubaRedirectDAL();
                                    foreach (var redirectItem in redirectItems)
                                    {
                                        if (dalRedirect.GetAttivo(redirectItem.DomainName))
                                        {
                                            // Add redirect installation
                                            activeItems.Add(new USP_SSLGetInstallDomainsByDomainName_Result()
                                            {
                                                DomainName = redirectItem.ParentDomainName,
                                                DomainName_Installing = redirectItem.DomainName,
                                                HostingType = (int)SslCertificateInstallServiceHostingType.Redirect,
                                                IdArticolo = redirectItem.IdArticolo.Value,
                                                IdDominio = redirectItem.IdDominio,
                                                IdDominioTerzoLivello = redirectItem.IdDominioTerzoLivello
                                            });
                                        }
                                    }
                                }
                                // HostingCDN Add if not exists inside the active items list
                                var hostingCDN = oldItems.FirstOrDefault(a => a.SslCertificateInstallServiceHostingTypeID == (int)SslCertificateInstallServiceHostingType.HostingCDN
                                  || a.HostyngType == SslCertificateInstallServiceHostingType.HostingCDN.ToString());
                                if (hostingCDN != null)
                                {
                                    var cdnService = new HostingCDN_ServiceWrapper();
                                    if (cdnService.GetCDN(hostingCDN.DomainName, false) != null && !activeItems.Select(a => a.HostingType).Contains((int)SslCertificateInstallServiceHostingType.HostingCDN))
                                    {
                                        activeItems.Add(new USP_SSLGetInstallDomainsByDomainName_Result()
                                        {
                                            DomainName = hostingCDN.ParentDomainName,
                                            DomainName_Installing = hostingCDN.DomainName,
                                            HostingType = (int)SslCertificateInstallServiceHostingType.HostingCDN,
                                            IdArticolo = hostingCDN.IdArticolo.Value,
                                            IdDominio = hostingCDN.IdDominio,
                                            IdDominioTerzoLivello = hostingCDN.IdDominioTerzoLivello
                                        });
                                    }
                                }

                                this.Result.AddTiming(this.Parameter.DomainName);

                                log.OrderId = ordineHosting.IDOrdine;
                                log.ExpiryDate = ordineHosting.DataScadenza;

                                this.Result.InstallationServiceNotExists = (activeItems?.Count == 0);

                                var noteText = "";
                                if (this.Result.DomainBlocked)
                                    noteText = $"E' stato riscontrato un problema aperto per il dominio {this.Parameter.DomainName}.";
                                else if (this.Result.InstallationServiceNotExists)
                                    noteText = $"Non sono state trovate installazioni attive per il dominio {this.Parameter.DomainName}.";

                                if (!string.IsNullOrEmpty(noteText))
                                    delivery_ModelInterface.InsertServiceNote(this.Parameter.ServiceID, noteText, this.Parameter.UserIns);

                                if (!this.Result.InstallationServiceNotExists)
                                {
                                    // One item ArubaDrive
                                    List<SslCertificateRenewal.Installation> allActiveItems = new List<SslCertificateRenewal.Installation>();
                                    foreach (USP_SSLGetInstallDomainsByDomainName_Result activeItem in activeItems)
                                    {
                                        try
                                        {
                                            SslCertificateRenewal.Installation newItem = new SslCertificateRenewal.Installation()
                                            {
                                                DomainName = sslCertificateServicesResult.DomainName,
                                                HostingType = _hostingTypeRecognizer.GetSslCertificateInstallServiceHostingType(
                                                                                    activeItem.DomainName,
                                                                                    activeItem.DomainName_Installing,
                                                                                    (SslCertificateInstallServiceHostingType)activeItem.HostingType),
                                                IdDominio = activeItem.IdDominio,
                                                IdDominioTerzoLivello = activeItem.IdDominioTerzoLivello,
                                                IdArticolo = activeItem.IdArticolo,
                                                DomainName_Installing = activeItem.DomainName_Installing
                                            };
                                            allActiveItems.Add(newItem);
                                        }
                                        catch (WorkflowOperationException ex)
                                        {
                                            log.HasError = true;
                                            log.Error = string.IsNullOrEmpty(log.Error) ? $"Errore durante il rinnovo del terzo livello Id : {activeItem.IdDominioTerzoLivello} - {ex} ; "
                                                : (log.Error + $"\nErrore durante il rinnovo del terzo livello Id : {activeItem.IdDominioTerzoLivello} - {ex} ; ");
                                        }
                                    }

                                    List<SslCertificateRenewal.Installation> currentInstallations = allActiveItems
                                            // analyze interections of 2 lists (previous installations and active services).
                                            // Linux == LinuxNew in this comparison
                                            .Where(t =>
                                                installItems.Exists(i =>
                                                    (i.DomainName == t.DomainName || "www." + i.DomainName == t.DomainName ||
                                                    i.DomainName == "www." + t.DomainName)
                                                    && (i.DomainName_Installing == t.DomainName_Installing
                                                        || i.HostingType == SslCertificateInstallServiceHostingType.BaseKit
                                                        || i.HostingType == SslCertificateInstallServiceHostingType.Flazio
                                                        )
                                                    && (i.HostingType == t.HostingType
                                                        || (i.HostingType == SslCertificateInstallServiceHostingType.Linux
                                                            && t.HostingType == SslCertificateInstallServiceHostingType.LinuxNew)
                                                        || (i.HostingType == SslCertificateInstallServiceHostingType.LinuxNew
                                                            && t.HostingType == SslCertificateInstallServiceHostingType.Linux)
                                                    ))).ToList();

                                    List<SslCertificateRenewal.Installation> activeItemAddedWithoutInstallation = new List<SslCertificateRenewal.Installation>();
                                    foreach (SslCertificateRenewal.Installation activeItem in allActiveItems)
                                    {
                                        if (!currentInstallations.Contains(activeItem))
                                        {
                                            // Check if among the active but excluded services there is the certificate
                                            if (OperationsCommon.VerifyCertificateWithOpenSSL(activeItem.DomainName, activeItem.DomainName_Installing, activeItem.HostingType))
                                            {
                                                currentInstallations.Add(activeItem); // Add in currentInstallations
                                                activeItemAddedWithoutInstallation.Add(activeItem); // Add in log
                                            }
                                        }
                                    }
                                    // Install item log
                                    installItemsLog = string.Join("\r\n", installItems.Select(a => string.Format("Name:{0} Installing Name:{1} HostingType:{2}",
                                        a.DomainName, a.DomainName_Installing, a.HostingType.ToString())));
                                    // Active items log
                                    allActiveItemsLog = string.Join("\r\n", allActiveItems.Select(a => string.Format("Name:{0} Installing Name:{1} HostingType:{2}",
                                        a.DomainName, a.DomainName_Installing, a.HostingType.ToString())));
                                    // current installation log
                                    currentInstallationItemsLog = string.Join("\r\n", currentInstallations.Select(a => string.Format("Name:{0} Installing Name:{1} HostingType:{2}",
                                        a.DomainName, a.DomainName_Installing, a.HostingType.ToString())));

                                    if (this.Result.DomainBlocked)
                                    {   // if the domain is blocked also the installation for hosting Linux is blocked
                                        currentInstallations.RemoveAll(x => x.HostingType == SslCertificateInstallServiceHostingType.Linux);
                                    }

                                    var sslCertificateRenewalAsync = new SslCertificateRenewalAsync()
                                    {
                                        CompanyCode = this.Parameter.CompanyCode,
                                        CustomerCode = ordineHosting.IDAnagrafica.ToString(),
                                        DomainName = this.Parameter.DomainName,
                                        Installations = currentInstallations.ToArray(),
                                        CA_Certificate_ID = sslCertificateServicesResult.CA_Certificate_ID,
                                        ServiceID = sslCertificateServicesResult.ServiceID,
                                        Name = ordineHosting.Name,
                                        Surname = ordineHosting.Surname,
                                        CodiceFiscale = ordineHosting.CodiceFiscale,
                                        PartitaIva = ordineHosting.PartitaIva,
                                        Email = ordineHosting.Email,
                                        Notes = string.Format(
                                            "Rinnovo {0} - Ordine {1} / Data Scadenza Dominio {2} / ServiceId {3} HostingTypes - [{4}]",
                                            this.Parameter.TipoRinnovo, ordineHosting.IDOrdine,
                                            ordineHosting.DataScadenza.Value.ToLocalTime(),
                                            sslCertificateServicesResult.ServiceID, String.Join(",", currentInstallations.Select(a => a?.HostingType.ToString() ?? ""))),
                                        UserIns = this.Parameter.UserIns,
                                        SkipEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                                        SkipUpdateExpireDate = this.Parameter.SkipUpdateExpireDate,
                                    };

#if DEBUG

                                    var msgRequest = GetMessageBrokerRequest(sslCertificateRenewalAsync);
                                    var wfResult = new WFRenewSslCertificatesAsync(msgRequest);
                                    wfResult.Run();

#else

                                    /* Activate WFRenewSslCertificatesAsync workflow */
                                    var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                                        "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificatesAsync",
                                        sslCertificateRenewalAsync);

                                    if (wfResult == null)
                                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

                                    if (!wfResult.Success)
                                        throw new ApplicationException($"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, sys-error:{wfResult.ResultSystemMessage}");

#endif
                                    log.HasInstallation = (currentInstallations != null && currentInstallations.Count > 0);

                                    var renewLog = new SslCertificateRenewalAsyncLog(sslCertificateRenewalAsync)
                                    {
                                        MessageID = ParentWorkflow?.Message?.MessageId,
                                        DomainBlocked = Result.DomainBlocked,
                                    };
                                    log.ObjectSerialized = renewLog.XmlSerializeObject();
                                    log.ActiveItemAddedWithoutInstallation = activeItemAddedWithoutInstallation.XmlSerializeObject();
                                }
                            }
                            else
                            {
                                this.Result.DomainExpiredOrNotValidOrder = true;
                                OperationsCommon.SetDomainNotValid(delivery_ModelInterface, this.Parameter.ServiceID, log);
                            }
                        }
                        else
                        {
                            this.Result.DomainExpiredOrNotValidOrder = true;
                            OperationsCommon.SetDomainNotValid(delivery_ModelInterface, this.Parameter.ServiceID, log);
                        }
                    }
                    else
                    {
                        // setto il flag di recente rinnovo automatico a true per evitare che logghi
                        recentlyAutomaticRenewRequest = true;
                    }
                }
                catch (Exception ex)
                {
                    log.Error = ex.ToString();
                    log.HasError = true;
                }
                finally
                {
                    this.Result.AddTiming(this.Parameter.DomainName);
                    log.EndTime = DateTime.UtcNow;
                }

                try
                {
                    if (!recentlyAutomaticRenewRequest)
                    {
                        log.Error += ("\r\nInstall Items:\r\n" + installItemsLog + "\r\nAll Active Items:\r\n" + allActiveItemsLog +
                            "\r\nCurrent Install Items\r\n" + currentInstallationItemsLog);

                        delivery_ModelInterface.SslInsertRenewLog(
                            log.ProcessId, log.StartTime, log.EndTime,
                            log.ServiceId, log.DomainName, log.OrderId,
                            log.ExpiryDate, log.HasInstallation, log.DomainExpiredOrNotValidOrder,
                            log.ObjectSerialized, log.HasError, log.Error, log.ActiveItemAddedWithoutInstallation);
                        //
                    }
                }
                catch (Exception exc)
                {
                    this.Result.InsertRenewLogError =
                        JsonConvert.SerializeObject(new
                        {
                            log,
                            exc
                        });
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_ENQUEUE_SSL_CERTIFICATE_RENOVATION_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public MessageBrokerRequest GetMessageBrokerRequest<T>(T par, string companyCode = null, string userName = null)
        {
            if (string.IsNullOrEmpty(companyCode))
                companyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode"); ;
            if (string.IsNullOrEmpty(userName))
                userName = ConfigurationManager.AppSettings.Get("DefaultLogin");
            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = GetUserContext(companyCode, userName);
            messageBrokerRequest.AddWorkflowParameter(par);

            messageBrokerRequest.ClientIP = "127.0.0.1";
            messageBrokerRequest.AppName = "Unit Test";
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.Version = "0.1.23";

            return messageBrokerRequest;
        }

        public UserContext GetUserContext(string companyCode, string userName)
        {
            return ModelInterfaceBase.GetUserContext(companyCode, userName);
        }
    }
}