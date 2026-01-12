using Aruba.Interfaces.Cloud.SetOrderDetails;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.WebApi.Client;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Utils;

namespace Aruba.Workflow.Cloud.Common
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
            public int? Quantity { get; set; }
            public string Username { get; set; }
            public string UserExternalID { get; set; }
            public string RenewalFrequency { get; set; }

            public Detail(ServiceReferences.WsAdminService.BillingReportItem item)
            {
                Date = DateTime.ParseExact(item.BillingDay.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
                Resource = item.Description;
                DataCenter = item.DataCenterName;
                Consumption = item.BillingPrice.GetValueOrDefault() * -1;
                UnitPrice = item.BillingPrice.GetValueOrDefault() < 0 ? item.UnitPrice : item.UnitPrice * -1; //UnitPrice must have same sign of Consumption
                Quantity = item.Quantity;
                Username = item.OwnerUsername;
                UserExternalID = item.OwnerUserExternalID;
                RenewalFrequency = item.BillingTypeName;
            }
        }

        private class Response
        {
            public const int RESPONSE_OK = 0;

            public int Code { get; set; }
            public string Message { get; set; }
        }

        private const string CloudRechargeArticleCode = "CLDCREDCONS";

        public static RM.SetOrderDetailsResponse SetOrderDetails(DTO.SetOrderDetailsRequest req, 
            decimal amountTollerance,
            TECHNO_CLOUD_ReadModelInterface cloudRM,
            TECHNO_COMM_ReadModelInterface TechnoCommRM,
            COMM_ReadModelInterface commRMI)
        {
            var setOrderDetailsResponse = new RM.SetOrderDetailsResponse()
            {
                ExpectedAmount = req.ExpectedAmount == null ? (decimal?)null :
                    (req.ExpectedAmount.Value - (req.ExpectedAmount.Value % 0.0001M)) //tronco a 4 decimali
            };

            var articleOrderItemIdCloud = commRMI.GetTechnorailArticleIdByCommSysProductCode(CloudRechargeArticleCode);
            if (!articleOrderItemIdCloud.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDIT_ARTICLEID_MAPPING_NOT_FOUND.AddPar(CloudRechargeArticleCode));
            }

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
                    },
                    TransactionType = null
                };
                var billingReportResult = wsAdmin.GetBillingReport(billingReportRequest);
                if (!billingReportResult.Success)
                {
                    throw new WsException(billingReportResult.ResultCode, billingReportResult.ResultMessage);
                }

                var billingReports = billingReportResult.Value.Items;

                //Esclusione ricariche a consuntivo dei conguagli precedenti (https://jira.aruba.it/browse/SWPMC-3817):
                //prendo solo gli accrediti
                var topUps = billingReports.Where(x => x.BillingPrice > 0); 
                //gli ordini eccedenza hanno ContextCode numerico, cioè l'IDOrdineEccedenza
                var ordiniEccedenza = topUps.Select(x => x.ContextCode.ToInt()).Where(i => i != 0).ToList();
                ordiniEccedenza.AddRange(
                    topUps.Where(x => !string.IsNullOrEmpty(x.ContextCode) && x.ContextCode.StartsWith("Discount-"))
                        .Select(x => x.ContextCode.Substring("Discount-".Length).ToInt())
                        .Where(i => i != 0)
                    );
                //cerco quali ordini escludere dalla somma dei billing reports
                var idOrdiniEccedenzaDaEscludere = cloudRM.CheckConguagliOrdiniEccedenza(ordiniEccedenza);
                //filtro via i billing reports
                billingReports = billingReports
                    .Where(br => {
                        if (br.BillingPrice <= 0 || string.IsNullOrWhiteSpace(br.ContextCode)) 
                            return true;

                        int? contextCodeIdOrdine = br.ContextCode.ToIntNull();
                        if (contextCodeIdOrdine == null && br.ContextCode.StartsWith("Discount-"))
                        {
                            contextCodeIdOrdine = br.ContextCode.Substring("Discount-".Length).ToIntNull();
                        }

                        return !br.ContextCode.StartsWith("BalancePaidResources") &&
                            (contextCodeIdOrdine == null || !idOrdiniEccedenzaDaEscludere.Contains(contextCodeIdOrdine.Value));

                    }).ToArray();

                var billingReportsSum = billingReports.Sum(br => br.BillingPrice);
                setOrderDetailsResponse.BillingReportsTotal = billingReportsSum.GetValueOrDefault();

                var orderTotalWithoutVat = TechnoCommRM.GetOrderItemsByOrderID(req.OrderID)
                    .FirstOrDefault(i => i.ArticleID == articleOrderItemIdCloud)
                    ?.Price;
                if (orderTotalWithoutVat == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.AddPar(string.Format("Order {0} not found", req.OrderID)));
                }

                setOrderDetailsResponse.OrderTotalPrice = orderTotalWithoutVat;

                if (Math.Abs(orderTotalWithoutVat.Value + billingReportsSum.GetValueOrDefault()) >= amountTollerance)
                {
                    throw new WorkflowOperationException(
                        MessageCodesCloud.ERR_SETORDERDETAILS_EXPECTEDAMOUNT_DIFFERS_FROM_BILLINGREPORTSUM
                            .AddPar(req.ExpectedAmount.ToString(), orderTotalWithoutVat.Value.ToString(), billingReportsSum.ToString()));
                }
                
                try
                {
                    var note = $"Contratto: {req.ContractCode}\nUtente: {cloudUser.Value.Username}\nPeriodo: {req.BeginPeriod.ToString("dd/MM/yyyy")} - {req.EndPeriod.ToString("dd/MM/yyyy")}\n{req.BillingNotes}\nLe risorse riportate di seguito sono quelle attivate o rinnovate nel periodo di riferimento. Le risorse possono avere periodi di competenza e durate differenti (orarie, mensili, annuali)";
                    var orderDetails = new OrderDetails(req.OrderID, note, billingReports);

                    // Removed call to obsolete service (Oceano), SAP Reads order details from C004
                    //var webApiCaller = new WebApiCaller("ApiFatturazioneCloudBaseUrl");
                    //var response = webApiCaller.CallGenericWebApiPost<OrderDetails, Response>(orderDetails, "api/billingcloud/putorderdetails");
                    //if (response.Code != Response.RESPONSE_OK)
                    //    throw new WorkflowOperationException(MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.AddPar($"{response.Code.ToString()} - {response.Message}"));

                    setOrderDetailsResponse.C004OrderDetails = GetC004OrderDetails(orderDetails);

                    return setOrderDetailsResponse;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.AddPar(ex.ToString()));
                }
            }
        }

        private static string GetC004OrderDetails(OrderDetails orderDetails)
        {
            var c004OrderDetails = orderDetails.Details.Select(od => new 
            {
                Data = od.Date,
                Descrizione = od.Resource, 
                od.DataCenter,
                PrezzoUnitario = od.UnitPrice,
                Quantita = od.Quantity,
                Importo = od.Consumption,
                Sconto = 0,
                ImportoTotale = od.Consumption,
                Utente = od.Username,
                RiferimentoEsterno = od.UserExternalID,
                FrequenzaRinnovo = od.RenewalFrequency

            }).ToArray();

            return JsonSerializer.ObjectToString(c004OrderDetails);
        }
    }
}
