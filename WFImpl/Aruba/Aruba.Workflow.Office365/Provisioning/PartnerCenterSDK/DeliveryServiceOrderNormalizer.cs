using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK
{
    public class DeliveryServiceOrderNormalizer
    {
        private readonly IEnumerable<Func<string, string>> normalizers;
        private static readonly Func<string, string> truncateAt = (string s) => string.IsNullOrEmpty(s) || s.Length <= 64 ? s : $"{s.Substring(0, 61)}..";

        private DeliveryServiceOrderNormalizer(IEnumerable<Func<string, string>> normalizers)
        {
            this.normalizers = normalizers;
        }

        public string Normalize(string s)
        {
            return NormalizeStringPipeline(s, normalizers);
        }

        public static DeliveryServiceOrderNormalizer GenericStringLengthNormalizer()
        {
            return new DeliveryServiceOrderNormalizer(new Func<string, string>[] {truncateAt});
        }

        public static DeliveryServiceOrderNormalizer BusinessNameNormalizer(DeliveryServiceOrder order)
        {
            Func<string, string> nullOrWhiteSpace = (string s) => 
            string.IsNullOrWhiteSpace(s) ? string.Format("{0} {1}", order.CustomerFirstName, order.CustomerLastNameOrBusinessName).ToUpper() : s;
            return new DeliveryServiceOrderNormalizer(new Func<string, string>[] { nullOrWhiteSpace, truncateAt});
        }

        private static string NormalizeStringPipeline(string value, IEnumerable<Func<string, string>> normalizers)
        {
            foreach (var n in normalizers)
            {
                value = n(value);
            }
            return value;
        }

    }
}
