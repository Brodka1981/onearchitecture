using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common
{
    public class FiberOrderFactory
    {
        private static readonly string RootCategoryCode = ConfigurationManager.AppSettings["Fiber.CategoryCode"];
        private static readonly string DefaultSalesAreaName = ConfigurationManager.AppSettings["Fiber.SaleAreaName"];
        private static readonly string TableNameLink = ConfigurationManager.AppSettings["Fiber.TableNameLink"];

        private readonly COMM_ReadModelInterface commReadModelInterface;

        public string SalesAreaName { get; private set; }
        public int SalesAreaId { get; private set; }
        public int PrincipalArticleId { get; private set; }
        public int AnagraphicCode { get; private set; }
        public int CustomerId { get; private set; }
        public int? ServiceId { get; private set; }

        private FiberOrderFactory(COMM_ReadModelInterface commReadModelInterface)
        {
            this.commReadModelInterface = commReadModelInterface;
        }

        public static FiberOrderFactory ForService(int? serviceId, COMM_ReadModelInterface commReadModelInterface)
        {
            return new FiberOrderFactory(commReadModelInterface)
            {
                ServiceId = serviceId,
                PrincipalArticleId = commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(RootCategoryCode).Value
            };
        }

        public static FiberOrderFactory Create(COMM_ReadModelInterface commReadModelInterface) => ForService(null, commReadModelInterface);

        public FiberOrderFactory SetSalesArea(ReadModel.Enums.FiberServiceOrderCustomerType? orderCustomerType, TECHNO_COMM_ReadModelInterface readModelInterface)
        {
            string newAreaName;
            switch (orderCustomerType)
            {
                case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                    newAreaName = ConfigurationManager.AppSettings["Fiber.SaleAreaName.PianetaFibra"];
                    break;

                default:
                    newAreaName = DefaultSalesAreaName;
                    break;
            }

            if (newAreaName != SalesAreaName)
            {
                SalesAreaName = newAreaName;
                SalesAreaId = readModelInterface.GetSalesAreaIdByName(newAreaName);
            }

            return this;
        }

        public FiberOrderFactory SetCustomer(int customerId, ReadModel.CustomerInfoContactData customerInfo)
        {
            CustomerId = customerId;
            AnagraphicCode = int.Parse(customerInfo.AnagraphicCode);

            return this;
        }

        public FiberOrderFactory SetCustomer(int customerId, TECHNO_CUST_ReadModelInterface readModelInterface)
        {
            ReadModel.CustomerInfoContactData anagraphicData = readModelInterface.GetAnagraficaDetails(customerId);
            if (anagraphicData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CUSTOMER_NOT_FOUND.AddPar(customerId));
            }

            return SetCustomer(customerId, anagraphicData);
        }

        public DTO.ArubaOrder CreateOrderDto(DateTime orderDate, string ipAddress, string vatRateCode = null)
        {
            return new DTO.ArubaOrder
            {
                ArticleID = PrincipalArticleId,
                CustomerID = CustomerId,
                IpAddress = ipAddress,
                RivAna = 230,
                OrderDate = orderDate,
                PaymentType = "101",
                VatRateCode = !string.IsNullOrWhiteSpace(vatRateCode) ? vatRateCode : null
            };
        }

        public DTO.ArubaOrderItem CreateOrderItemDto(int orderId, string productCode, decimal price, int duration, int quantity, bool isRenew, int? serviceId = null)
        {
            int? articleId = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(productCode);
            if (!articleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ARTICLEID_MAPPING_NOT_FOUND.AddPar(productCode));
            }

            return CreateOrderItemDto(orderId, articleId.Value, price, duration, quantity, isRenew, serviceId);
        }

        public DTO.ArubaOrderItem CreateOrderItemDto(int orderId, int articleId, decimal price, int duration, int quantity, bool isRenew, int? serviceId = null)
        {
            return new DTO.ArubaOrderItem
            {
                OrderID = orderId,
                AnagFatID = CustomerId,
                ArticleID = articleId,
                Price = price,
                Duration = duration,
                FuturePrice = null,
                LinkID = serviceId ?? ServiceId,
                SaleAreaID = SalesAreaId,
                TableNameLink = TableNameLink,
                AnagraphicCode = AnagraphicCode,
                Quantity = quantity,
                DismissFlag = false,
                EvadedFlag = false,
                Renew = isRenew ? 1 : 0,
                InvoiceClosedFlag = false,
                ModifyType = 0,
                SaleTypeID = isRenew ? 4 : 2,
                LooseCreditFlag = false,
                PaymentTypeId = (int)DTO.Enums.ArubaPaymentTypes.MandatoDiPagamento
            };
        }

        public DTO.ArubaOrderItem CreateOrderItemDto(int orderId, int serviceId, string productCode, decimal price, int duration, int quantity, bool isRenew)
            => CreateOrderItemDto(orderId, productCode, price, duration, quantity, isRenew, serviceId);

        public DTO.ArubaOrderItem CreateOrderItemDto(int orderId, int serviceId, int articleId, decimal price, int duration, int quantity, bool isRenew)
            => CreateOrderItemDto(orderId, articleId, price, duration, quantity, isRenew, serviceId);

        public int InsertOrder(DTO.ArubaOrder order, TECHNO_COMM_ModelInterface technoCommModelInterface)
        {
            DTO.TransationResult result;
            try
            {
                result = technoCommModelInterface.InsertOrder(order);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar("see SystemException"), ex);
            }

            if (result.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar($"{result.ReturnValue} - {result.DescErrore}"));
            }

            return result.ReturnValue;
        }

        public int InsertOrderItem(DTO.ArubaOrderItem orderItem, TECHNO_COMM_ModelInterface technoCommModelInterface)
        {
            DTO.TransationResult result;
            try
            {
                result = technoCommModelInterface.InsertItem(orderItem);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar("see SystemException"), ex);
            }

            if (result.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar($"{result.ReturnValue} - {result.DescErrore}"));
            }

            return result.ReturnValue;
        }
    }
}