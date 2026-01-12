using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSendMyDatacenterMultiOrderActivation : OperationBase<DTO.MyDatacenterSendActivationNotificationParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterSendActivationNotificationParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly string MultiOrderID;
        private readonly int customerId;

        public OPSendMyDatacenterMultiOrderActivation(DTO.MyDatacenterSendActivationNotificationParameters parameter) : base(parameter)
        {
            //i define private readonly strings just to let clear what parameters should be used for this step operation:
            MultiOrderID = parameter.MultiOrderID;
        }
 

        public override void Run()
        {
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext); //needed to retrieve order data and server data
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer email
            //List<NTF.Parameter> parameters = new List<NTF.Parameter>();
            List<NTF.Recipient> recipients = new List<NTF.Recipient>();
            string serviceNamePlesk = " ∟ PLESK Control Panel";
            Result = false;
            string nomeCognomeOragioneSociale = "";

            var services = technoServReadModelInterface.GetMyDatacenterMultiOrderDataForNotification(MultiOrderID);

            if (services.Count > 0)
            {
                int loginID = services.First().LoginID;
                string cloudDcsUsername = services.First().CloudDcsUsername.ToUpper();

                string login = technoCustReadModelInterface.GetLoginByLoginId(loginID)?.Login;

                var serviceParameters = new List<object>();

                //Setting up recipients
                var customerInfo = technoCustReadModelInterface.GetAnagraficaByLoginId(loginID);
                if (customerInfo != null)
                {
                    recipients.Add(new NTF.Recipient(customerInfo.Email, NTF.AddressTypes.Mail));
                    //dati cliente
                    if (customerInfo.FirstName != "") { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                    else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID.AddPar(loginID));
                }

                int hasSmartStorage = (services.Where(x => x.ServiceType == ReadModel.Enums.MyDatacenterModuleType.BoxStorage).Any()) ? 1 : 0;
               
                var proxmoxFound = services.Sum(x => Convert.ToInt32(x.IsProxmox));
                var serverProxmoxList = services.Where(x => x.ServiceType == ReadModel.Enums.MyDatacenterModuleType.Server && x.IsProxmox).ToList();
                var virtualizationLink = serverProxmoxList.Count > 0 ? $"https://{serverProxmoxList.FirstOrDefault().NetworkAddress}:8006" : "-";

                var bundleCode = services.FirstOrDefault().BundleCode;

                var parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("MULTIORDERID", MultiOrderID),
                    new NTF.Parameter("CLOUDUSERNAME", cloudDcsUsername),
                    new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale),
                    new NTF.Parameter("P:LOGIN", login),
                    new NTF.Parameter("HAS_SMARTSTORAGE",hasSmartStorage),

                    //NEW FIELDS MCI - 2025-10-06
                    new NTF.Parameter("BUNDLE", string.IsNullOrWhiteSpace(bundleCode) ? "-" : bundleCode),
                    new NTF.Parameter("PROXMOXFOUND", proxmoxFound > 0 ? "TRUE" : "FALSE"),
                    new NTF.Parameter("VIRTUALIZATIONLINK", proxmoxFound > 0 ? virtualizationLink : "-")
                };

                //estrapolazione dati ordine:
                foreach (var service in services)
                {
                    bool orderHavePlesk = false;
                    string userNamePlesk = "";
                    string serviceAccessPlesk = "";
                    string userNameServizio = service.UserName;
                    string accessoServizio = string.IsNullOrEmpty(service.NetworkAddress) ? "-" : service.NetworkAddress;
                    string network = string.IsNullOrEmpty(service.IPClass) ? "-" : service.IPClass;
                    string idrac = string.IsNullOrEmpty(service.IDRAC) ? "-" : service.IDRAC;

                    if (service.ServiceType == ReadModel.Enums.MyDatacenterModuleType.Server)
                    {
                        //Getting ServerDetails, checking for Plesk License:
                        if (service.HasPleskLicense)
                        {
                            orderHavePlesk = service.HasPleskLicense;
                            userNamePlesk = service.UserName;
                            serviceAccessPlesk = $"https://{service.NetworkAddress}:8443";

                        }
                    }

                    if (service.IsVDS)
                    {
                        userNameServizio = "Administrator (Windows) or root (Linux)"; //TODO: Inserire la stringa corretta
                    }

                    //SWPMC-11353: do not show IP address if it's a MCI Bundle, except for firewall
                    if (service.BundleCode == "MCI" && !(service.ServiceType == ReadModel.Enums.MyDatacenterModuleType.Firewall))
                    {
                        accessoServizio = "-";
                        network = "-";
                        idrac = "-";
                    }

                    serviceParameters.Add(new
                    {
                        NUMSERVIZIO = service.NumberService.ToString(),
                        DESCRIZIONESERVIZIO = service.ServiceDescription,
                        USERNAMESERVIZIO = string.IsNullOrEmpty(userNameServizio) ? "-" : service.UserName, 
                        ACCESSOSERVIZIO = accessoServizio,
                        NETWORK = network,
                        TIPOSERVIZIO = service.ServiceType.ToString().ToUpper(),
                        IDRAC = idrac
                    });

                    if (orderHavePlesk)
                    {
                        serviceParameters.Add(new
                        {
                            NUMSERVIZIO = "",
                            DESCRIZIONESERVIZIO = serviceNamePlesk,
                            USERNAMESERVIZIO = userNamePlesk,
                            ACCESSOSERVIZIO = serviceAccessPlesk,
                            TIPOSERVIZIO = "PLESK_LICENSE",
                            NETWORK = "-",
                            IDRAC = "-"
                        });
                    }
                }

                if(serviceParameters.Count > 0)
                {
                    parameters.Add(new NTF.Parameter("SERVIZI", serviceParameters));
                }



                //invio effettivo della mail:
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.AttivazioneMultiordineMYDC,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: customerInfo.CommLanguage
                );

                Result = true;
            }
        }

        public override void Reverse()
        {
        }

    }
}
