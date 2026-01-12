using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;
using System.Configuration;
using System.Globalization;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public static class ServiceHelper
    {
        public static readonly string SpidDefaultPriceListCode = ConfigurationManager.AppSettings["Spid.DefaultPriceListCode"];
        public static readonly string SubConservationDefaultPriceListCode = ConfigurationManager.AppSettings["SubConservation.DefaultPriceListCode"];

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

        public static int GetDocFlyVersionFromMigrationStatus(this Business.DTO.MigrationStatusResponse migrationStatusResponse)
        {
            if (migrationStatusResponse?.Status == null)
            {
                throw new ApplicationException($"{migrationStatusResponse} is null");
            }

            switch (migrationStatusResponse.Status)
            {
                case (int)MigrationStatus.NOT_FOUND:                 // -1
                case (int)MigrationStatus.USER_COMPLETED:            // 3
                case (int)MigrationStatus.DOCS_NOT_READY:            // 10
                case (int)MigrationStatus.DOCS_READY:                // 11
                case (int)MigrationStatus.DOCS_PROCESSING:           // 12
                case (int)MigrationStatus.DOCS_COMPLETED:            // 13
                case (int)MigrationStatus.DOCS_ERROR:                // 14
                case (int)MigrationStatus.DOCS_QUADRATURA_COMPLETED: // 15
                case (int)MigrationStatus.MIGRAZIONE_COMPLETATA:     // 20
                case (int)MigrationStatus.MIGRAZIONE_RICHIESTA:      // 25        
                    return 3; // DocFly3

                case (int)MigrationStatus.USER_NOT_READY:            // 0        
                    return 2; // DocFly2

                default:
                    // USER_READY = 1,
                    // USER_PROCESSING = 2,
                    // USER_ERROR = 4,
                    // USER_WAITING_FOR_SETTLEMENT = 5,
                    // UNKNOWN = 99,
                    throw new InvalidOperationException($"Migration status {(int)migrationStatusResponse.Status}/{migrationStatusResponse.Status} does not identify a DocFly version");
            }
        }
    }
}
