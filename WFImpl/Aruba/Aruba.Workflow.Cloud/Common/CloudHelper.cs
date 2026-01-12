using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using System.Globalization;

namespace Aruba.Workflow.Cloud.Common
{
    public static class CloudHelper
    {
        public static DTO.ServiceBillingData ConvertAnagraphicDataToBillingData(AnagraficaExtended customerInfo)
        {
            if (customerInfo.Anagrafica != null)
            {
                var billingData = new DTO.ServiceBillingData()
                {
                    Address = customerInfo.Anagrafica.Indirizzo,
                    City = customerInfo.Anagrafica.Comune,
                    Country = customerInfo.Anagrafica.Stato,
                    CustomerId = customerInfo.Anagrafica.IDAnagrafica,
                    DocumentNumber = customerInfo.Anagrafica.NumeroDocumento,
                    Email = customerInfo.Anagrafica.Email,
                    FaxNumber = customerInfo.Anagrafica.Fax,
                    FiscalCode = customerInfo.Anagrafica.CodiceFiscale,
                    Name = customerInfo.Anagrafica.Nome,
                    Surname = customerInfo.Anagrafica.CognomeRs,
                    PhoneNumber = customerInfo.Anagrafica.Telefono,
                    Province = customerInfo.Anagrafica.Provincia,
                    VatNumber = customerInfo.Anagrafica.PartitaIva,
                    ZipCode = customerInfo.Anagrafica.Cap,
                    UserTypeIdIn = customerInfo.Anagrafica.IDTipoUtenteAnagrafica ?? 0
                };

                return billingData;
            }

            return null;                            
        }

        public static DTO.ServiceOwnerData ConvertAnagraphicDataToOwnerData(AnagraficaExtended customerInfo)
        {
            if (customerInfo.Anagrafica != null)
            {
                var invoiceData = new DTO.ServiceOwnerData()
                {
                    Address = customerInfo.Anagrafica.Indirizzo,
                    City = customerInfo.Anagrafica.Comune,
                    Country = customerInfo.Anagrafica.Stato,
                    CustomerId = customerInfo.Anagrafica.IDAnagrafica,
                    DocumentNumber = customerInfo.Anagrafica.NumeroDocumento,
                    Email = customerInfo.Anagrafica.Email,
                    FaxNumber = customerInfo.Anagrafica.Fax,
                    FiscalCode = customerInfo.Anagrafica.CodiceFiscale,
                    Name = customerInfo.Anagrafica.Nome,
                    Surname = customerInfo.Anagrafica.CognomeRs,
                    PhoneNumber = customerInfo.Anagrafica.Telefono,
                    Province = customerInfo.Anagrafica.Provincia,
                    VatNumber = customerInfo.Anagrafica.PartitaIva,
                    ZipCode = customerInfo.Anagrafica.Cap,
                    BirthCity = customerInfo.DatiAggiuntivi != null ? customerInfo.DatiAggiuntivi.ComuneNascita : null,
                    BirthCountry = customerInfo.DatiAggiuntivi != null ? customerInfo.DatiAggiuntivi.StatoNascita : null,
                    BirthDate = null,
                    BirthProvince = customerInfo.DatiAggiuntivi != null ? customerInfo.DatiAggiuntivi.ProvinciaNascita : null,
                    BusinessName = (customerInfo.Anagrafica.IDTipoUtenteAnagrafica == 3 || customerInfo.Anagrafica.IDTipoUtenteAnagrafica == 4 || customerInfo.Anagrafica.IDTipoUtenteAnagrafica == null) ? customerInfo.Anagrafica.CognomeRs : null,
                    CompanyRif = null,
                    Gender = customerInfo.DatiAggiuntivi != null ? customerInfo.DatiAggiuntivi.Sesso.ToString() : null,
                    MobilePhoneNumber = customerInfo.Anagrafica.Cell,
                    Nationality = customerInfo.Anagrafica.Stato,
                    VatNumberRif = null, 
                    UserTypeIdIn = customerInfo.Anagrafica.IDTipoUtenteAnagrafica ?? 0,                    
                };

                return invoiceData;
            }

            return null;
        }

        public static int? GetUserIDByUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("Username cannot be null or empty");

            var arr = username.Split('-');

            if (arr.Length != 2)
                throw new ArgumentException("Not valid username");

            int? userId = arr[1].ToIntNull();

            if (!userId.HasValue)
                throw new Exception("Unable to parse userid");

            userId -= 1000;

            return userId;
        }

        public static string GetCompanyPrefixCodeByUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("Username cannot be null or empty");

            var arr = username.Split('-');

            if (arr.Length != 2)
                throw new ArgumentException("Not valid username");

            var prefixCode = arr[0];

            return prefixCode;
        }

        public static string GetCultureCode(string communicationLanguageIsoCode)
        {
            string cultureCode = CultureInfo.GetCultureInfoByIetfLanguageTag(communicationLanguageIsoCode).TextInfo.CultureName;
            if (cultureCode == "en-US")
                cultureCode = "en-GB"; //Force GB culture

            return cultureCode;
        }

        /// <summary>
        /// Return a list of delivery data from a string like email@address1.com;email@address2.com;...
        /// </summary>                
        public static List<DTO.PostDeliveryData> BuildEmailDeliveryData(string emailsAsString, string sender = null)
        {
            string[] emails = null;

            emails = emailsAsString.Split(';');                        

            return emails
                .Where(email => !string.IsNullOrEmpty(email))
                .Select(email =>
                    new DTO.PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = email.Trim(),
                        ID = Guid.NewGuid(),
                        Sender = sender
                    }
                ).ToList();
        }
    }
}
