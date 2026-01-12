using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aruba.Business.Billing.DTO;

namespace Aruba.Interfaces.BillingProvider.Oceano
{
    public class OceanoBillingProvider : IBillingProvider
    {
        public void InsertOrder(Order order)
        {

            var clientAna = new Aruba.ServiceReferences.OceanoAnagraficaService.AnagraficaClient();

            var resGetIdAna = clientAna.GetIdAnagrafica(new ServiceReferences.OceanoAnagraficaService.DtoGetIdAnagrafica() 
            {
                SubjectCode = order.CustomerCode,
                CodiceAzienda = order.CompanyCode,
                CodiceFiscale = order.BillingInfo.FiscalCode,
                PartitaIva = order.BillingInfo.VatNumber
            });

            switch (resGetIdAna.NumeroErrore)
            {
                case 0:
                    break;
                case -300: //Anagrafica non in archivio
                    InsertBillingCustomer(clientAna, order.BillingInfo,order.CompanyCode, order.CustomerCode);
                    break;
                default:
                    throw new Exception("GetIdAnagrafica: " + resGetIdAna.NumeroErrore + " - " + resGetIdAna.DescrizioneErrore);
            }
    
            var clientDoc = new Aruba.ServiceReferences.OceanoDocumentoService.DocumentoClient();
            

            foreach (var element in order.OrderElements)
            {
                DateTime endDate = order.ProcessedOnUtc.HasValue? order.ProcessedOnUtc.Value: DateTime.Now;//TODO handle NULL
                switch (element.PeriodType)
                {
                    case Aruba.Business.Billing.Enums.PeriodType.CalendarYearly:
                        endDate = endDate.AddYears(element.Periods);
                        break;
                    case Aruba.Business.Billing.Enums.PeriodType.CalendarMonth:
                        endDate = endDate.AddMonths(element.Periods);
                        break;
                    default:
                        break;
                }

                foreach (var price in element.Prices)
                {
                    var resOrd = clientDoc.InserimentoOrdine(new ServiceReferences.OceanoDocumentoService.DtoOrdine()
                    {
                        Articolo = price.ProductCode,
                        ClasseOrdine = 0,
                        CodiceAzienda = order.CompanyCode,
                        CodiceFiscale = order.BillingInfo.FiscalCode,
                        CodiceOrdine = order.OrderCode,
                        CodicePagamento = order.CompanyPaymentConditionCode,
                        Costo = price.PriceWithVat,
                        DataFineServizio = endDate,
                        DataInizioServizio = order.ProcessedOnUtc.HasValue ? order.ProcessedOnUtc.Value : DateTime.Now,//TODO handle NULL
                        DataRegistrazione = order.InsertedOnUtc.HasValue ? order.InsertedOnUtc.Value : DateTime.Now,//TODO handle NULL
                        Descrizione = order.Description,
                        IDItems = element.ElementNumber,
                        PartitaIva = order.BillingInfo.VatNumber,
                        PercentualeSconto = 0,
                        Quantita = element.Quantity,
                        SezionaleIva = null,
                        SubjectCode = order.CustomerCode,
                        TipoOrdine = 0,
                        VisualizzaCompetenze = true,
                    });

                    switch (resOrd.NumeroErrore)
                    {
                        case 0:
                            break;
                        case 207:
                            break;
                        default:
                            throw new Exception("InserimentoOrdine: " + resOrd.NumeroErrore + " - " + resOrd.DescrizioneErrore);
                    }
                }

                
            }

        }

        private void InsertBillingCustomer(Aruba.ServiceReferences.OceanoAnagraficaService.AnagraficaClient client, BillingCustomerData billingInfo, string companyCode, string customerCode) 
        {
            bool individual = (billingInfo.CountryCode == "IT") ? (!string.IsNullOrEmpty(billingInfo.FiscalCode) && billingInfo.FiscalCode.Length == 16) : string.IsNullOrEmpty(billingInfo.VatNumber);

            var resIns = client.Inserisci(new ServiceReferences.OceanoAnagraficaService.DtoAnagrafica()
            {

                Cap = billingInfo.CityCode,
                CodiceAzienda = companyCode,
                CodiceDestinatario = "",//TODO: codice destinatario per le PA, PA = pubblica amministrazione
                CodiceFiscale = billingInfo.FiscalCode,
                CodicePagamento = billingInfo.CompanyPaymentConditionCode,
                CodIvaDefault = "",//TODO
                Cognome = billingInfo.LastName,
                Nome = billingInfo.FirstName,
                PartitaIva = billingInfo.VatNumber,
                PersonaFisica = individual,
                Portatile = billingInfo.MobileNumber, 
                Provincia = billingInfo.ProvinceCode,
                RagioneSociale = billingInfo.BusinessName,
                RagioneSociale2 = "",
                RifInterno = billingInfo.FirstName+" "+billingInfo.LastName,
                ScadInFattura = false,
                SezionaleIva = null,
                Stato = billingInfo.CountryCode,
                SubjectCode = customerCode,
                Telefono = billingInfo.PhoneNumber,
                Indirizzo = billingInfo.StreetAddress+" "+billingInfo.StreetNumber,
                Email = billingInfo.Email,
                ConsumatoreFinale = individual, 
                FattureRiepilogate = false,
                Fax = billingInfo.FaxNumber,
                
            });

            switch (resIns.NumeroErrore)
            {
                case 0:
                    break;
                default:
                    throw new Exception("InserisciAnagrafica: " + resIns.NumeroErrore + " - " + resIns.DescrizioneErrore);
            }
                
            
        }

        public void InsertOrderPayment(OrderPayment orderPayment)
        {
            var clientDoc = new Aruba.ServiceReferences.OceanoDocumentoService.DocumentoClient();

            foreach (var detail in orderPayment.PaymentOrderDetails)
            {
                var res = clientDoc.InserimentoPagamento(new ServiceReferences.OceanoDocumentoService.DtoPagamento() 
                {
                   CodiceAzienda = orderPayment.CompanyCode,
                   CodiceOrdine = detail.OrderCode,
                   IdPagamento = orderPayment.PaymentID,
                   DataPagamento = orderPayment.PaymentDate,
                   TipoPagamento = orderPayment.PaymentTypeSubCode,
                   ImportoPagamento = detail.Amount.Value,
                   
                });

                switch (res.NumeroErrore)
                {
                    case 0:
                        break;
                    case 214:
                        break;
                    default:
                        throw new Exception("InserimentoPagamento: " + res.NumeroErrore + " - " + res.DescrizioneErrore);
                }

            }

            

        }
    }
}
