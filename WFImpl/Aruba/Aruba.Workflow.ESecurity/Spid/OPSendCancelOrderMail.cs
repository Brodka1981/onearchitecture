using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPSendCancelOrderMail : OperationBase<CustAreaOderRequest,
                                                       List<CustAreaOrderResponse>,
                                                       NullWorkflowOperationValidator<CustAreaOderRequest>
                                                       >
    {
        private const string SpidProductName = "SPID";
        private readonly ISpidBusinessLayer _spidBl;

        public OPSendCancelOrderMail(ISpidBusinessLayer spidBl, CustAreaOderRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(ISpidBusinessLayer)));
            _spidBl = spidBl;
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        public override void Reverse() { }

        public override void Run()
        {
            Result = new List<CustAreaOrderResponse>();

            if (Parameter == null || Parameter.IDOrders == null || !Parameter.IDOrders.Any())
            {
                Result.Add(new CustAreaOrderResponse
                {
                    ErrorMessage = "List of IDOrders is null or empty",
                    OrderId = null,
                    Succeeded = false
                });
                return;
            }

            // create variables
            bool success;
            int parentServiceID, principalServiceId;
            string descErr = string.Empty,
                   serviziAquistiti = string.Empty,
                   spidIdentityTypesDescription = string.Empty,
                   login = string.Empty;
            ESecurityCancellationMailDetails orderDetails = null;
            GetSpidServiceDetailResult details;
            IEnumerable<Business.ReadModel.SpidOrder> listOrdersFromServiceid;
            List<int> serviceIDs;
            OrderTotal totalprice;
            var parameters = new List<Parameter>();

            Parameter.IDOrders.OrderBy(i => i).ToList().ForEach(orderId =>
            {
                //reset
                orderDetails = null;
                listOrdersFromServiceid = null;
                success = false;
                parentServiceID = default(int);
                principalServiceId = default(int);
                login = string.Empty;
                descErr = string.Empty;
                serviziAquistiti = string.Empty;
                spidIdentityTypesDescription = string.Empty;
                serviceIDs = null;
                details = null;
                totalprice = null;

                try
                {
                    parameters.Clear();

                    orderDetails = _spidBl.GetESecurityCancellationMailDetails(orderId);

                    if (orderDetails == null)
                        throw new Exception("Order's details not found.");

                    if (string.IsNullOrWhiteSpace(orderDetails.ProductCategory) || !orderDetails.ProductCategory.Trim().ToUpper().Equals(SpidProductName))
                        throw new Exception(string.Format("Invalid ProductCategory: {0}", orderDetails.ProductCategory));

                    if (!orderDetails.OrderDate.HasValue)
                        throw new Exception("Order's date hasn't a value");

                    if (string.IsNullOrWhiteSpace(orderDetails.Email))
                        throw new Exception("Email is null or empty");

                    // check service if exists
                    if (!orderDetails.ServiceId.HasValue)
                        throw new Exception("ServiceID is null for Orderid: " + orderId);

                    // get list service's order
                    serviceIDs = _spidBl.GetServicesByMultiOrderID(orderId.ToString());

                    if (serviceIDs == null)
                        throw new Exception("No ServiceID's found for orderid : " + orderId);

                    // get principal serviceid
                    principalServiceId = serviceIDs.Distinct().OrderBy(c => c).First();

                    // is mandatory for retrieve information of principal service
                    details = _spidBl.GetSpidServiceDetail(principalServiceId);

                    if (details == null)
                        throw new Exception("No service's informations found for ServiceID : " + principalServiceId);

                    // get login
                    login = details.Login;

                    // OTP
                    if (details.OTPServiceTypeId.HasValue)
                        serviziAquistiti = details.OTPServiceTypeDesc.ToUpperInvariant();
                    // L3
                    else if (details.L3ServiceTypeId.HasValue)
                        serviziAquistiti = details.L3ServiceTypeDesc.ToUpperInvariant();

                    // get principal service                    
                    parentServiceID = orderDetails.ServiceId.Value;

                    if (details.ParentServiceID.HasValue)
                        parentServiceID = details.ParentServiceID.Value;

                    // reuse variable detail and get information of principal service
                    details = _spidBl.GetSpidServiceDetail(parentServiceID);

                    if (details == null)
                        throw new Exception("No service's informations found for ServiceID : " + parentServiceID);

                    // finally, get identity type
                    spidIdentityTypesDescription = string.Format("{0} {1}", SpidProductName, details.SpidIdentityTypesDescription.ToUpperInvariant());

                    // check if only dvo
                    listOrdersFromServiceid = _spidBl.GetSpidOrdersByServiceIDList(new List<int>() { orderDetails.ServiceId.Value }, true);

                    if (listOrdersFromServiceid == null || !listOrdersFromServiceid.Any())
                        throw new Exception("No Orders found for ServiceID : " + parentServiceID);

                    // has only service , then get description
                    if (listOrdersFromServiceid.Where(o => o.IDOrdine.Equals(orderId)).Count().Equals(1))
                        serviziAquistiti = listOrdersFromServiceid.Where(o => o.IDOrdine.Equals(orderId)).Select(h => h.DescrizioneArt_Items).First().ToUpperInvariant();
                    // order has much services, then get identity
                    else
                        serviziAquistiti = spidIdentityTypesDescription;

                    //orderDetails
                    parameters.Add(new Parameter("IDORDINE", orderId));
                    parameters.Add(new Parameter("ANNOCOPYRIGHT", DateTime.Now.Year));
                    parameters.Add(new Parameter("COGNOMEORRAGIONESOCIALE", orderDetails.CognomeRs));
                    parameters.Add(new Parameter("DATAORDINE", orderDetails.OrderDate.Value.ToString("dd/MM/yyyy")));
                    parameters.Add(new Parameter("NOME", orderDetails.Nome));
                    parameters.Add(new Parameter("LOGIN", login));
                    parameters.Add(new Parameter("PRODUCTNAME", spidIdentityTypesDescription));

                    totalprice = _spidBl.GetOrderTotal(orderId.ToString());

                    if (totalprice == null)
                        throw new Exception(string.Concat("GetOrderTotal return null for orderid: ", orderId));

                    if (totalprice.TotalWithoutVat <= decimal.Zero)
                        throw new Exception(string.Concat("Invalid Price: ", totalprice.TotalWithoutVat));

                    parameters.Add(new Parameter("IDMULTIORDINE", string.IsNullOrWhiteSpace(orderDetails.MultiorderId)
                                                                ? orderDetails.OrderId.ToString().Trim()
                                                                : orderDetails.MultiorderId.Trim()));

                    parameters.Add(new Parameter("IMPORTOTOTALECONIVA", totalprice.TotalWithVat.ToString("N")));
                    parameters.Add(new Parameter("SERVIZIOACQUISTATO", serviziAquistiti));

                    NotificationsCaller.SendNotification(
                        serviceType: ServiceTypes.SPID,
                        notificationType: NotificationTypes.AnnullamentoAuto,
                        languageIsoCode: "it",
                        parameters: parameters,
                        recipients: new List<Recipient>()
                        {
                            new Recipient(orderDetails.Email, AddressTypes.Mail)
                        },
                        additionalInfo: new AdditionalInfo
                        {
                            OrderID = orderDetails.OrderId.ToString(),
                            ServiceID = orderDetails.ServiceId,
                        }
                    );

                    success = true;
                }
                catch (Exception ex)
                {
                    success = false;
                    descErr = string.Concat(orderId, " - Error : ", ex.ToString());
                }

                Result.Add(new CustAreaOrderResponse
                {
                    ErrorMessage = descErr,
                    OrderId = orderId,
                    Succeeded = success
                });

            });

        }

    }
}
