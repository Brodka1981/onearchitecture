using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Order
{
    public class CustomerAccessList
    {
        private static readonly string[] PartitaIvaBlacklist = (ConfigurationManager.AppSettings.Get("Fiber.Order.PartitaIvaBlacklist") ?? string.Empty)
            .Split(';')
            .Select(NormalizePartitaIva)
            .Where(piva => piva != null)
            .ToArray();

        public bool IsAllowed(ReadModel.Anagrafica customerData)
        {
            if (!string.IsNullOrWhiteSpace(customerData.PartitaIva))
            {
                string normalizedPiva = NormalizePartitaIva(customerData.PartitaIva);

                if (normalizedPiva != null && PartitaIvaBlacklist.Contains(normalizedPiva, StringComparer.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        private static string NormalizePartitaIva(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            string normalizedValue = Regex.Replace(value, @"\s+", ""); // since PIVAs stored in DB are a bit messy, our safest bet on normalizing them for comparison is just to strip all whitespaces

            return normalizedValue.Length > 0
                ? normalizedValue
                : null;
        }
    }
}