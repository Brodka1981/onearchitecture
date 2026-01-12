using System;
using Aruba.Business.ReadModel;

namespace Aruba.Business.Entities.Mapping.Customer
{
    public class CustomerOperations
    {
        private static DateTime _fakeDate =  new DateTime(1800, 1, 1);

        public static AnagraficaDatiAggiuntivi CreateFakeCustomerAdditionalData()
        {
            return new AnagraficaDatiAggiuntivi
            {
                DataNascita = _fakeDate,
                ComuneNascita = string.Empty,
                StatoNascita = string.Empty,
                ProvinciaNascita = string.Empty,
                IDAnagraficaDocumenti = 0,
                NumeroDocumento = string.Empty,
                EnteRilascioDocumento = string.Empty,
                DataRilascioDocumento = _fakeDate
            };
        }

        public static void ClearFakeCustomerAdditionalData(CustomerInfoContactData contactData)
        {
            if(contactData == null)
                return;

            if(contactData.BirthDate.HasValue && (contactData.BirthDate == _fakeDate))
                contactData.BirthDate = null;

            if(contactData.BirthCity == string.Empty)
                contactData.BirthCity = null;
                
            if(contactData.BirthCityCode == string.Empty)
                contactData.BirthCityCode = null;

            if(contactData.BirthCountryCode == string.Empty)
                contactData.BirthCountryCode = null;
               
            if(contactData.BirthProvinceCode == string.Empty)
                contactData.BirthProvinceCode = null;
        }
    }
}
