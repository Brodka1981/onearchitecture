using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPSaveOrderCommercialContractCloud : OperationBase<DTO.CommercialContractOrdersToProcess, DTO.CommercialContractOrderFinalize, NullWorkflowOperationValidator<DTO.CommercialContractOrdersToProcess>>
    {
        private readonly CommercialContractHelpers commercialContractHelpers = new CommercialContractHelpers();
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderCommercialContractCloud(DTO.CommercialContractOrdersToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
          
                Result = new DTO.CommercialContractOrderFinalize();
                Result.AssignedServices = new List<CommercialContractAssignedService>();
                Result.OrderItems = new List<CommercialContractOrderItem>();
                Result.OrderPayments = new List<CommercialContractOrderPayment>();
                Result.ContractCode = Parameter.ContractCode;
                Result.VersionId = Parameter.VersionId;
                Result.Duration = Parameter.Duration;

                var custReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                int contractId = technorailReadModelInterface.GetCommercialContractId(Result.ContractCode).Value;
                var contractVersion = technorailReadModelInterface.GetCommercialContract(contractId, Result.VersionId);
                
                string IpAddressHost = !string.IsNullOrEmpty(ClientIP) ? ClientIP : "0.0.0.0";

                var contractCurrentVersion = technorailReadModelInterface.GetCommercialContract(Parameter.ContractId, Parameter.VersionId);
                ReadModel.CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contractCurrentVersion);

                foreach (var order in Parameter.Orders.Where(o => o.Articles.Any()))
                {
                    ReadModel.CustomerInfoContactData anagraphicInfo = custReadModelInterface.GetAnagraficaDetails(Parameter.CustomerId);
                    //Call Service to insert Cloud Order
                    var result = SaveCommercialContractCloudComputingOrder(anagraphicInfo, Parameter.Login, order.PaymentTypeId, IpAddressHost, Parameter.VatRateCode, order);

                    order.OrderInserted = result.OrderId;

                    if (result.Success)
                    {
                        //Get all items inserted
                        Result.OrderItems.AddRange(result.OrderItemsInserted.Select(oi => new CommercialContractOrderItem() {
                            CommContractsServicesItemsID = oi.CommContractsServicesItemsID,
                            IdItem = oi.IdItem,
                            OrderId = result.OrderId
                        }));

                        AddResult(Result, result, order, contractVersion.IsFlexible, ordersDuration);
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CLOUD_INSERT_ORDER.AddPar(result.ResultCode, result.ResultMessage));
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SAVEORDER_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private DateTime? GetExpirationDate(DTO.CommercialContractServiceOrder order, ReadModel.CommercialContractSaveCloudComputingCommercialOrder_Result result, bool isFlexible, ReadModel.CommercialContractCalendarSpan ordersDuration)
        {
            DateTime? expirationDate = null;
            if (order.ServicesAssigned.Count() > 0)
            {
                //Renew or Upgrade
                if (!order.ServicesAssigned[0].ExpirationDate.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CLOUD_ASSIGNEDSERVICE_EXPIRATIONDATE_NULL.AddPar(result.CloudServiceId));
                }

                expirationDate = order.ServicesAssigned[0].ExpirationDate;

                if (order.OrderType == DTO.Enums.CommContractsOrderType.Renew)
                {
                    if (ordersDuration.Days > 0)
                    {
                        if (ordersDuration.Months > 0) expirationDate = expirationDate.Value.AddMonths(ordersDuration.Months);
                        expirationDate = expirationDate.Value.AddDays(ordersDuration.Days);
                    }
                    else
                    {
                        /*if (isFlexible)
                        {
                            expirationDate = expirationDate.Value.AddDays((Parameter.Duration * 30));
                        }
                        else
                        {*/
                            expirationDate = expirationDate.Value.AddMonths(Parameter.Duration);
                        //}
                    }
                }
            }
            else
            {
                //FirstPurchase
                expirationDate = DateTime.Now;
                /*if (isFlexible)
                {
                    expirationDate = expirationDate.Value.AddDays((Parameter.Duration * 30));
                }
                else
                {*/
                    expirationDate = expirationDate.Value.AddMonths(Parameter.Duration);
                //}
               
            }

            return expirationDate;
        }

        private void AddResult(CommercialContractOrderFinalize resultCollection, ReadModel.CommercialContractSaveCloudComputingCommercialOrder_Result result, CommercialContractServiceOrder order,bool isFlexible, ReadModel.CommercialContractCalendarSpan ordersDuration)
        {
            CommercialContractAssignedService assignedService = resultCollection.AssignedServices.SingleOrDefault(service => service.CommContractServiceId == order.CommContractServiceId);

            if (assignedService == null)
            {
                resultCollection.AssignedServices.Add(new CommercialContractAssignedService
                {
                    CommContractServiceId = order.CommContractServiceId,
                    ServiceType = order.ServiceType,
                    ServiceDescription = order.ServiceDescription,
                    ServiceId = result.CloudServiceId,
                    ExpirationDate = GetExpirationDate(order, result, isFlexible, ordersDuration),
                    StatusId = 1,
                    OrdersInserted = new List<int> { result.OrderId }
                });
            }
            else
            {
                assignedService.OrdersInserted.Add(result.OrderId);
            }

            resultCollection.OrderPayments.Add(new CommercialContractOrderPayment
            {
                OrderId = result.OrderId,
                PaymentTypeId = order.PaymentTypeId,
                IsAnticipated = order.PaymentIsAnticipated,
                TotalPrice = order.Articles.Sum(article => article.Price)
            });
        }

        private ReadModel.CommercialContractSaveCloudComputingCommercialOrder_Result SaveCommercialContractCloudComputingOrder(ReadModel.CustomerInfoContactData anagraphicInfo, string login, int? paymentTypeId, string ipAddress, string vatRateCode, CommercialContractServiceOrder order)
        {
            var serviceManager = new ServiceReferences.ServiceManager();
            var cloudComputingService = serviceManager.GetCloudComputingService();

            Owner Owner = new Owner();
            if (anagraphicInfo != null && anagraphicInfo.AnagraphicCode != null)
            {
                Owner.Nome = anagraphicInfo.FirstName;
                Owner.Cognome = anagraphicInfo.LastName;
                Owner.Cap = anagraphicInfo.ZipCode;
                Owner.Cellulare = anagraphicInfo.MobilePhoneNumber != null ? anagraphicInfo.MobilePhoneNumber.ToString() : null;
                Owner.CodiceFiscale = anagraphicInfo.FiscalCode;
                Owner.Comune = anagraphicInfo.City;
                Owner.Email = anagraphicInfo.Email;
                Owner.Fax = anagraphicInfo.FaxNumber != null ? anagraphicInfo.FaxNumber.ToString() : null;
                Owner.Indirizzo = anagraphicInfo.StreetAddress;
                Owner.Nazione = anagraphicInfo.CountryCode;
                Owner.PartitaIVA = anagraphicInfo.VatNumber1;
                Owner.Provincia = anagraphicInfo.Province;
                Owner.RagioneSociale = anagraphicInfo.LastName;
                Owner.Sex = anagraphicInfo.Gender.ToString();
                Owner.Telefono = anagraphicInfo.PhoneNumber != null ? anagraphicInfo.PhoneNumber.ToString() : null;
            }

            var cloudComputingOrder = new CloudComputingCommercialOrder()
            {
                CompanyID = UserContext.CompanyID,
                DettagliIntestatario = Owner,
                IDArticolo = order.ServiceArticleID,
                IDTipoPagamento = paymentTypeId,
                IPAddress = ipAddress,
                Login = login,
                AliquotaIVA = vatRateCode,
                Items = order.Articles.Select(a => new CommercialItem()
                {
                    CommContractsServicesItemsID = a.ServicesItemsId,
                    Costo = a.Price,
                    Durata = a.Duration,
                    IDArticolo = a.ArticleID,
                    IDTipoVendita = a.SalesTypeId,
                    Quantita = a.Quantity * order.ServiceQuantity,
                    Rinnovo = a.IsRenew ? 1 : 0,
                    Descrizione = a.ItemDescription
                }).ToArray()
            };

            var result = cloudComputingService.SaveCommercialOrder(cloudComputingOrder);

            var res = new ReadModel.CommercialContractSaveCloudComputingCommercialOrder_Result();
            res.Success = result.Success;
            res.ResultMessage = result.ResultMessage;
            res.ResultCode = result.ResultCode;

            if (res.Success)
            {
                res.OrderId = result.Value.OrderId;
                res.CloudServiceId = result.Value.CloudServiceId;
                res.OrderItemsInserted = result.Value.ContractsServicesItems.Select(csi => new ReadModel.CommercialContractOrderItemInfo()
                {
                    CommContractsServicesItemsID = csi.CommContractsServicesItemsID,
                    IdItem = csi.IDItem
                }).ToList();
            }

            return res;
        }

        public override void Reverse()
        {
            if (Result.AssignedServices != null)
            {
                var tecnorailInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                foreach (var orderId in Result.AssignedServices.SelectMany(s => s.OrdersInserted).Where(o => o > 0))
                {
                    tecnorailInterface.CancelOrderOperator(orderId);
                }
            }
        }
    }
}
