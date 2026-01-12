using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.ESecurity.WFOrder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity
{
    public class WFSaveOrderESecurity : WorkflowBase<ESecurityOrder, ESecurityOrderResult, NullWorkflowOperationValidator<ESecurityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        private readonly ISpidBusinessLayer _spidBusinessLayer;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModel;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_PEC_ReadModelInterface _tECHNO_PEC_ReadModelInterface;
        private readonly COMM_ReadModelInterface _commReadModelInterface;

        private readonly string _productCodeIndividual = ConfigurationManager.AppSettings["Spid.ProductCodeIndividual"];
        private readonly string _productCodeLegal = ConfigurationManager.AppSettings["Spid.ProductCodeLegal"];
        private readonly string _productCodeProfessional = ConfigurationManager.AppSettings["Spid.ProductCodeProfessional"];
        private readonly string _productCodeUnderage = ConfigurationManager.AppSettings["Spid.ProductCodeUnderage"];

        public WFSaveOrderESecurity(MessageBrokerRequest message) : base(message)
        {
            _deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
            _tECHNO_PEC_ReadModelInterface = new TECHNO_PEC_ReadModelInterface(UserContext);
            _deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            _deliveryModelInterface.BeginTransaction();
            _technoCommModelInterface.BeginTransaction();

            _spidBusinessLayer = new SPIDBL(
                new ProviderMapper(),
                new BusinessMapper(),
                UserContext,
                new SpidBusinessConfiguration(
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                    int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"])
                ));

            this.Steps.Add(new OPSaveOrderSpid(_spidBusinessLayer, Parameter, _deliveryModelInterface, _technoCommModelInterface));
            this.Steps.Add(new OPSaveOrderSubConservation(Parameter, _deliveryModelInterface, _technoCommModelInterface));
            this.Steps.Add(new OPSaveOrderSubConservationRenewUpgrade(Parameter, _deliveryModelInterface, _technoCommModelInterface));
            this.Steps.Add(new OPFinalizeOrder(new ESecurityMultiOrder(), _deliveryModelInterface, _technoCommModelInterface));
            // Pagamento ordini free
            this.Steps.Add(new OPSetPaymentOnFreeOrders(
                new SetPaymentOnFreeOrdersParameters() {
                    ListOrdersToPay = new List<OrderToPay>()
                },
                _spidBusinessLayer));
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            // Se ordine spid e totale=0 imposto il pagamento
            if (operation is OPSetPaymentOnFreeOrders && Parameter.SpidOrder != null)
            {
                var spidResult = GetStepOperation<OPSaveOrderSpid>().Result;
                if (spidResult.Total == 0)
                {
                    var spidResultOrderOrMultiorderId = GetStepOperation<OPFinalizeOrder>().Result;
                    var paymentOp = operation as OPSetPaymentOnFreeOrders;

                    paymentOp.Parameter.ListOrdersToPay = new List<OrderToPay>()
                    {
                        new OrderToPay()
                        {
                            IdOrdine=spidResultOrderOrMultiorderId,
                            Convenzione=Parameter.SpidOrder.ConventionCode,
                            Totale=spidResult.Total
                        }
                    };
                }
            }

            if (operation is OPFinalizeOrder)
            {
                var multiOrderStep = operation as OPFinalizeOrder;
                var subConservationResult = GetStepOperation<OPSaveOrderSubConservation>().Result;
                var subConservationRenewUpgradeResult = GetStepOperation<OPSaveOrderSubConservationRenewUpgrade>().Result;
                var spidResult = GetStepOperation<OPSaveOrderSpid>().Result;
                multiOrderStep.Parameter.ServiceOrdersToProcess = new List<DTO.ServiceOrderToProcess>();
                multiOrderStep.Parameter.OrdersInserted = new List<int>();
                multiOrderStep.Parameter.TotalOrder = 0;
                multiOrderStep.Parameter.VouchersUsed = new List<DTO.Voucher.VoucherDiscountUsed>();

                if (subConservationResult != null)
                {
                    multiOrderStep.Parameter.ServiceOrdersToProcess.AddRange(subConservationResult.ServiceOrdersToProcess.Select(o => new DTO.ServiceOrderToProcess()
                    {
                        OrderId = o.OrderId,
                        ServiceId = o.ServiceId
                    }));
                    multiOrderStep.Parameter.MainOrderId = subConservationResult.MainOrderId;
                    multiOrderStep.Parameter.MainServiceId = subConservationResult.MainServiceId;
                    multiOrderStep.Parameter.OrdersInserted.AddRange(subConservationResult.OrdersInserted);
                    multiOrderStep.Parameter.TotalOrder += subConservationResult.Total;
                    if (subConservationResult.VoucherUsed != null)
                    {
                        multiOrderStep.Parameter.VouchersUsed.Add(subConservationResult.VoucherUsed);
                    }
                }

                if (subConservationRenewUpgradeResult != null)
                {
                    multiOrderStep.Parameter.ServiceOrdersToProcess.AddRange(subConservationRenewUpgradeResult.ServiceOrdersToProcess.Select(o => new DTO.ServiceOrderToProcess()
                    {
                        OrderId = o.OrderId,
                        ServiceId = o.ServiceId
                    }));
                    multiOrderStep.Parameter.MainOrderId = subConservationRenewUpgradeResult.MainOrderId;
                    multiOrderStep.Parameter.MainServiceId = subConservationRenewUpgradeResult.MainServiceId;
                    multiOrderStep.Parameter.OrdersInserted.AddRange(subConservationRenewUpgradeResult.OrdersInserted);
                    multiOrderStep.Parameter.TotalOrder += subConservationRenewUpgradeResult.Total;

                    if (subConservationRenewUpgradeResult.VoucherUsed != null)
                    {
                        multiOrderStep.Parameter.VouchersUsed.Add(subConservationRenewUpgradeResult.VoucherUsed);
                    }
                }

                if (spidResult != null)
                {
                    multiOrderStep.Parameter.ServiceOrdersToProcess.AddRange(spidResult.ServiceOrdersToProcess.Select(o => new DTO.ServiceOrderToProcess()
                    {
                        OrderId = o.OrderId,
                        ServiceId = o.ServiceId
                    }));
                    multiOrderStep.Parameter.MainOrderId = spidResult.MainOrderId;
                    multiOrderStep.Parameter.MainServiceId = spidResult.MainServiceId;
                    multiOrderStep.Parameter.OrdersInserted.AddRange(spidResult.OrdersInserted);
                    multiOrderStep.Parameter.TotalOrder += spidResult.Total;

                    if (spidResult.VoucherUsed != null)
                    {
                        multiOrderStep.Parameter.VouchersUsed.Add(spidResult.VoucherUsed);
                    }

                    multiOrderStep.Parameter.IsPaidByThirdParty = Parameter.IsPaidByThirdParty;
                    multiOrderStep.Parameter.SetOrderProccesed = Parameter.SetOrderProccessed;
                }

            }
        }

        public override ESecurityOrderResult GetResult()
        {
            ESecurityOrderResult result = null;
            if (HasError)
                return result;

            var finalizeResult = GetStepOperation<OPFinalizeOrder>();

            // entire workflow in error
            if (   finalizeResult != null 
                && !finalizeResult.IsReversed 
                && !finalizeResult.HasReverseError 
                && finalizeResult.Result != null)
                result = new ESecurityOrderResult()
                {
                    IsFirstOrder = true,
                    OrderID = finalizeResult.Result,
                    MainOrderID = finalizeResult.Parameter.MainOrderId,
                    MainServiceID = finalizeResult.Parameter.MainServiceId
                };

            return result;
        }

        private string BuildCredentialDetail(
            List<ESecuritySpidOtpOrderInternalResult> OTPs,
            List<ESecuritySpidL3OrderInternalResult> L3s, 
            string IdentityProductCode,
            decimal IdentityPrice, int IdentityDuration,
            decimal? shippingPrice,
            bool IsRenew,
            List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems)
        {
            var strDetail = new StringBuilder();

            if (OTPs == null && L3s == null) return string.Empty;

            strDetail.Append(BuildOtpsDetail(OTPs, IdentityProductCode, IdentityPrice, IdentityDuration, shippingPrice, IsRenew, voucherUseItems));

            strDetail.Append(BuildL3sDetail(L3s, voucherUseItems));

            return strDetail.ToString();
        }

        private string GetArticleDesc(List<ESecuritySpidOtpOrderInternalResult> OTPs, string IdentityProductCode)
        {
            string description = string.Empty;
            if (OTPs.Any())
            {
                foreach (var otp in OTPs)
                {
                    string artDesc = null;

                    if (IdentityProductCode.Equals(_productCodeLegal))
                        artDesc = "Aruba ID Aziendale + ";
                    else if (IdentityProductCode.Equals(_productCodeIndividual))
                        artDesc = "Aruba ID Pesonale + ";
                    else if (IdentityProductCode.Equals(_productCodeProfessional))
                        artDesc = "Aruba ID Professionale + ";
                    else if (IdentityProductCode.Equals(_productCodeUnderage))
                        artDesc = "Aruba ID Minore + ";
                    else
                        artDesc = "Aruba ID + "; // Safe name

                    description = $"{artDesc}{otp.OtpType}";
                }
            }

            return description;
        }

        private string BuildOtpsDetail(
            List<ESecuritySpidOtpOrderInternalResult> OTPs,
            string IdentityProductCode,
            decimal identityPrice,
            int IdentityDuration,
            decimal? shippingPrice,
            bool isRenew, 
            List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems)
        {
            var strDetail = new StringBuilder();

            if (OTPs == null) return string.Empty;

            if (OTPs.Any())
            {
                foreach (var otp in OTPs)
                {
                    decimal price = otp.Price;
                    decimal discountAmount = GetDiscountAmout(voucherUseItems, _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(otp.ProductCode).ToString());

                    if (otp.OtpType.ToUpper().Equals("SPID OTP MOBILE") && isRenew)
                    {   // DurationInMonth is set only for renew upgrade order: it must add identity costs 
                        price = price + identityPrice;
  
                        //Must use the identity duration: Otp Mobile duration could be greater
                        otp.Duration = IdentityDuration;
                    }

                    strDetail.AppendFormat("ID ordine: {0} <br/>", otp.OtpOrderId);
                    strDetail.AppendFormat("Articolo: {0} <br/>", GetArticleDesc(OTPs, IdentityProductCode));
                    strDetail.AppendFormat("Quantità: {0} <br/>", otp.Quantity);
                    // se la durata è zero, una volta processato avrà la scadenza del parent, quindi si mette quella nella mail
                    if (otp.Duration == 0)
                    { 
                        strDetail.AppendFormat("Data di scadenza: {0} <br />", 
                        otp.ParentExpirationDate.HasValue 
                        ? otp.ParentExpirationDate.Value.ToString("d", new System.Globalization.CultureInfo("it-IT")) 
                        : ""); 
                    }
                    else if (otp.Duration % 12 == 0)
                    { strDetail.AppendFormat("Durata: {0} anno/i <br/>", otp.Duration / 12); }
                    else
                    { strDetail.AppendFormat("Durata: {0} mese/i <br/>", otp.Duration); }
                    strDetail.AppendFormat("Prezzo: {0} euro iva esclusa <br/>", price.ToString("N"));

                    if (discountAmount != 0)
                        strDetail.AppendFormat("Sconto: {0} euro iva esclusa <br/>", (discountAmount).ToString("N"));
                    if (price > 0)
                        strDetail.AppendFormat("Totale da pagare: {0} euro iva inclusa <br/>", Utilities.VatValuePrice(price - discountAmount).ToString("N"));

                    strDetail.Append("<br/>");
                }
                if (shippingPrice.HasValue)
                {
                    //strDetail.AppendFormat("Costo spedizione: {0} euro iva esclusa <br/>", shippingPrice.Value.ToString("N"));
                    strDetail.AppendFormat("Costo spedizione: {0} euro iva inclusa <br/> <br/>", Utilities.VatValuePrice(shippingPrice.Value).ToString("N"));

                }
            }

            return strDetail.ToString();
        }

        private static decimal GetDiscountAmout(List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems, string articleCode)
        {
            if (voucherUseItems == null)
                return 0;

            return voucherUseItems.Where(x => x.ArticleCode == articleCode).Select(x => (decimal)x.DiscountAmount).Sum();
        }

        private string BuildL3sDetail(List<ESecuritySpidL3OrderInternalResult> L3s, List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems)
        {
            var strDetail = new StringBuilder();

            if (L3s == null) return string.Empty;

            if (L3s.Any())
            {
                foreach (var l3 in L3s)
                {
                    decimal discountAmount = GetDiscountAmout(voucherUseItems, _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(l3.ProductCode).ToString());

                    strDetail.AppendFormat("ID ordine: {0} <br/>", l3.L3OrderId);
                    strDetail.AppendFormat("Articolo: {0} <br/>", l3.L3Type);
                    strDetail.AppendFormat("Quantità: {0} <br/>", l3.Quantity);
                    if (l3.Duration == 0)
                        strDetail.AppendFormat("Data di scadenza: {0} <br />", 
                            l3.ParentExpirationDate.HasValue 
                            ? l3.ParentExpirationDate.Value.ToString("d", new System.Globalization.CultureInfo("it-IT")) 
                            : "");
                    else if (l3.Duration % 12 == 0)
                        strDetail.AppendFormat("Durata: {0} anno/i <br/>", l3.Duration / 12);
                    else
                        strDetail.AppendFormat("Durata: {0} mese/i <br/>", l3.Duration);
                    strDetail.AppendFormat("Prezzo: {0} euro iva esclusa <br/>", l3.Price.ToString("N"));
                    if (discountAmount != 0)
                        strDetail.AppendFormat("Sconto: {0} euro iva esclusa <br/>", discountAmount.ToString("N"));
                    if (l3.Price > 0)
                        strDetail.AppendFormat("Totale da pagare: {0} euro iva inclusa <br/>", Utilities.VatValuePrice(l3.Price - discountAmount).ToString("N"));

                    strDetail.Append("<br/>");
                }
            }

            return strDetail.ToString();
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (!Parameter.SkipNotification.GetValueOrDefault(false))
            {
                var finalizeStepParameter = GetStepOperation<OPFinalizeOrder>().Parameter;

                if (Parameter.SpidOrder != null)
                {                    
                    NotificationTypes notificationType = null;
                    var orderResult = GetStepOperation<OPSaveOrderSpid>().Result;
                    var orderIdFinalizeResult = GetStepOperation<OPFinalizeOrder>().Result;

                    //Prendiamo i prezzi da orderResult e li riportiamo in variabili (una per prezzo)
                    //   - se isPaidBy3rdParty = true la variabile è 0
                    //   - altrimenti è quella già presente in orderResult
                    //Ovunque venga usato uno di questi prezzi passiamo la variabile invece del valore originale
                    decimal orderTotalPrice = Parameter.IsPaidByThirdParty ? 0 : orderResult.Total;
                    decimal? orderDeVisuPrice = Parameter.IsPaidByThirdParty ? 0 : orderResult.IdentificationPrice;
                    var spidDetails = _deliveryReadModel.GetSpidServiceDetail(orderResult.MainServiceId);
                    var spidOrders = _tECHNO_PEC_ReadModelInterface.GetSpidOrdersByServiceIDList(new List<int>() { orderResult.MainServiceId }, false);

                    List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems = null;
                    decimal devisuDiscountAmount = 0;
                    if (orderResult.TotalDiscount != 0)
                    {
                        voucherUseItems = GetVoucherUseItems(orderResult.VoucherUsed.Order.Code);
                    }
                    // Gestione servizi acquistati
                    StringBuilder serviziAquistati = new StringBuilder();
                    orderResult.OTPs?.ForEach(otp => serviziAquistati.Append($" {otp.OtpType}, "));
                    orderResult.L3s?.ForEach(l3 => serviziAquistati.Append($" {l3.L3Type}, "));
                   
                    if (serviziAquistati.Length > 1)
                        serviziAquistati.Length -= 2;

                    var parameters = new List<Parameter>();
                 
                    if (orderResult.IsFirstOrder)
                    {

                        decimal identityDiscountAmount = 0;
                        if (orderResult.IdentificationPrice.HasValue && voucherUseItems != null)
                        {
                            devisuDiscountAmount = GetDiscountAmout(voucherUseItems,
                            _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(orderResult.IdentificationCode).ToString());
                        }
                        if (orderResult.TotalDiscount != 0 && voucherUseItems != null)
                        {
                            identityDiscountAmount = GetDiscountAmout(voucherUseItems,
                            _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(orderResult.ProductCode).ToString());
                        }
                        

                        notificationType = Parameter.UseImportTemplateForNotification.GetValueOrDefault(false) ?
                            NotificationTypes.ConfOrdineImport :
                            NotificationTypes.ConfPrimoOrdine;
                        parameters = new List<Parameter>();
                        if (notificationType == NotificationTypes.ConfOrdineImport)
                        {
                            parameters.AddRange(new List<Parameter>()
                            {
                                new Parameter("ORDERID", orderIdFinalizeResult),
                                new Parameter("TOTALWITHVAT", Utilities.VatValuePrice(orderTotalPrice).ToString("N")),
                                new Parameter("ORDERDATE", DateTime.Now.ToString("dd/MM/yyyy")),
                                new Parameter("LOGIN", orderResult.Login),
                                new Parameter("DE_VISU_ORDERID", orderResult.IdentificationOrderId.HasValue ? orderResult.IdentificationOrderId.Value.ToString() : ""),
                                new Parameter("DE_VISU_PRICE_WITHOUTVAT", orderDeVisuPrice.HasValue ? orderDeVisuPrice.Value.ToString("N") : null),
                                new Parameter("DE_VISU_PRICE_DISCOUNT", devisuDiscountAmount != 0 ? devisuDiscountAmount.ToString("N") : null),
                                new Parameter("DE_VISU_PRICE_WITHVAT", orderDeVisuPrice.HasValue ? Utilities.VatValuePrice(orderDeVisuPrice.Value - devisuDiscountAmount).ToString("N") : null),
                                new Parameter("DE_VISU_TYPE_SECTION", orderResult.IdentificationType + (devisuDiscountAmount != 0 ? "_WITH_DISCOUNT" : "")),
                                new Parameter("IDENTITY_DURATION", orderResult.IdentityDuration.ToString()),
                                new Parameter("IDENTITY_ORDERID", orderResult.IdentityOrderId.ToString()),
                                new Parameter("IDENTITY_PRICE_WITHOUTVAT", orderResult.IdentityPrice.ToString("N")),
                                new Parameter("IDENTITY_DISCOUNT_SECTION", identityDiscountAmount != 0 ? "TRUE" : ""),
                                new Parameter("IDENTITY_DISCOUNT", identityDiscountAmount > 0 ? identityDiscountAmount.ToString("N") : null),
                                new Parameter("IDENTITY_TOTAL_WITHVAT", Utilities.VatValuePrice(orderResult.IdentityPrice - identityDiscountAmount).ToString("N")),
                                new Parameter("IDENTITY_TYPE", orderResult.IdentityType),
                                new Parameter("OTPDETAIL", BuildCredentialDetail(orderResult.OTPs, orderResult.L3s, orderResult.ProductCode, 0, orderResult.IdentityDuration, orderResult.ShippingPrice, false, voucherUseItems))
                            });
                        }
                        else
                        {
                            int? spidDuration = Parameter.SpidOrder.OrderItems.FirstOrDefault(item => item.IsRoot)?.Duration;
                            if ((spidDuration ?? 0) == 0) throw new ArgumentException("Spid order without root item");
                            string tipoRiconocimento = _spidBusinessLayer.GetSpidIdentificationTypeMessage(orderResult.IdentificationType);

                            parameters.AddRange(new List<Parameter>() {
                                 new Parameter("LOGIN", orderResult.Login),
                                 new Parameter("COGNOMEORRAGIONESOCIALE", Parameter.AnagraphicData.Anagrafica.CognomeRs),
                                 new Parameter("CREDENZIALESPIDSECTION", "ON"),
                                 new Parameter("DATAORDINE", orderResult.OrderDate.ToString("dd/MM/yyyy")),
                                 new Parameter("DURATASPID", string.Format("{0} anno/i", spidDuration.Value)),
                                 new Parameter("IDENTITY_TYPE", orderResult.IdentityType),
                                 new Parameter("IDMULTIORDINE", string.IsNullOrEmpty(spidOrders.First().IdMultiOrdine) ? spidOrders.First().IDOrdine.ToString() : spidOrders.First().IdMultiOrdine),
                                 new Parameter("IDORDINE",  orderResult.IdentificationOrderId.HasValue ? orderResult.IdentificationOrderId.Value.ToString() : orderResult.IdentityOrderId.ToString()),
                                 new Parameter("IMPORTOIVAINCLUSA", Utilities.VatValuePrice(orderResult.Total - orderResult.TotalDiscount).ToString("N")),
                                 new Parameter("IMPORTOSENZAIVA", (orderResult.Total - orderResult.TotalDiscount).ToString("N")),
                                 new Parameter("LIVELLOESUPPORTO", orderResult.IdentityType),
                                 new Parameter("NOME", Parameter.AnagraphicData.Anagrafica.Nome),
                                 new Parameter("PAGAMENTONECESSARIO", Parameter.IsPaidByThirdParty || orderResult.Total.Equals(decimal.Zero) ? "NO": "SI"),
                                 new Parameter("PRODUCTNAME", "SPID " + spidDetails.SpidIdentityTypesDescription.ToUpper()),
                                 new Parameter("RICONOSCIMENTODEVISU", tipoRiconocimento),
                                 new Parameter("RICONOSCIMENTODEVISUSECTION", !string.IsNullOrEmpty(orderResult.IdentificationType) ? "ON" : string.Empty),
                                 new Parameter("SUPPORTIAGGIUNTIVISECTION", orderResult.OTPs?.Count > 0 ? "ON" : string.Empty),
                                 new Parameter("OTPDETAIL", BuildCredentialDetail(orderResult.OTPs, orderResult.L3s, orderResult.ProductCode, 0, orderResult.IdentityDuration, orderResult.ShippingPrice, false, voucherUseItems)),
                                 new Parameter("DE_VISU_PRICE_WITHOUTVAT", orderDeVisuPrice.HasValue ? orderDeVisuPrice.Value.ToString("N") : null),
                                 new Parameter("IDENTITY_PRICE_WITHOUTVAT", orderResult.IdentityPrice.ToString("N"))
                            });
                        }
                    }
                    else if ((orderResult.OTPs != null && orderResult.OTPs.Any()) || (orderResult.L3s != null && orderResult.L3s.Any()))
                    {
                        notificationType = Parameter.UseImportTemplateForNotification.GetValueOrDefault(false) ?
                            NotificationTypes.ConfOrdineOTPImport :
                            NotificationTypes.ConfOrdineOTP;
                        int identityExpMonths = orderResult.IdentityDuration;
                        
                        if (notificationType == NotificationTypes.ConfOrdineOTP)
                        {

                            parameters = new List<Parameter>();
                            parameters.AddRange(new List<Parameter>() {
                                new Parameter("LOGIN", orderResult.Login),
                                new Parameter("OTPDETAIL", BuildCredentialDetail(orderResult.OTPs, orderResult.L3s, orderResult.ProductCode, orderResult.IdentityPrice, identityExpMonths, orderResult.ShippingPrice, true, voucherUseItems)),
                                new Parameter("COGNOMEORRAGIONESOCIALE", Parameter.AnagraphicData.Anagrafica.CognomeRs),
                                new Parameter("DATAORDINE", orderResult.OrderDate.ToString("dd/MM/yyyy")),
                                new Parameter("IMPORTOTOTALECONIVA", Utilities.VatValuePrice(orderResult.Total - orderResult.TotalDiscount).ToString("N")),
                                new Parameter("NOME", Parameter.AnagraphicData.Anagrafica.Nome),
                                new Parameter("ORDINEID",  orderIdFinalizeResult),
                                new Parameter("SERVIZIOACQUISTATO", GetArticleDesc(orderResult.OTPs, orderResult.ProductCode)),
                            });
                        }

                    }
                    else if (orderResult.IdentificationOrderId.HasValue && orderResult.IdentificationOrderId.Value > default(int))
                    {
                        notificationType = NotificationTypes.ConfOrdineDeVisu;
                        string tipoRiconocimento = _spidBusinessLayer.GetSpidIdentificationTypeMessage(orderResult.IdentificationType);
                        //AMSASTS-123
                        if (serviziAquistati.Length == 0)
                            serviziAquistati.Append("Devisu Con Webcam");
                        parameters = new List<Parameter>();
                        parameters.AddRange(new List<Parameter>() {
                            new Parameter("NOME", Parameter.AnagraphicData.Anagrafica.Nome),
                            new Parameter("COGNOMEORRAGIONESOCIALE", Parameter.AnagraphicData.Anagrafica.CognomeRs),
                            new Parameter("PRODUCTNAME", "SPID " + spidDetails.SpidIdentityTypesDescription.ToUpper()),
                            new Parameter("IDMULTIORDINE", String.IsNullOrEmpty(spidOrders.First().IdMultiOrdine) ? spidOrders.First().IDOrdine.ToString() : spidOrders.First().IdMultiOrdine),
                            new Parameter("RICONOSCIMENTODEVISU", tipoRiconocimento),
                            new Parameter("DATAORDINE", orderResult.OrderDate.ToString("dd/MM/yyyy")),
                            new Parameter("SERVIZIOACQUISTATO", serviziAquistati.ToString()),
                            new Parameter("PAGAMENTONECESSARIO", Parameter.IsPaidByThirdParty || orderResult.Total.Equals(decimal.Zero)? "NO": "SI"),
                            new Parameter("METODO_PAGAMENTO_IT", Parameter.SelectedPayment.PaymentTypeCode),
                            new Parameter("IMPORTOTOTALECONIVA", Utilities.VatValuePrice(orderResult.Total - orderResult.TotalDiscount).ToString("N")),
                            new Parameter("LOGIN", orderResult.Login) });

                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SEND_MAIL_SPID_TYPE_NOTFOUND.AddPar(orderResult.MainOrderId));
                    }

                    if (parameters != null && notificationType != null)
                    {
                        //parametro aggiunto per popolare la login nel master template
                        parameters.Add(new Parameter("P:LOGIN", orderResult.Login));

                        //SWMP-7725. In caso di rinnovo automatico la notifica ConfOrdineOTP NON va più inviata
                        bool isRinnovoAutomatico = Parameter.SpidOrder.IsAutoRenew.HasValue && Parameter.SpidOrder.IsAutoRenew.Value ? true : false;
                        if (notificationType != NotificationTypes.ConfOrdineOTP || (notificationType == NotificationTypes.ConfOrdineOTP && !isRinnovoAutomatico))
                        {
                            NotificationsCaller.SendNotification(
                               Aruba.WebApi.Client.Notifications.ServiceTypes.SPID,
                                notificationType,
                                addresses: new List<string>() { Parameter.AnagraphicData.Anagrafica.Email },
                                parameters: parameters,
                                languageIsoCode: "it",
                                additionalInfo: new AdditionalInfo
                                {
                                    CompanyID = UserContext.CompanyID,
                                    CustomerID = UserContext.IDAnagraficaTechnorail,
                                    OrderID = orderIdFinalizeResult,
                                    ServiceID = orderResult.MainServiceId,
                                },
                                customInfo: new
                                {
                                    LoginID = UserContext.IDLoginTechnorail,
                                    Login = UserContext.UserName,
                                    MainOrderID = orderResult.MainOrderId
                                }
                            );
                        }
                    }
                }

                if (Parameter.SubConservationOrder != null)
                {

                    if (!Parameter.SubConservationOrder.PricingType.HasValue)
                    {
                        var orderResult = GetStepOperation<OPSaveOrderSubConservation>().Result;
                        var orderIdFinalizeResult = GetStepOperation<OPFinalizeOrder>().Result;
                        decimal orderTotal = Utilities.VatValuePrice(orderResult.Total);
                        byte[] bollettino = _technoCommReadModelInterface.GetPrecompiledPaymentSlip(
                            $"{Parameter.AnagraphicData.Anagrafica.Nome} {Parameter.AnagraphicData.Anagrafica.CognomeRs}",
                            Parameter.AnagraphicData.Anagrafica.Indirizzo,
                            Parameter.AnagraphicData.Anagrafica.Comune,
                            orderTotal,
                            orderIdFinalizeResult);

                        if (bollettino == null)
                        {
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_ESECURITY_GET_PAYMENTSLIP_FOR_ATTACHMENT.AddPar(orderResult.MainOrderId));
                        }

                        NotificationsCaller.SendNotification(
                            Aruba.WebApi.Client.Notifications.ServiceTypes.Conservazione,
                            NotificationTypes.ConfPrimoOrdine,
                            recipients: new List<Recipient> { new Recipient(Parameter.AnagraphicData.Anagrafica.Email, AddressTypes.Mail) },
                            attachments: new List<Guid>() { NotificationsCaller.UploadTempAttachment(
                                bollettino, $"Bollettino_{DateTime.Now:dd_MM_yyyy}.pdf")
                            },
                        parameters: new List<Parameter>()
                        {
                        new Parameter("DATAORDINE", DateTime.Now.ToString("dd/MM/yyyy")),
                        new Parameter("DURATA", Parameter.SubConservationOrder.Duration.ToString()),
                        new Parameter("IDORDINE", orderIdFinalizeResult),
                        new Parameter("LOGIN", UserContext.UserName),
                        new Parameter("SUBCONS_NARCHIVE", orderResult.NumberOfArchives.ToString()),
                        new Parameter("SUBCONS_NCLASS", orderResult.NumberOfClass.ToString()),
                        new Parameter("SUBCONS_SPACE", orderResult.NumberOfGB.ToString()),
                        new Parameter("TOTALE", orderResult.Total.ToString("N")),
                        new Parameter("SCONTOSECTION", orderResult.TotalDiscount > 0 ? "TRUE" : ""),
                        new Parameter("SCONTO", orderResult.TotalDiscount.ToString("N")),
                                new Parameter("TOTALEIVAINCLUSA", orderTotal.ToString("N")),
                        new Parameter("TOTALESERVIZIO", ((orderResult.DocFlyYearlyTotal * Parameter.SubConservationOrder.Duration) + orderResult.DocFlyUnaTantumTotal).ToString("N")),
                        },
                        languageIsoCode: Parameter.AnagraphicData.DatiAggiuntivi.CommLanguage,
                        additionalInfo: new AdditionalInfo
                        {
                            CompanyID = UserContext.CompanyID,
                            CustomerID = UserContext.IDAnagraficaTechnorail,
                            OrderID = orderIdFinalizeResult,
                            ServiceID = orderResult.MainServiceId,

                        },
                        customInfo: new
                        {
                            LoginID = UserContext.IDLoginTechnorail,
                            Login = UserContext.UserName,
                            MainOrderID = orderResult.MainOrderId
                        });
                    }
                    else if (Parameter.SubConservationOrder.PricingType.Value.Equals(PricingType.Upgrade) || Parameter.SubConservationOrder.PricingType.Value.Equals(PricingType.Renew))
                    {
                        //Renew or upgrade mail.
                        if (!Parameter.SubConservationOrder.IsAutoRenew.HasValue || (Parameter.SubConservationOrder.IsAutoRenew.HasValue && !Parameter.SubConservationOrder.IsAutoRenew.Value))
                        {
                            var orderResult = GetStepOperation<OPSaveOrderSubConservationRenewUpgrade>().Result;
                            var orderIdFinalizeResult = GetStepOperation<OPFinalizeOrder>().Result;

                            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                            var subCons = deliveryReadModelInterface.GetSubConservationService(orderResult.MainServiceId);

                            var orderDetails = Utilities.GetSubConsOrdDetails(orderResult.OrderItems);

                            NotificationsCaller.SendNotification(
                                Aruba.WebApi.Client.Notifications.ServiceTypes.Conservazione, 
                                NotificationTypes.ConfOrdineRinnovoUpgrade,
                                addresses: new List<string>() { Parameter.AnagraphicData.Anagrafica.Email },
                                parameters: new List<Parameter>()
                                {
                            new Parameter("DATAORDINE", DateTime.Now.ToString("dd/MM/yyyy")),
                            new Parameter("IDORDINE", orderIdFinalizeResult),
                            new Parameter("LOGIN", UserContext.UserName),
                            new Parameter("TOTALE", orderResult.Total.ToString("N")),
                            new Parameter("TOTALEIVAINCLUSA",Utilities.VatValuePrice(orderResult.Total).ToString("N")),
                            new Parameter("USERNAME", subCons.UserName),
                            new Parameter("DETTAGLI", orderDetails.Select(o => new
                                {
                                    DESCRIZIONE = o.Description,
                                    DURATA = o.Duration,
                                    TOTALESERVIZIO = o.Total.ToString("N")
                                }).ToArray())
                                },
                                languageIsoCode: Parameter.AnagraphicData.DatiAggiuntivi.CommLanguage,
                                additionalInfo: new AdditionalInfo
                                {
                                    CompanyID = UserContext.CompanyID,
                                    CustomerID = UserContext.IDAnagraficaTechnorail,
                                    OrderID = orderIdFinalizeResult,
                                    ServiceID = orderResult.MainServiceId
                                },
                                customInfo: new
                                {
                                    LoginID = UserContext.IDLoginTechnorail,
                                    Login = UserContext.UserName,
                                    MainOrderID = orderResult.MainOrderId
                                });
#pragma warning restore CS0618 // Type or member is obsolete
                        }
                    }
                }
            }

            //Save Invoice Data  
            var finalizeParameter = GetStepOperation<OPFinalizeOrder>().Parameter;
            if (finalizeParameter.ServiceOrdersToProcess != null && finalizeParameter.ServiceOrdersToProcess.Any())
            {
                int serviceId = 0;
                int orderId = 0;
                DTO.Enums.InvoiceServiceType serviceType;
                string serviceDescription;
                string login = ContextUserName;

                if (Parameter.SpidOrder != null)
                {
                    var orderResult = GetStepOperation<OPSaveOrderSpid>().Result;
                    serviceType = DTO.Enums.InvoiceServiceType.SPID;
                    serviceDescription = "SPID";
                    serviceId = orderResult.MainServiceId;
                    orderId = orderResult.MainOrderId;
                    login = orderResult.Login;
                }
                else
                {

                    var orderResultSubCons = GetStepOperation<OPSaveOrderSubConservation>().Result;
                    var orderResultSubConsRenewUpgrade = GetStepOperation<OPSaveOrderSubConservationRenewUpgrade>().Result;

                    if (orderResultSubCons != null && orderResultSubCons.MainServiceId > 0)
                    {
                        serviceId = orderResultSubCons.MainServiceId;
                        orderId = orderResultSubCons.MainOrderId;
                        login = orderResultSubCons.Login;
                    }
                    else if (orderResultSubConsRenewUpgrade != null && orderResultSubConsRenewUpgrade.MainServiceId > 0)
                    {
                        serviceId = orderResultSubConsRenewUpgrade.MainServiceId;
                        orderId = orderResultSubConsRenewUpgrade.MainOrderId;
                        login = orderResultSubConsRenewUpgrade.Login;
                    }

                    serviceType = DTO.Enums.InvoiceServiceType.ConservazioneSostitutiva;
                    serviceDescription = "Conservazione Sostitutiva";

                }

                if (serviceId > 0 && finalizeParameter.OrdersInserted != null && finalizeParameter.OrdersInserted.Any())
                {
                    ThirdPartyInvoiceData tpi = null;

                    var services = new List<DTO.InvoiceDataService>(){
                        new DTO.InvoiceDataService()
                        {
                            IdService = serviceId,
                            ServiceType = serviceType,
                            ServiceDescription = serviceDescription
                        }
                    };

                    var orders = finalizeParameter.OrdersInserted.Distinct().ToList();

                    if (Parameter.IsPaidByThirdParty)
                    {
                        ConventionData conv = _commReadModelInterface.GetConventionData(Parameter.SpidOrder.ConventionCode, DateTime.Now).SingleOrDefault();
                        if (conv != null)
                        {
                            ConventionCompany company = _commReadModelInterface.GetConventionCompanies(conv.ConventionID, conv.ConventionPayerTypeID).SingleOrDefault();
                            if (company != null)
                            {
                                ConventionCompanyInvoiceData invoice = _commReadModelInterface.GetConventionCompanyInvoiceData(company.ConventionCompanyID).SingleOrDefault();
                                tpi = new ThirdPartyInvoiceData()
                                {
                                    Firstname = null,
                                    Surname = null,
                                    BusinessName = invoice.BusinessName,
                                    VatCode = invoice.VATNumber,
                                    FiscalCode = invoice.FiscalCode,
                                    Address = invoice.Address,
                                    PostalCode = invoice.PostalCode,
                                    City = invoice.City,
                                    State = invoice.State,
                                    Province = invoice.Province,
                                    Phone = invoice.Phone,
                                    Fax = invoice.Fax,
                                    Email = invoice.Email,
                                    InvoicePec = invoice.EmailPec,
                                    SdiCode = invoice.SDICode,
                                };
                                if (invoice.FiscalTypeID.HasValue)
                                {
                                    switch (invoice.FiscalTypeID.Value)
                                    {
                                        case (int)DTO.Enums.InvoiceCustomerType.Company_Business:
                                            tpi.FiscalType = DTO.Enums.InvoiceCustomerType.Company_Business;
                                            break;
                                        case (int)DTO.Enums.InvoiceCustomerType.Freelance:
                                            tpi.FiscalType = DTO.Enums.InvoiceCustomerType.Freelance;
                                            break;
                                        case (int)DTO.Enums.InvoiceCustomerType.Individual:
                                            tpi.FiscalType = DTO.Enums.InvoiceCustomerType.Individual;
                                            break;
                                        case (int)DTO.Enums.InvoiceCustomerType.IndividualBusiness:
                                            tpi.FiscalType = DTO.Enums.InvoiceCustomerType.IndividualBusiness;
                                            break;
                                        case (int)DTO.Enums.InvoiceCustomerType.PublicAdministration:
                                            tpi.FiscalType = DTO.Enums.InvoiceCustomerType.PublicAdministration;
                                            break;
                                        default:
                                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_INVOICE_CUSTOMER_TYPE_NOT_FOUND.AddPar(invoice.FiscalTypeID.Value));
                                    }
                                }
                            }
                        }
                    }

                    base.ExecuteWorkflowAsync(
                        "Aruba.Workflow.ArubaWF", 
                        "Aruba.Workflow.ArubaWF.WFInvoice.WFSetInvoiceData", 
                        new SetInvoicingDataRequest
                        {
                            IDCompany = CompanyID ?? 1,
                            AppName = Message.AppName,
                            ClientIP = ClientIP,
                            Operator = UserContext.UserName,
                            CustomerInvoiceIdentity = Parameter.CustomerInvoiceIdentity,
                            Login = login,
                            Services = services,
                            Orders = orders,
                            ThirdPartyInvoiceData = tpi,
                        }
                    );
                }
            }

        }

        private List<ReadModel.Voucher.VoucherUseItemsResult> GetVoucherUseItems(string voucherOrderCode)
        {
            VOUCHER_ReadModelInterface voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
            List<ReadModel.Voucher.VoucherUseItemsResult> voucherUseItems = new List<Business.ReadModel.Voucher.VoucherUseItemsResult>();
            List<ReadModel.Voucher.VoucherUsesResult> voucherUses = new List<ReadModel.Voucher.VoucherUsesResult>();

            voucherUses.AddRange(voucher_ReadModelInterface.GetVouchersUses(
                null
                , null, null
                , null, null
                , null, null
                , null, null
                , null, null
                , null, null
                , null, voucherOrderCode
                , 0, 100, null
                ).Vouchers
            );

            foreach (var voucherUse in voucherUses)
            {
                voucherUseItems.AddRange(voucher_ReadModelInterface.GetVoucherUseItems(voucherUse.UseID.ToString()).VoucherUseItems.Where(i => i.Applied));
            }
            return voucherUseItems;
        }
    }
}