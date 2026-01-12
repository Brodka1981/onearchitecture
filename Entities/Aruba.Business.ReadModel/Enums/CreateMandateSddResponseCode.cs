using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CreateMandateSddResponseCode
    {
        Succes = 0,
        //iban validation error
        MandateIbanLengh = 100100,
        MandateBlackList = 100101,
        CountryCodeIncorrect = 100103,
        IbanChecksumFailed = 100104,
        IbanGenericFail = 100105,
        IbanDoesNotBelongToTheCustomer = 100121,
        MandateNotAvailableForLegalReasons = 100122,
        //mandate error
        Mandate = 100000,
        CreditorNotFound = 100102,
        //custom error
        FiscalCodeLenght = 900001,
        VatNumberLenght = 900002
    }
}
