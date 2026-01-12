using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPRaiseInsertOrderBillingEvent : OperationBase<OrderBillingEvent, bool, NullWorkflowOperationValidator<OrderBillingEvent>>
    {     
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRaiseInsertOrderBillingEvent(OrderBillingEvent parameter) : base(parameter) { }

        public override void Run()
        {
            
            try
            {
                var comm_ReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                
                var orderDetail = comm_ReadModelInterface.GetOrderDetail(Parameter.OrderCode);
                var billingData = cust_ReadModelInterface.GetOrderSubjectIdentity(Parameter.OrderCode, (int)ReadModel.Enums.CustomerIdentityType.BillingData);
                             
                var billingInfo = new Aruba.Business.Billing.DTO.BillingCustomerData() //TODO Get From Interface
                {
                    CountryCode = billingData.CountryCode,
                    FiscalCode = billingData.FiscalCode,
                    VatNumber = billingData.VatNumber1,
                    CompanyPaymentConditionCode = orderDetail.CompanyPaymentConditionCode,
                    LastName = billingData.LastName,
                    FirstName = billingData.FirstName,
                    MobileNumber = billingData.MobilePhoneNumber.ToString(),
                    ProvinceCode = billingData.ProvinceCode,
                    BusinessName = billingData.BusinessName,
                    PhoneNumber = billingData.PhoneNumber.ToString(),
                    StreetAddress = billingData.StreetAddress,
                    StreetNumber = billingData.StreetNumber,
                    Email = billingData.Email,
                    FaxNumber = billingData.FaxNumber.ToString()
                };

                var billingOrder = new Aruba.Business.Billing.DTO.Order
                {
                    BillingInfo = billingInfo,
                    CompanyCode = orderDetail.CompanyCode,
                    CustomerCode = orderDetail.CustomerCode,
                    ProcessedOnUtc = orderDetail.ProcessedOnUtc,
                    OrderCode = orderDetail.OrderCode,
                    CompanyPaymentConditionCode = orderDetail.CompanyPaymentConditionCode,
                    InsertedOnUtc = orderDetail.InsertedOnUtc,
                    Description = orderDetail.Description,
                    OrderElements = new List<Business.Billing.DTO.OrderElement>()
                };

                foreach (var orderElement in orderDetail.OrderElements)
                {
                    Business.Billing.Enums.PeriodType periodType = Business.Billing.Enums.PeriodType.CalendarMonth;
                    switch (orderElement.PeriodType)
                    {
                        case Aruba.Business.ReadModel.Enums.PeriodType.CalendarYearly:
                            periodType = Business.Billing.Enums.PeriodType.CalendarYearly;
                            break;
                        case Aruba.Business.ReadModel.Enums.PeriodType.CalendarMonth:
                            periodType = Business.Billing.Enums.PeriodType.CalendarMonth;
                            break;
                        default:
                            throw new NotImplementedException();
                    }

                    

                    var billingOrderElement = new Business.Billing.DTO.OrderElement() 
                    {
                        PeriodType = periodType,
                        Periods = orderElement.Periods,
                        Prices = orderElement.Prices.Select(x => new Business.Billing.DTO.OrderElementPrice()
                        {
                            PriceWithVat = x.PriceWithVat,
                            PriceBeforeVat = x.PriceBeforeVat,
                            VatRate = x.VatRate,
                            ProductCode = comm_ReadModelInterface.GetBillingProductCode(orderElement.ProductCode, orderDetail.CompanyCode, x.PricingTypeID.Value)
                        }).ToList(),
                        ElementNumber = orderElement.ElementNumber,
                        Quantity = orderElement.Quantity
                    };




                    billingOrder.OrderElements.Add(billingOrderElement);

                }
                
                var eventData = billingOrder;
                var evt = new EventBase() { EventName = "evt.OrderProcessable", CompanyCode = orderDetail.CompanyCode, BrandCode = orderDetail.BrandCode, UserName = orderDetail.Username, EventData = eventData };
                var eventInfo = SendEventAsync(evt);
               

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesBilling.ERR_BILLING_RAISE_INSERT_ORDER)
                {
                    SystemException = e
                };
            }
            
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
