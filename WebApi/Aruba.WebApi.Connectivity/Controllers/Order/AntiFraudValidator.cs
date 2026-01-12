using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers
{
    public class FiberNewPurchaseAntiFraudValidator
    {
        private static readonly int SameAddressGracePeriodMonths = ConfigurationManager.AppSettings.Get("Fiber.AntiFraud.SameAddressGracePeriodMonths").ToInt(12);

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly CUST_ReadModelInterface custReadModelInterface;

        public FiberNewPurchaseAntiFraudValidator(DELIVERY_ReadModelInterface deliveryReadModelInterface, CUST_ReadModelInterface custReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.custReadModelInterface = custReadModelInterface;
        }

        public ValidationResult Validate(ValidationRequest request)
        {
            ReadModel.Anagrafica customerData = custReadModelInterface.GetAnagraficaByIDAnagrafica(request.CustomerId);
            List<ReadModel.Enums.FiberServiceCustomerFlag> customerFlags = deliveryReadModelInterface.GetFiberServiceCustomerFlags(
                customerId: customerData.IDAnagrafica,
                vatNumber: NormalizedIdentifier(customerData.PartitaIva),
                fiscalCode: NormalizedIdentifier(customerData.CodiceFiscale));

            if (customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.AntiFraudNewPurchaseForbidden)
                && !customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.AntiFraudNewPurchaseAllowed))
            {
                return ValidationResult.CustomerBanned;
            }

            if (!customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.AntiFraudSameAddressGracePeriodDisabled))
            {
                if (customerFlags.Contains(ReadModel.Enums.FiberServiceCustomerFlag.AntiFraudSameAddressGracePeriodViolated))
                {
                    return ValidationResult.SameAddressGracePeriodViolated;
                }

                List<ReadModel.FiberServiceAntiFraudServiceData> customerServices = deliveryReadModelInterface.GetFiberServiceAntiFraudServices(customerData.IDAnagrafica);

                DateTime gracePeriodEndDate = DateTime.Today.AddMonths(-SameAddressGracePeriodMonths);
                if (customerServices.Any(service => IsSameActivationAddress(service, request) && service.DeactivationRequestedOnUtc.HasValue && service.DeactivationRequestedOnUtc.Value.ToLocalTime().Date >= gracePeriodEndDate))
                {
                    return ValidationResult.SameAddressGracePeriodViolated;
                }
            }

            return ValidationResult.Ok;
        }

        private static bool IsSameActivationAddress(ReadModel.FiberServiceAntiFraudServiceData service, ValidationRequest request)
        {
            if ((int)request.Provider == (int)service.Provider)
            {
                switch (service.Provider)
                {
                    case ReadModel.Enums.FiberServiceProvider.OpenFiber:
                        return !string.IsNullOrWhiteSpace(request.ActivationBuildingId) && !string.IsNullOrWhiteSpace(service.ActivationBuildingId) && string.Equals(request.ActivationBuildingId.Trim(), service.ActivationBuildingId.Trim(), StringComparison.InvariantCultureIgnoreCase);

                    default:
                        return request.ActivationEgonAddressNumberId.HasValue && service.ActivationEgonAddressNumberId.HasValue && request.ActivationEgonAddressNumberId == service.ActivationEgonAddressNumberId;
                }
            }

            return false;
        }

        private static string NormalizedIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            string normalizedValue = Regex.Replace(value, @"\s+", ""); // since identifiers stored in DB are a bit messy, our safest bet on normalizing them for comparison is just to strip all whitespaces

            return normalizedValue.Length > 0
                ? normalizedValue
                : null;
        }

        public class ValidationRequest
        {
            public int CustomerId { get; set; }
            public DTO.Enums.FiberServiceProvider Provider { get; set; }
            public string ActivationBuildingId { get; set; }
            public long? ActivationEgonAddressNumberId { get; set; }
        }

        public enum ValidationResult
        {
            Ok,
            CustomerBanned,
            SameAddressGracePeriodViolated
        }
    }
}