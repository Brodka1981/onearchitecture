using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.WFValidators;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFDeleteSpidService : WorkflowBase<DeleteSpidServiceRequest, DeleteSpidServiceResponse, WFDeleteSpidServiceValidator>
    {
        private readonly ISpidProvisioningProvider _spidProvider;
        private readonly ISpidBusinessLayer _spidBl;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFDeleteSpidService(MessageBrokerRequest message) : base(message)
        {
            var _providerMapper = new ProviderMapper();
            var _businessMapper = new BusinessMapper();

            _spidProvider = new ExentricaSpidProvider(
                                        _providerMapper,
                                        _businessMapper,
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]);

            _spidBl = new SPIDBL(
                 providerMapper: new ProviderMapper(),
                 businessMapper: new BusinessMapper(),
                 userContext: UserContext,
                 config: new SpidBusinessConfiguration(
                     conventionImport: ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                     conventionImportRenew: ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                     daysLimit: int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
             );

            this.Steps.Add(new OPDeleteSpidService(_spidBl, _spidProvider, Parameter));

            this.Steps.Add(new OPDeleteDeliverySpidService(_spidBl, Parameter));

            this.Steps.Add(new OPChangeSPIDIdentificationType(_spidBl, new ChangeSPIDIdentificationTypeRequest()
            {
                ListOfServiceID = Parameter.ListOfServiceID,
                NewIdentificationTypeId = (int)AidpRecognitionType.TsCns
            }));

            this.Steps.Add(new OPGetUnpaidOrdersFromDeletedServices(
                _spidBl,
                new List<int>()
            ));

            //Delete Unpaid orders
            this.Steps.Add(new WFOrder.OPCancelUnpaidOrder(new CustAreaOderRequest()));

        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPGetUnpaidOrdersFromDeletedServices)
            {
                var deleteDeliveryOperation = GetStepOperation<OPDeleteDeliverySpidService>();
                if (deleteDeliveryOperation != null
                    && deleteDeliveryOperation.Result != null
                    && deleteDeliveryOperation.Result.DeleteDeliveryService.Any()
                    )
                {
                    var op = operation as OPGetUnpaidOrdersFromDeletedServices;
                    op.Parameter.AddRange(
                            deleteDeliveryOperation.Result.DeleteDeliveryService
                                                          .Where(a => a.Success)
                                                          .Select(b => b.ServiceID)
                                                          .Distinct()
                                            );
                }
            }

            if (operation is WFOrder.OPCancelUnpaidOrder)
            {
                var deleteDeliveryOperation = GetStepOperation<OPGetUnpaidOrdersFromDeletedServices>();
                if (deleteDeliveryOperation != null
                    && deleteDeliveryOperation.Result != null
                    && deleteDeliveryOperation.Result.ListElements.Any(a => a.Success)
                    )
                {
                    var op = operation as WFOrder.OPCancelUnpaidOrder;
                    op.Parameter.IDOrders = new List<int>(
                            deleteDeliveryOperation.Result.ListElements
                                                          .Where(b => b.Success)
                                                          .SelectMany(c => c.OrdersToDelete)
                                                          .Distinct()
                                                         );
                }
            }
        }

        public override DeleteSpidServiceResponse GetResult()
        {
            return new DeleteSpidServiceResponse()
            {
                ExentricaServiceReport = GetStepOperation<OPDeleteSpidService>().Result,
                ServiceReport = GetStepOperation<OPDeleteDeliverySpidService>().Result,
                IdentificationTypeResponse = GetStepOperation<OPChangeSPIDIdentificationType>().Result,
                OrdersToDelete = GetStepOperation<OPGetUnpaidOrdersFromDeletedServices>().Result?.ListElements
                                                          .SelectMany(c => c.OrdersToDelete)
                                                          .Distinct()
                                                          .ToList(),
                DeleteOrderReport = GetStepOperation<WFOrder.OPCancelUnpaidOrder>().Result,
            };
        }

        public override void ExecuteNextWorkflowAsync()
        {
            _spidProvider.Dispose();
        }
    }
}
