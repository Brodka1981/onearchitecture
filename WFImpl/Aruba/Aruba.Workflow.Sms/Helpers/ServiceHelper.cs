using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Sms
{
    public class ServiceHelper
    {
        
        public static decimal CalculateOrderTotalPrice(int orderId, int itemsId)
        {
            decimal result;

            var serviceManager = new ServiceReferences.ServiceManager();
            using (var service = serviceManager.GetGestionePagamentiService())
            {
                var orderIdStr = orderId.ToString(NumberFormatInfo.InvariantInfo);
                var itemsIdStr = itemsId.ToString(NumberFormatInfo.InvariantInfo);
                var osaIdStr = string.Empty;

                var serviceResult = service.CalcalaImportoServizio(orderIdStr, itemsIdStr, osaIdStr);
                if (!string.IsNullOrWhiteSpace(serviceResult.ErrorDescription))
                    throw new ApplicationException(string.Format("Error in CalcalaImportoServizio{2}Description:{0}{2}Code{1}", serviceResult.ErrorDescription, serviceResult.ErrorNumber, Environment.NewLine));

                var serviceValue = serviceResult.returnValue;
                if (!decimal.TryParse(serviceValue.Replace(',', '.'), NumberStyles.Currency, NumberFormatInfo.InvariantInfo, out result))
                    throw new ApplicationException("Unable to parse CalcalaImportoServizio result:" + serviceValue);
            }

            return result;
        }
    }
}
