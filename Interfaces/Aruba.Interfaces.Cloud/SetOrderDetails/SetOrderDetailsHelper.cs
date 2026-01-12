using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.WebApi.Client;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Cloud.SetOrderDetails
{
    public static class SetOrderDetailsHelper
    {
        private class OrderDetails
        {
            public int IdOrder { get; }
            public string NoteFatturazione { get; set; }
            public Detail[] Details { get; }

            public OrderDetails(int idOrder, string note,
                IEnumerable<ServiceReferences.WsAdminService.BillingReportItem> items)
            {
                IdOrder = idOrder;
                NoteFatturazione = note;
                Details = items.Select(i => new Detail(i)).ToArray();
            }
        }

        private class Detail
        {
            public DateTime Date { get; set; }
            public string Resource { get; set; }
            public string DataCenter { get; set; }
            public decimal Consumption { get; set; }
            public decimal UnitPrice { get; set; }

            public Detail(ServiceReferences.WsAdminService.BillingReportItem item)
            {
                Date = DateTime.ParseExact(item.BillingDay.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
                Resource = item.ProductName;
                DataCenter = item.DataCenterName;
                Consumption = item.BillingPrice.GetValueOrDefault();
                UnitPrice = item.UnitPrice;
            }
        }

        private class Response
        {
            public const int RESPONSE_OK = 0;

            public int Code { get; set; }
            public string Message { get; set; }
        }

        public static RM.SetOrderDetailsResponse SetOrderDetails(DTO.SetOrderDetailsRequest req, decimal amountTollerance)
        {
            var setOrderDetailsResponse = new RM.SetOrderDetailsResponse();

            using (var wsAdmin = new ServiceManager().GetWsAdminService())
            {
                var cloudUser = wsAdmin.GetUserById(req.UserID);
                if (!cloudUser.Success)
                {
                    throw new WsException(cloudUser.ResultCode, cloudUser.ResultMessage);
                }

                var billingReportRequest = new ServiceReferences.WsAdminService.GetBillingReportRequest
                {
                    UserID = req.UserID,
                    ReturnUnitPrice = true,
                    DateRange = new ServiceReferences.WsAdminService.DateRange
                    {
                        Begin = req.BeginPeriod,
                        End = req.EndPeriod
                    }
                };
                var billingReportResult = wsAdmin.GetBillingReport(billingReportRequest);
                if (!billingReportResult.Success)
                {
                    throw new WsException(billingReportResult.ResultCode, billingReportResult.ResultMessage);
                }

                var billingReportsSum = billingReportResult.Value.Items.Sum(br => br.BillingPrice);
                setOrderDetailsResponse.BillingReportsTotal = billingReportsSum.GetValueOrDefault();

                if (req.ExpectedAmount.HasValue && 
                        Math.Abs(req.ExpectedAmount.GetValueOrDefault() - billingReportsSum.GetValueOrDefault()) >= amountTollerance)
                {
                    throw new WorkflowOperationException(
                        MessageCodesCloud.ERR_SETORDERDETAILS_EXPECTEDAMOUNT_DIFFERS_FROM_BILLINGREPORTSUM
                            .AddPar(req.ExpectedAmount.ToString(), billingReportsSum.ToString()));
                }
                
                try
                {
                    var note = $"Contratto: {req.ContractCode}\nUtente: {cloudUser.Value.Username}\nPeriodo: {req.BeginPeriod.ToString("dd/MM/yyyy")} - {req.EndPeriod.ToString("dd/MM/yyyy")}\n{req.BillingNotes}";
                    var orderDetails = new OrderDetails(req.OrderID, note, billingReportResult.Value.Items);
                    var webApiCaller = new WebApiCaller("ApiFatturazioneCloudBaseUrl");
                    var response = webApiCaller.CallGenericWebApiPost<OrderDetails, Response>(orderDetails, "api/billingcloud/putorderdetails");
                    if (response.Code != Response.RESPONSE_OK)
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.AddPar($"{response.Code.ToString()} - {response.Message}"));

                    return setOrderDetailsResponse;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.AddPar(ex.ToString()));
                }
            }
        }
    }
}
