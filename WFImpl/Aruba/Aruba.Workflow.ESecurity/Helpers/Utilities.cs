using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.ESecurity
{
    public static class Utilities
    {
        public class GetSubConsOrdDetailsResult
        {
            public string Description { get; set; }
            public int Duration { get; set; }
            public decimal Total { get; set; }

        }

        public static decimal VatValuePrice(decimal price)
        {
            decimal vatValue = Convert.ToDecimal(ConfigurationManager.AppSettings["ESecurity.VatRate"]);
            decimal vatValuePrice = price * (1 + vatValue / 100);
            return Math.Round(vatValuePrice, 2);
        }

        public static List<GetSubConsOrdDetailsResult> GetSubConsOrdDetails(List<ESecurityOrderItemInternal> input)
        {
            List<GetSubConsOrdDetailsResult> result = new List<GetSubConsOrdDetailsResult>();

            input.OrderBy(i => i.SaleTypeID).GroupBy(i => i.SaleTypeID).ToList().ForEach(g =>
            {
                switch ((SaleTypes)g.Key.GetValueOrDefault())
                {
                    case SaleTypes.FirstOrder:
                        result.Add(new GetSubConsOrdDetailsResult()
                        {
                            Description = "DocFly - Conservazione Sostitutiva",
                            Duration = g.Max(i => i.Duration.GetValueOrDefault()) / 12,
                            Total = g.Sum(i => i.Price.GetValueOrDefault(0))
                        });
                        break;

                    case SaleTypes.Renew:
                        var renewDuration = g.First(i => i.Duration.HasValue).Duration.Value / 12;

                        result.Add(new GetSubConsOrdDetailsResult()
                        {
                            Description = "Rinnovo DocFly - Conservazione Sostitutiva",
                            Duration = renewDuration,
                            Total = g.Sum(i => i.Price.GetValueOrDefault(0))
                        });
                        break;

                    case SaleTypes.UpgradeDowngrade:
                        var upgradeDuration = g.First(i => i.Duration.HasValue).Duration.Value / 12;

                        result.Add(new GetSubConsOrdDetailsResult()
                        {
                            Description = "Aumento Spazio",
                            Duration = upgradeDuration,
                            Total = g.Sum(i => i.Price.GetValueOrDefault(0))
                        });
                        break;

                    default:
                        throw new NotSupportedException("Sale type not supported.");
                }
            });

            return result;
        }

        public static bool IsEmpty<T>(this IEnumerable<T> source)
        {
            return source == null || !source.Any();
        }

        public static bool IsNotEmpty<T>(this IEnumerable<T> source)
        {
            return source != null && source.Any();
        }

    }
}
