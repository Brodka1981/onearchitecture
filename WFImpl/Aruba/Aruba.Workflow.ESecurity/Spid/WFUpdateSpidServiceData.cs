using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.WFOrder;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFUpdateSpidServiceData : WorkflowBase<UpdateSpidDataRequest, UpdateSpidDataResponse, WFUpdateSpidServiceDataValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public WFUpdateSpidServiceData(MessageBrokerRequest message) : base(message)
        {
            _spidBl = new SPIDBL(
                providerMapper: new ProviderMapper(),
                businessMapper: new BusinessMapper(),
                userContext: UserContext,
                 config: new SpidBusinessConfiguration(
                     conventionImport: ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                     conventionImportRenew: ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                     daysLimit: int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
            );

            this.Steps.Add(new OPCheckAndConvert(_spidBl, Parameter));

            // only to update , no to delete
            this.Steps.Add(new OPUpdateSpidServiceData(_spidBl, new List<UpdateSpidServiceDataRequest>()));

            // only to delete
            this.Steps.Add(new OPDeleteDeliverySpidService(_spidBl, new DeleteSpidServiceRequest()));

            // GET ORDERS to delete
            this.Steps.Add(new OPGetUnpaidOrdersFromDeletedServices(_spidBl, new List<int>()));

            //Delete Unpaid orders
            this.Steps.Add(new OPCancelUnpaidOrder(new CustAreaOderRequest()));


        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPUpdateSpidServiceData)
            {
                var op = operation as OPUpdateSpidServiceData;
                var step = GetStepOperation<OPCheckAndConvert>();

                if (step != null
                    && step.Result != null
                    && step.Result.Success
                    && step.Result.Converted != null
                    && step.Result.Converted.Any()
                )
                {
                    foreach (var item in step.Result.Converted
                                                    .Where(i => i.ServiceId.HasValue
                                                             && i.NewStatusId.HasValue
                                                            && !i.NewStatusId.Equals((int)Business.DTO.Enums.ServiceStatus.Deleted)
                                                          )
                            )
                    {
                        op.Parameter.Add(item);
                    }
                }

            }

            if (operation is OPDeleteDeliverySpidService)
            {
                var op = operation as OPDeleteDeliverySpidService;
                var step = GetStepOperation<OPCheckAndConvert>();

                if (step != null
                    && step.Result != null
                    && step.Result.Success
                    && step.Result.Converted != null
                    && step.Result.Converted.Any()
                )
                {
                    foreach (var item in step.Result.Converted
                                                    .Where(i => i.ServiceId.HasValue
                                                             && i.NewStatusId.HasValue
                                                             && i.NewStatusId.Equals((int)Business.DTO.Enums.ServiceStatus.Deleted)
                                                          )
                            )
                        op.Parameter.ListOfServiceID.Add(item.ServiceId.Value);
                }
            }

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

            if (operation is OPCancelUnpaidOrder)
            {
                var op = operation as OPCancelUnpaidOrder;
                var step = GetStepOperation<OPGetUnpaidOrdersFromDeletedServices>();

                if (step != null
                   && step.Result != null
                   && step.Result.Severity.Equals(SeverityType.NONE)
                   && step.Result.ListElements != null
                   && step.Result.ListElements.Any()
                   )
                    op.Parameter.IDOrders = new List<int>(step.Result
                                                          .ListElements
                                                          .Where(a => a.Success)
                                                          .Select(b => b.ServiceID)
                                                          .Distinct());
            }
        }

        public override UpdateSpidDataResponse GetResult()
        {
            if (Parameter == null)
                return new UpdateSpidDataResponse()
                {
                    IdentityId = "-",
                    ResultCode = -1,
                    ResultMessage = "Parameter is null",
                };

            var sb = new StringBuilder();

            var op1 = GetStepOperation<OPCheckAndConvert>().Result;
            if (op1 == null)
                sb.AppendLine("OPCheckAndConvert: return null");
            if (!op1.Success)
                sb.AppendLine(string.Concat("OPCheckAndConvert error: ", op1.Errors));

            var op2 = GetStepOperation<OPUpdateSpidServiceData>().Result;
            if (op2 == null)
                sb.AppendLine("OPUpdateSpidServiceData: return null");
            else if (op2.Severity >= SeverityType.WARNING)
                sb.AppendLine(string.Concat("OPUpdateSpidServiceData error: ", op2.Message));
            else
            {
                sb.AppendLine("OPUpdateSpidServiceData Services updated:");
                op2.Response
                   .Select(m => string.Format("{0} : Success: {1} - ErrorMessage: {2}", m.ServiceId, m.Success, m.ErrorMessage))
                   .ToList()
                   .ForEach(h => sb.AppendLine(h));
            }

            var op3 = GetStepOperation<OPDeleteDeliverySpidService>().Result;
            if (op3 == null)
                sb.AppendLine("OPDeleteDeliverySpidService: return null");
            else
            {
                sb.AppendLine("OPDeleteDeliverySpidService");
                op3.DeleteDeliveryService
                   .Select(m => string.Format("{0} - Success: {1} - Error: {2}", m.ServiceID, m.Success, m.Exception))
                   .ToList()
                   .ForEach(h => sb.AppendLine(h));
            }

            var op4 = GetStepOperation<OPGetUnpaidOrdersFromDeletedServices>().Result;
            if (op4 == null)
                sb.AppendLine("OPGetUnpaidOrdersFromDeletedServices: return null");
            else if (op4.Severity >= SeverityType.WARNING)
                sb.AppendLine(string.Concat("OPGetUnpaidOrdersFromDeletedServices error: ", op4.Message));
            else
            {
                sb.AppendLine("OPGetUnpaidOrdersFromDeletedServices orders: ");
                op4.ListElements
                   .Select(m => string.Format("{0} : Success: {1} - Orders: {2}", m.ServiceID, m.Success, string.Join(";", m.OrdersToDelete.Distinct())))
                   .ToList()
                   .ForEach(h => sb.AppendLine(h));
            }

            var op5 = GetStepOperation<OPCancelUnpaidOrder>().Result;
            if (op5 == null)
                sb.AppendLine("OPCancelUnpaidOrder: return null");
            else
            {
                sb.AppendLine("OPCancelUnpaidOrder canceled orders: ");
                op5.Select(m => string.Format("{0} : Success: {1} - Error: {2}", m.OrderId, m.Succeeded, m.ErrorMessage))
                          .ToList()
                          .ForEach(h => sb.AppendLine(h));
            }

            return new UpdateSpidDataResponse()
            {
                IdentityId = Parameter.IdentityId,
                ResultCode = sb.Length > default(int) ? 200 : -1,
                ResultMessage = sb.ToString()
            };
        }

    }
}
