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

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSendMyDatacenterPasswords : OperationBase<DTO.MyDatacenterSendActivationNotificationParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterSendActivationNotificationParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly string MultiOrderID;

        public OPSendMyDatacenterPasswords(DTO.MyDatacenterSendActivationNotificationParameters parameter) : base(parameter)
        {
            //i define private readonly strings just to let clear what parameters should be used for this step operation:
            MultiOrderID = parameter.MultiOrderID;
        }

        public override void Run()
        {
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext); //needed to retrieve order data and server data
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer email
            List<NTF.Parameter> parameters = new List<NTF.Parameter>();
            List<NTF.Recipient> recipients = new List<NTF.Recipient>();
            string serviceNamePlesk = " ∟ PLESK Control Panel";
            string genericGuideLink = "https://kb.cloud.it/bare-metal-vps/bare-metal.aspx";
            Result = false;

            parameters.Add(new NTF.Parameter("MULTIORDERID", MultiOrderID));
            var services = technoServReadModelInterface.GetMyDatacenterMultiOrderDataForNotification(MultiOrderID);

            //filtering for modules that have passwords:
            //ADD NEW SERVICES TYPES HERE
            var servicesWithPasswords = new[] {
                ReadModel.Enums.MyDatacenterModuleType.Server,
                ReadModel.Enums.MyDatacenterModuleType.Firewall
            };

            services = services.Where(x => servicesWithPasswords.Contains(x.ServiceType)).ToList();

            if (services.Count > 0)
            {
                int loginID = services.First().LoginID;
                var servicePasswordInfo = new List<object>();
                string nomeCognomeOragioneSociale = "";
                string login = technoCustReadModelInterface.GetLoginByLoginId(loginID)?.Login;

                parameters.Add(new NTF.Parameter("P:LOGIN", login));


                var customerInfo = technoCustReadModelInterface.GetAnagraficaByLoginId(loginID);
                if (customerInfo != null)
                {
                    //dati cliente
                    if (customerInfo.FirstName != "" ) { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                    else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }

                    //change generic link guide when not italian
                    if (customerInfo.CommLanguage != null && customerInfo.CommLanguage.ToLower() == "en")
                    {
                        genericGuideLink = "https://kb.arubacloud.com/en/bare-metal-vps/bare-metal.aspx";
                    }

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID.AddPar(loginID));
                }

                parameters.Add(new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale));

                foreach (var service in services)
                {
                    bool orderHavePlesk = false;
                    string servicePassword = "";
                    string pleskPassword = "";
                    int isServerPassword = 0; //used to display default message if password is the same as server password.

                    if (service.ServiceType == ReadModel.Enums.MyDatacenterModuleType.Server)
                    {
                        //Getting ServerDetails, checking for Plesk License:
                        //var serverDetails = technoServReadModelInterface.GetDedicatedServerDetails(service.ServiceID);

                        //retrieving password for service:
                        var technoOperReadModelInterface = new TECHNO_OPER_ReadModelInterface(UserContext);
                        servicePassword = technoOperReadModelInterface.GetServicePasswordAruba(service.ServiceID, ReadModel.Enums.CerberoServiceType.DedicatedServer);

                        if (service.HasPleskLicense)
                        {
                            orderHavePlesk = service.HasPleskLicense;
                            pleskPassword = "";
                            isServerPassword = 1;
                        }
                    }
                    else if (service.ServiceType == ReadModel.Enums.MyDatacenterModuleType.Firewall)
                    {
                        //Getting ServerDetails, checking for Plesk License:
                        //var firewallDetails = technoServReadModelInterface.GetDedicatedServerFirewallDetails(service.ServiceID);

                        //retrieving password for service:
                         var technoOperReadModelInterface = new TECHNO_OPER_ReadModelInterface(UserContext);
                        servicePassword = technoOperReadModelInterface.GetServicePasswordAruba(service.ServiceID, ReadModel.Enums.CerberoServiceType.DedicatedServerFirewall);
                    }


                    //main service: ha sempre password
                    servicePasswordInfo.Add(new
                    {
                        NUMSERVIZIO = service.NumberService.ToString(),
                        DESCRIZIONESERVIZIO = service.ServiceDescription,
                        PASSWORDSERVIZIO = string.IsNullOrEmpty(servicePassword) ? "-" : servicePassword,
                        GUIDASERVIZIO = genericGuideLink,
                        ISSERVERPASSWORD = 0
                    });

                    //sub-service: può avere password come server:
                    if (orderHavePlesk)
                    {
                        servicePasswordInfo.Add(new
                        {
                            NUMSERVIZIO = "",
                            DESCRIZIONESERVIZIO = serviceNamePlesk,
                            PASSWORDSERVIZIO = pleskPassword,
                            GUIDASERVIZIO = genericGuideLink,
                            ISSERVERPASSWORD = isServerPassword
                        });
                    }


                }

                if (servicePasswordInfo.Count > 0)
                {
                    parameters.Add(new NTF.Parameter("SERVIZI", servicePasswordInfo));
                }


                //Setting up recipients
                
                if (customerInfo != null)
                {
                    recipients.Add(new NTF.Recipient(customerInfo.Email, NTF.AddressTypes.Mail));
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID.AddPar(loginID));
                }

                //invio effettivo della mail:
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.PasswordMultiordineMYDC,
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
