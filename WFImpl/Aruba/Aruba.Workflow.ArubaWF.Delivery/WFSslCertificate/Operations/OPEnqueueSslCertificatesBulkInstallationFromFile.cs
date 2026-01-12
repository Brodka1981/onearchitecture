using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Dynamic;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;
using System.Net;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPEnqueueSslCertificatesBulkInstallationFromFile : OperationBase<EnqueueSslCertificatesBulkInstallationFromFile, EnqueueSslCertificatesBulkInstallationFromFileResult, NullWorkflowOperationValidator<EnqueueSslCertificatesBulkInstallationFromFile>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPEnqueueSslCertificatesBulkInstallationFromFile(EnqueueSslCertificatesBulkInstallationFromFile parameter)
            : base(parameter)
        {
            this.Result = new EnqueueSslCertificatesBulkInstallationFromFileResult();
            this.Result.ProcessId = this.Parameter.ProcessId;
        }

        private readonly ArubaTechnorailDAL arubaTechnorailDAL = new ArubaTechnorailDAL();

        public override void Run()
        {
            try
            {
                this.Result.AddTiming(this.Parameter.DomainName);
                this.ParentWorkflow.Message.ReferenceValue = this.Parameter.DomainName;
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                 
                var dominio = arubaTechnorailDAL.ArubaTechnorailContext.Domini
                    .Where(d => d.NomeDominio == this.Parameter.DomainName && (d.Status == 3 || d.Status == 48))
                    .SingleOrDefault();

                var terzoLivello = default(TerziLivelli);

                if (dominio == null)
                {
                    terzoLivello = arubaTechnorailDAL.ArubaTechnorailContext.TerziLivelli
                        .Where(t => t.NomeTerzoLivello == this.Parameter.DomainName && t.StatoServizio == 3
                            && arubaTechnorailDAL.ArubaTechnorailContext.Domini.Any(d => d.IDDominio == t.IDDominio && d.Status == 3))
                        .SingleOrDefault();

                    if (terzoLivello != null)
                    {
                        dominio = arubaTechnorailDAL.ArubaTechnorailContext.Domini
                            .Where(d => d.IDDominio == terzoLivello.IDDominio).SingleOrDefault();
                    }
                    else
                    {
                        this.Result.DomainErrorMessages.Add(
                            this.Parameter.DomainName, "Dominio/TerzoLivello non trovato o in stato non valido");
                        return;
                    }
                }

                var sslCertificateInstallServices = this.Get_SslCertificateInstallServices(dominio, terzoLivello);

                if (this.Result.DomainErrorMessages.ContainsKey(this.Parameter.DomainName))
                {
                    return;
                }
                else if (!(sslCertificateInstallServices?.Any()).GetValueOrDefault())
                {
                    this.Result.DomainErrorMessages.Add(
                        this.Parameter.DomainName, "Nessuna installazione possibile");
                    return;
                }

                foreach (var sslCertificateInstallService in sslCertificateInstallServices)
                {
                    try
                    {
                        this.ParentWorkflow.Message.ReferenceValue = sslCertificateInstallService.domainName_Installing;
                        var sslCertificateProvisionVerificationResult =  new SslCertificateProvisionVerificationResult();

                        try
                        {
                            SslCertificateInstallServiceHostingType hostingType1 = SslCertificateInstallServiceHostingType.Unknown;
                            try { hostingType1 = (SslCertificateInstallServiceHostingType)sslCertificateInstallService._hostingType; }
                            catch
                            { 
                                try { hostingType1 = (SslCertificateInstallServiceHostingType)sslCertificateInstallService.hostingType; } catch { } 
                            }

                            OPVerifySslCertificateProvision.Verify(
                                 sslCertificateInstallService.sslCertificateServicesResult.DomainName,
                                 sslCertificateInstallService.domainName_Installing,
                                 hostingType1,
                                 sslCertificateInstallService.sslCertificateServicesResult.Certificate_SerialNumber,
                                 sslCertificateProvisionVerificationResult);

                            this.Add_InstallServiceErrorsMessages(sslCertificateInstallService, $"Certificato già installato");
                        }
                        catch (WorkflowOperationException we)
                        {
                            if (!sslCertificateProvisionVerificationResult.StatusCodes.Any())
                            { 
                                this.Add_InstallServiceErrorsMessages(sslCertificateInstallService, 
                                    $"Errore verifica installazione certificato: ({we.SystemException.Message})");
                                continue;                                           
                            }
                        }

                        var companyCode = cust_ReadModelInterface.GetCompanyCodeById(
                                sslCertificateInstallService.sslCertificateServicesResult.CompanyID);

                        SslCertificateInstallServiceHostingType hostingType2 = SslCertificateInstallServiceHostingType.Unknown;
                        try { hostingType2 = (SslCertificateInstallServiceHostingType)sslCertificateInstallService._hostingType; }
                        catch
                        {
                            try { hostingType2 = (SslCertificateInstallServiceHostingType)sslCertificateInstallService.hostingType; } catch { }
                        }

                        var sslCertificateInstallation = new SslCertificateInstallation()
                        {
                            ServiceID = sslCertificateInstallService.sslCertificateServicesResult.ServiceID,
                            CompanyCode = companyCode,
                            IdDominio = dominio.IDDominio,
                            IdDominioTerzoLivello = terzoLivello?.IDTerzoLivello,
                            IdArticolo = sslCertificateInstallService.articoliDominio.IDArticolo,
                            CustomerCode = Convert.ToString(sslCertificateInstallService.sslCertificateServicesResult.CustomerID),
                            CodiceFiscale = sslCertificateInstallService.sslCertificateServicesResult.CodiceFiscale,
                            PartitaIva = sslCertificateInstallService.sslCertificateServicesResult.PartitaIva,
                            Email = sslCertificateInstallService.sslCertificateServicesResult.Email,
                            Surname = sslCertificateInstallService.sslCertificateServicesResult.Surname,
                            Name = sslCertificateInstallService.sslCertificateServicesResult.Name,
                            DomainName = sslCertificateInstallService.sslCertificateServicesResult.DomainName,
                            DomainName_Installing = sslCertificateInstallService.domainName_Installing,

                            HostingType = hostingType2,
                            Note = "Installazione BULK From FILE",
                            SkipEmailNotification = this.Parameter.SkipCustomerEmailNotification,
                            SkipForceSsl = true,
                            IsRenew = (int)sslCertificateInstallService.sslCertificateServicesResult.SslCertificateServiceStatusID ==
                                (int)SslCertificateServiceStatus.Renewed,
                            UserIns = this.Parameter.UserIns,
                        };

#if DEBUG

                        var msgRequest = GetMessageBrokerRequest(sslCertificateInstallation);
                        var wf = new WFInstallSslCertificate(msgRequest);
                        wf.Run();

                        if (wf.Result == null)
                            throw new ApplicationException($"Unable to ExecuteWorkflowAsync, no operation done");

#else
             

                        var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                            "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFInstallSslCertificate",
                            sslCertificateInstallation);

                        if (wfResult == null)
                            throw new ApplicationException(
                                $"Unable to ExecuteWorkflowAsync, no operation done");

                        if (!wfResult.Success)
                            throw new ApplicationException(
                                $"Unable to ExecuteWorkflowAsync, error:{wfResult.ResultMessage}, " +
                                $"sys-error:{wfResult.ResultSystemMessage}");

#endif

                        this.Result.InstallServiceCount++;
                    }
                    catch (Exception ex)
                    {
                        this.Add_InstallServiceErrorsMessages(sslCertificateInstallService, ex.ToString());
                    }
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_ENQUEUE_SSL_CERTIFICATE_BULK_INSTALLATION_FROM_FILE_FAILED)
                {
                    SystemException = e
                };
            }
            finally
            {
                this.Result.AddTiming(this.Parameter.DomainName);
            }
        }

        private List<dynamic> Get_SslCertificateInstallServices(Domini dominio, TerziLivelli terzoLivello)
        {
            var sslCertificateInstallServices = new List<dynamic>();

            var idArticoloServizio = terzoLivello?.IDArticoloServizio ?? dominio.IDArticoloServizio.Value;

            var articoliDominio = this.arubaTechnorailDAL.ArubaTechnorailContext.ArticoliDominio
                     .Where(a => a.IDArticolo == idArticoloServizio).Single();

            var sslCertificateDomainName = dominio.NomeDominio;

            if (terzoLivello != null
                && articoliDominio.Windows.GetValueOrDefault()
                && articoliDominio.Linux.GetValueOrDefault())
            {
                sslCertificateDomainName = terzoLivello.NomeTerzoLivello;
            }

            var sslCertificateServicesResult = this.Get_SslCertificateServicesResult(sslCertificateDomainName);
            if (sslCertificateServicesResult != null)
            {
                sslCertificateInstallServices.AddRange(
                    this.Get_SslCertificateInstallServices(dominio, terzoLivello,
                       articoliDominio, sslCertificateServicesResult));
            }

            if (terzoLivello == null)
            {
                if (sslCertificateServicesResult != null)
                {
                    if (arubaTechnorailDAL.Is_Swite_Configured(dominio.NomeDominio))
                    {
                        sslCertificateInstallServices.Add(new
                        {
                            sslCertificateServicesResult,
                            domainName_Installing = $"www.{dominio.NomeDominio}",
   
                            _hostingType = SslCertificateInstallServiceHostingType.Swite,
                            articoliDominio
                        });
                    }

                    var flazio_SslCertificateInstallServiceDomainName =
                                arubaTechnorailDAL.Get_Flazio_SslCertificateInstallServiceDomainName(
                                terzoLivello?.NomeTerzoLivello ?? dominio.NomeDominio
                                );
                    if (!string.IsNullOrEmpty(flazio_SslCertificateInstallServiceDomainName))
                    {
                        sslCertificateInstallServices.Add(new
                        {
                            sslCertificateServicesResult,
                            domainName_Installing = flazio_SslCertificateInstallServiceDomainName,
       
                            _hostingType = SslCertificateInstallServiceHostingType.Flazio,
                            articoliDominio
                        });
                    }

                    var baseKit_SslCertificateInstallServiceDomainName =
                        arubaTechnorailDAL.Get_BaseKit_SslCertificateInstallServiceDomainName(
                            terzoLivello?.NomeTerzoLivello ?? dominio.NomeDominio);                    

                    if (!string.IsNullOrEmpty(baseKit_SslCertificateInstallServiceDomainName))
                    {
                        sslCertificateInstallServices.Add(new
                        {
                            sslCertificateServicesResult,
                            domainName_Installing = baseKit_SslCertificateInstallServiceDomainName,
       
                            _hostingType = SslCertificateInstallServiceHostingType.BaseKit,
                            articoliDominio
                        });
                    }

                    if (arubaTechnorailDAL.Has_EPages(dominio.NomeDominio))
                    {
                        sslCertificateInstallServices.Add(new
                        {
                            sslCertificateServicesResult,
                            domainName_Installing = "www." + dominio.NomeDominio,
           
                            _hostingType = SslCertificateInstallServiceHostingType.Epages,
                            articoliDominio
                        });
                    }

                }

                var terziLivelli_Join_ArticoliDominio =
                    this.arubaTechnorailDAL.ArubaTechnorailContext.TerziLivelli
                        .Join(this.arubaTechnorailDAL.ArubaTechnorailContext.ArticoliDominio,
                            tl => tl.IDArticoloServizio,
                            ad => ad.IDArticolo,
                            (tl, ad) => new { tl, ad })
                        .Where(tl_j_ad => tl_j_ad.tl.IDDominio != null
                            && tl_j_ad.tl.IDDominio == dominio.IDDominio
                            && tl_j_ad.tl.StatoServizio != null
                            && tl_j_ad.tl.StatoServizio == 3
                            && ((tl_j_ad.ad.Windows != null && tl_j_ad.ad.Windows.Value)
                                || (tl_j_ad.ad.Linux != null && tl_j_ad.ad.Linux.Value)))
                        .ToList();

                foreach (var terziLivello_Join_ArticoliDominio in terziLivelli_Join_ArticoliDominio)
                {
                    var sslCertificateServicesResult_terzoLivello = sslCertificateServicesResult;

                    if (terziLivello_Join_ArticoliDominio.ad.Windows.GetValueOrDefault()
                        && terziLivello_Join_ArticoliDominio.ad.Linux.GetValueOrDefault())
                    {
                        sslCertificateServicesResult_terzoLivello =
                            this.Get_SslCertificateServicesResult(
                                terziLivello_Join_ArticoliDominio.tl.NomeTerzoLivello);
                    }

                    if (sslCertificateServicesResult_terzoLivello == null)
                    {
                        continue;
                    }

                    sslCertificateInstallServices.AddRange(
                        this.Get_SslCertificateInstallServices(dominio, terziLivello_Join_ArticoliDominio.tl,
                            terziLivello_Join_ArticoliDominio.ad, sslCertificateServicesResult_terzoLivello));
                }
            }
            return sslCertificateInstallServices;
        }
        private List<dynamic> Get_SslCertificateInstallServices(
            Domini dominio, TerziLivelli terzoLivello, ArticoliDominio articoliDominio,
            SslCertificateServicesResult sslCertificateServicesResult)
        {
            var sslCertificateInstallServices = new List<dynamic>();            

            if (articoliDominio.SpazioWeb.GetValueOrDefault())
            {
                      var hostingTypes = new List<SslCertificateInstallServiceHostingType>();

                if (articoliDominio.Linux.GetValueOrDefault())
                    hostingTypes.Add(SslCertificateInstallServiceHostingType.LinuxNew);
       
                if (articoliDominio.Windows.GetValueOrDefault())
                    hostingTypes.Add(SslCertificateInstallServiceHostingType.Windows);
       
                foreach (var hostingType in hostingTypes)
                {
                    var sslCertificate_DomainName_Installing_Prefix = "";
                    if (hostingTypes.Count == 2)
                    {
                        switch (hostingType)
                        {
                            case SslCertificateInstallServiceHostingType.Windows:
                                sslCertificate_DomainName_Installing_Prefix = "win";
                                break;
                            case SslCertificateInstallServiceHostingType.LinuxNew:
                                sslCertificate_DomainName_Installing_Prefix = "lnx";
                                break;
                        }
                    }
                    else if (terzoLivello == null)
                    {
                        sslCertificate_DomainName_Installing_Prefix = "www";
                    }

                    if (sslCertificate_DomainName_Installing_Prefix.Length > 0)
                    {
                        sslCertificate_DomainName_Installing_Prefix += ".";
                    }

                    var sslCertificate_DomainName_Installing_Without_Prefix =
                        terzoLivello?.NomeTerzoLivello ?? dominio.NomeDominio;

                    var domainName_Installing =
                        $"{sslCertificate_DomainName_Installing_Prefix}" +
                        $"{sslCertificate_DomainName_Installing_Without_Prefix}";

                    var _hostingType = new HostingTypeRecognizer().GetSslCertificateInstallServiceHostingType(
                        sslCertificate_DomainName_Installing_Without_Prefix, domainName_Installing, hostingType);

                    sslCertificateInstallServices.Add(new
                    {
                        sslCertificateServicesResult,
                        domainName_Installing,
                        _hostingType,
                        articoliDominio
                    });

                    if (articoliDominio.Staging.GetValueOrDefault())
                    {
                        sslCertificateInstallServices.Add(new
                        {
                            sslCertificateServicesResult,
                            domainName_Installing = $"staging.{sslCertificate_DomainName_Installing_Without_Prefix}",
                            _hostingType = hostingType,
                            articoliDominio
                        });
                    }
                }
            }
    
            return sslCertificateInstallServices;
        }

        private SslCertificateServicesResult Get_SslCertificateServicesResult(string domainName)
        {
            var delivery_ReadModelInterface =
                new Aruba.Interfaces.ReadModel.DELIVERY_ReadModelInterface(UserContext);

            var sslCertificateServicesResult = delivery_ReadModelInterface
                .GetSslCertificateServicesByDomainName(domainName)
                    .Where(s => s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Generated
                        || s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Reactivated
                        || s.SslCertificateServiceStatusID == (int)SslCertificateServiceStatus.Renewed)
                    .OrderByDescending(s => s.ServiceID)
                    .FirstOrDefault();

            if (sslCertificateServicesResult == null)
            {
                this.Result.DomainErrorMessages.Add(domainName, "Certificato non trovato");
                return null;
            }

            if (sslCertificateServicesResult.ExpiresOnUtc < DateTime.UtcNow)
            {
                this.Result.DomainErrorMessages.Add(domainName,
                    $"Certificato scaduto [{sslCertificateServicesResult.ExpiresOnUtc.ToString()}]");

                return null;
            }

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();
            var sslCertificateServices = arubaDeliveryReadDAL.Context.SslCertificateServices
                .Where(s => s.ServiceID == sslCertificateServicesResult.ServiceID)
                .Single();

            if (!(sslCertificateServices.Certificate_Policy?.Equals(
                ConfigurationManager.AppSettings["SslCertificate_CA_Request_Policy"],
                StringComparison.InvariantCultureIgnoreCase)).GetValueOrDefault())
            {
                this.Result.DomainErrorMessages.Add(domainName,
                    $"Policy Certificato diversa [{sslCertificateServices.Certificate_Policy}]");

                return null;
            }

            return sslCertificateServicesResult;
        }

        private ServiceReferences.webservice2.aruba.it.DomainDNSResolve.Record GetDomainDNSRecords(string hostName)
        {
            var record = default(ServiceReferences.webservice2.aruba.it.DomainDNSResolve.Record);
            using (var dnsResolve = new ServiceReferences.ServiceManager().GetDomainDnsResolveService())
            {
                record = dnsResolve.GetDomainDNSRecords(hostName).FirstOrDefault();
                if (record == null)
                {
                    record = dnsResolve.GetDomainDNSRecords($"{hostName}.").FirstOrDefault();
                }
            }
            return record;
        }

        private void Add_InstallServiceErrorsMessages(dynamic sslCertificateInstallService, string message)
        {
            string hostingType = "";
            string domainInstalling = "";
            try { hostingType = sslCertificateInstallService?._hostingType ?? ""; }
            catch(Exception ex) { hostingType = $"error during getting hosting type {ex?.Message}"; }

            try { domainInstalling = sslCertificateInstallService?.domainName_Installing ?? ""; }
            catch (Exception ex) { domainInstalling = $"error during getting domainName_Installing {ex?.Message}"; }


            this.Result.InstallServiceErrorsMessages.Add($"{domainInstalling} ({hostingType})", message);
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