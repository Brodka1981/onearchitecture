using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPCancelUnpaidOrder : OperationBase<CustAreaOderRequest, 
                                                     List<CustAreaOrderResponse>, 
                                                     NullWorkflowOperationValidator<CustAreaOderRequest>
                                                    >
    {
        private const string LanguageIsoCode = "it";
        private const string SpidProductName = "SPID";
        private const string FormateDate = "dd/MM/yyyy";

        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_PEC_ReadModelInterface _technoPecReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModel;
        private readonly Payment_ModelInterface _paymentInterface; 
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;

        private bool? _scheduled;
        public bool Scheduled
        {
            get
            {
                if (!_scheduled.HasValue)
                    _scheduled = ParentWorkflow.GetType() == typeof(WFCancelUnpaidOrdersScheduled);
                return _scheduled.Value;
            }
            set { _scheduled = value; }
        }

        public OPCancelUnpaidOrder(CustAreaOderRequest parameter) : base(parameter)
        {
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            _technoPecReadModelInterface = new TECHNO_PEC_ReadModelInterface(UserContext);
            _deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
            _paymentInterface = new Payment_ModelInterface(UserContext);
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        public override void Reverse() { }

        public override void Run()
        {
            Result = new List<CustAreaOrderResponse>();

            if (Parameter == null || Parameter.IDOrders == null || !Parameter.IDOrders.Any())
                Result.Add(new CustAreaOrderResponse
                {
                    ErrorMessage = "List of IDOrders is null or empty",
                    OrderId = null,
                    Succeeded = false
                });
            else
            {
                bool success;
                string descErr;
                TransationResult orderCanceldResult;
                foreach (var orderId in Parameter.IDOrders)
                {
                    descErr = null;
                    orderCanceldResult = null;
                    success = false;

                    if (orderId < default(int))
                        descErr = "Invalid IDOrder";
                    else
                    {                        
                        try
                        {
                            if (!_paymentInterface.CheckOrderIsNotPayed(orderId.ToString(), null))
                                descErr = string.Concat(orderId, " Order is Payed");
                            else
                            {
                                orderCanceldResult = _technoCommModelInterface.CancelSpidMultiOrder(orderId);

                                if (orderCanceldResult.ReturnValue < default(int))
                                    descErr = orderCanceldResult.DescErrore;
                                else
                                {
                                    SendReminder(orderId);
                                    success = true;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            success = false;
                            descErr = string.Concat(orderId, " - Error : ", ex.ToString());
                        }
                       
                    }

                    Result.Add(new CustAreaOrderResponse
                    {
                        ErrorMessage = descErr,
                        OrderId = orderId,
                        Succeeded = success
                    });
                }
            }

        }

        private void SendReminder(int orderId)
        {
            var orderDetails = _technoPecReadModelInterface.GetESecurityCancellationMailDetails(orderId);

            if (orderDetails == null)
                throw new Exception("Order's details not found.");

            if (!orderDetails.OrderDate.HasValue)
                throw new Exception("Order's date hasn't a value");

            if (string.IsNullOrWhiteSpace(orderDetails.ProductCategory))
                throw new Exception("ProductCategory is null or empty");

            if (string.IsNullOrWhiteSpace(orderDetails.Email))
                throw new Exception("Email is null or empty");

            ServiceTypes serviceType;
            var parameters = new List<Parameter>();

            //Switch based on values of table COMM_ProductCategories.
            switch (orderDetails.ProductCategory.Trim().ToUpper())
            {
                default:
                    throw new Exception(string.Format("Invalid ProductCategory: {0}", orderDetails.ProductCategory));
                case "SUB-CONSERVATION":

                    serviceType = ServiceTypes.Conservazione;

                    parameters.Add(new Parameter("DATAORDINE", orderDetails.OrderDate.Value.ToString(FormateDate)));
                    parameters.Add(new Parameter("IDORDINE", orderDetails.OrderId.ToString()));

                    break;
                case SpidProductName:

                    // check service if exists
                    if (!orderDetails.ServiceId.HasValue)
                        throw new Exception("ServiceID is null for Orderid: " + orderId);

                    serviceType = ServiceTypes.SPID;

                    string serviziAquistiti = string.Empty , 
                           spidIdentityTypesDescription = string.Empty ,  
                           login = string.Empty;
              
                    // get list service's order
                    var services = _technoPecReadModelInterface.USP_SPID_GetServicesByMultiOrderID(orderId.ToString());

                    if(services == null || !services.Any(a => a.HasValue))
                        throw new Exception("No ServiceID's found for orderid : " + orderId);

                    // get principal serviceid
                    var principalServiceId = services.Where(a => a.HasValue)
                                                     .Select(b => b.Value)
                                                     .Distinct()
                                                     .OrderBy(c => c)
                                                     .First();

                    // is mandatory for retrieve information of principal service
                    var detail = _deliveryReadModel.GetSpidServiceDetail(principalServiceId);

                    if(detail == null)
                        throw new Exception("No service's informations found for ServiceID : " + principalServiceId);

                    // get login
                    login = detail.Login;

                    // OTP
                    if (detail.OTPServiceTypeId.HasValue)
                        serviziAquistiti = detail.OTPServiceTypeDesc.ToUpperInvariant();
                    // L3
                    else if (detail.L3ServiceTypeId.HasValue)
                        serviziAquistiti = detail.L3ServiceTypeDesc.ToUpperInvariant();

                    // get principal service                    
                    int parentServiceID = orderDetails.ServiceId.Value;
                    
                    if (detail.ParentServiceID.HasValue)
                        parentServiceID = detail.ParentServiceID.Value;

                    // reuse variable detail and get information of principal service
                    detail = _deliveryReadModel.GetSpidServiceDetail(parentServiceID);

                    if (detail == null)
                        throw new Exception("No service's informations found for ServiceID : " + parentServiceID);

                    // finally, get identity type
                    spidIdentityTypesDescription = string.Format("{0} {1}", SpidProductName, detail.SpidIdentityTypesDescription.ToUpperInvariant());

                    // check if only dvo
                    var listOrdersFromServiceid = _technoPecReadModelInterface.GetSpidOrdersByServiceIDList(new List<int>() { orderDetails.ServiceId.Value }, true);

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
                    parameters.Add(new Parameter("DATAORDINE", orderDetails.OrderDate.Value.ToString(FormateDate)));
                    parameters.Add(new Parameter("NOME", orderDetails.Nome));
                    parameters.Add(new Parameter("LOGIN", login));
                    parameters.Add(new Parameter("PRODUCTNAME", spidIdentityTypesDescription));

                    if (Scheduled)
                    {
                        var totalprice = _technoCommReadModelInterface.GetOrderTotal(orderId.ToString());

                        if (totalprice == null)
                            throw new Exception(string.Concat("GetOrderTotal return null for orderid: ", orderId));

                        if (totalprice.TotalWithoutVat <= decimal.Zero)
                            throw new Exception(string.Concat("Invalid Price: ", totalprice.TotalWithoutVat));

                        parameters.Add(new Parameter("IDMULTIORDINE", string.IsNullOrWhiteSpace(orderDetails.MultiorderId)
                                                                    ? orderDetails.OrderId.ToString().Trim()
                                                                    : orderDetails.MultiorderId.Trim()));

                        parameters.Add(new Parameter("IMPORTOTOTALECONIVA", totalprice.TotalWithVat.ToString("N")));
                        parameters.Add(new Parameter("SERVIZIOACQUISTATO", serviziAquistiti));
                    }

                    break;
            }

            NotificationsCaller.SendNotification(
                serviceType: serviceType,
                parameters: parameters,
                languageIsoCode: LanguageIsoCode,
                notificationType: Scheduled ? NotificationTypes.AnnullamentoAuto : NotificationTypes.CancellazioneAC,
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

        }
    }
}
