using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Interfaces.Model;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFRegisterCustomer : WFCustomerBase<RegisterCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFRegisterCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPCreateCustomer(operationPar));

            return steps;
        }

        public override ReadModel.CustomerInfo GetResult()
        {
            var result = GetStepOperation<OPCreateCustomer>().Result;
            return result.CustomerInfo;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            base.InsertContractSignatures();
            //base.SendMailGDPR();
            if (!Parameter.SkipNotification.GetValueOrDefault(false))
            {
                sendMail();
            }
        }


        private void sendMail()
        {
            var result = GetStepOperation<OPCreateCustomer>().Result;
            int customerIdInt = 0;
            int.TryParse(result.CustomerInfo.CustomerCode, out customerIdInt);
            NTF.ServiceTypes serviceType;

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(Parameter.ContactData.Email,NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>() {
                new NTF.Parameter("LOGIN",result.CustomerInfo.Usernames[0].ToString()),
                new NTF.Parameter("ANNOCOPYRIGHT",DateTime.Now.Year.ToString()),
            };

            switch ((ProvenienceType?)Parameter.ProvenienceType)
            {
                case ProvenienceType.Connectivity:
                    serviceType = NTF.ServiceTypes.Fibra;
                    parameters.Add(new NTF.Parameter("COGNOME", result.CustomerInfo.ContactData.LastName));
                    parameters.Add(new NTF.Parameter("NOME", result.CustomerInfo.ContactData.FirstName));
                    break;

                default:
                    serviceType = NTF.ServiceTypes.ACCOUNT;
                    break;
            }

            NTF.NotificationsCaller.SendNotification(
                serviceType: serviceType,
                notificationType: NTF.NotificationTypes.CustomerRegistration,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: Parameter.CommLanguage,
                additionalInfo: new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = customerIdInt
                }
            );
        }

        public override int GetCustomerIdLoginTechnorail()
        {
            var result = GetStepOperation<OPCreateCustomer>().Result;
            return result.IdLogin;
        }

        public override int GetCustomerIdAnagraficaTechnorail()
        {
            var result = GetStepOperation<OPCreateCustomer>().Result;
            return Convert.ToInt32(Result.CustomerCode);
        }
    }


}
