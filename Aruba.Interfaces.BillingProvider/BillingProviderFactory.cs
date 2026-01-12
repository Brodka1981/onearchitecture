using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Interfaces.BillingProvider
{
    public static class BillingProviderFactory
    {
        public static IBillingProvider Create_BillingProvider(string companyCode)
        {
            CUST_ReadModelInterface readModel = new CUST_ReadModelInterface(null);
            string providerName = readModel.GetCompanyBillingProviderType(companyCode);
            var billingProviderType  = Type.GetType(providerName, true);
            return (IBillingProvider)Activator.CreateInstance(billingProviderType);
        }
    }
}
