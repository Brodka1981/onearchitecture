using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Notifications.Private.Models.CBA_Enums
{     

    public enum Provider
    {
        CBA,
        SELLA,
        PAYPAL,
    }

    public enum Device
    {
        ACCOUNT,
        CREDITCARD,
        CARDCBA,
        SEPADD,
    }

    // remarks: Currencies with min exchange value < 0.01 are incompatible
    public enum Currency
    {
        DOLLAR,
        POUND,
        EURO,
    }
}
