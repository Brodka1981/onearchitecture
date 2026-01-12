using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Helpers.Invoices
{
    public class ApiResult<TData>
    {
        public string Payload { get; set; }
        public TData ResultData { get; set; }       
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool IsValidDataResult { get; set; }
        public bool IsSuccess { get; set; }

        public void EnsureSuccess()
        {
            if (!IsValidDataResult)
            {
                throw new WorkflowOperationException(MessageCodesInvoice.ERR_INVOICEGATEWAY_GETINVOICES_RESPONSENOTVALID.AddPar(Payload, (int)ResponseStatus, ResponseContent ?? "null"));
            }

            if (!IsSuccess)
            {
                throw new WorkflowOperationException(MessageCodesInvoice.ERR_INVOICEGATEWAY_GETINVOICES_REQUESTREJECTED.AddPar(Payload, $"{ResponseStatus} ({(int)ResponseStatus})"));
            }
        }
    }

    public class GetInvoicesRequest
    {
        public GetInvoicesRequest(string login, string orderIds)
        {
            Login = login;
            OrderIds = orderIds.Split(',');
        }

        [JsonProperty("orderIds")]
        public string[] OrderIds { get; private set; }

        [JsonProperty("externalAccount")]
        public string Login { get; private set; }

        [JsonProperty("externalAccountTypeCode")]
        public string AccontType
        { get { return "LOGIN"; } }

        [JsonProperty("dateFrom")]
        public DateTime? DateFrom { get; set; }

        [JsonProperty("dateTo")]
        public DateTime? DateTo { get; set; }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

    public class GetInvoicesResponse
    {
        public GetInvoicesResponseBody Body { get; set; }
        public bool Success { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public int? Status { get; set; }
        public string RequestId { get; set; }
    }

    public class GetInvoicesResponseBody
    {
        public List<ReadModel.InvoiceResult> Data { get; set; }
    }

    public class DownloadInvoiceRequest
    {
        public DownloadInvoiceRequest(int documentId, int userId, string ipAddress)
        {
            DocumentId = documentId;
            UserId = $"{userId}";
            IpAddress = ipAddress;
        }

        [JsonProperty("documentId")]
        public int DocumentId { get; private set; }

        [JsonProperty("printOutType")]
        public string PrintOutType
        { get { return "PDF"; } }

        [JsonProperty("downloadType")]
        public string DownloadType
        { get { return "DOWNLOAD"; } }

        [JsonProperty("user")]
        public string UserId { get; private set; }

        [JsonProperty("ip")]
        public string IpAddress { get; private set; }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

    public class DownloadInvoiceResponse
    {
        public bool Success { get; set; }
        public string ExceptionMessage { get; set; }
        public byte[] Body { get; set; }
    }
}