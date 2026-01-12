using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Connectivity.Eolo
{
    public class CoverageChecker
    {
        private static readonly string Fwa100TechnologyCode = ConfigurationManager.AppSettings.Get("Fiber.Eolo.TechnologyCodes.Fwa100")?.Trim() ?? "EWG";

        private const string CityMappingsConfigKeyPrefix = "Fiber.Eolo.CoverageCityMappings.";
        private static readonly List<CityMapping> CityMappings = ConfigurationManager.AppSettings.AllKeys
            .Where(key => key.StartsWith(CityMappingsConfigKeyPrefix))
            .Select(key => new CityMapping
            {
                EgonCityName = key.Substring(CityMappingsConfigKeyPrefix.Length).Trim(),
                EoloCityName = ConfigurationManager.AppSettings[key].Trim()
            })
            .ToList();

        private static readonly StringComparer CityMappingsComparer = StringComparer.Create(CultureInfo.GetCultureInfo("it-IT"), ignoreCase: true);

        private readonly ApiClient eoloApiClient = new ApiClient();

        public ReadModel.ConnectivityEoloAddressAvailabilityResult GetAddressAvailability(DTO.ConnectivityEoloAddressAvailabilityRequest addressData)
        {
            var result = new ReadModel.ConnectivityEoloAddressAvailabilityResult();

            ApiResult<GenericCoverageResult> eoloResult = eoloApiClient.CheckGenericCoverage(new GenericCoverageRequest
            {
                ToponymCode = "via", // production version of EOLO API takes toponym from the street name, so we can use this simplification just like Pianeta Fibra does (test version of EOLO API can return coverage KO in such case, but we don't care)
                Address = MapAccents(addressData.StreetName), // EOLO seems to ignore accents in street names, however Pianeta Fibra is performing this mapping so we will do the same to be aligned with them
                AddressNumber = FormatAddressNumber(addressData.HouseNumber, addressData.HouseNumberExtension), // EOLO seems to allow a wide range of number/extension separators so we chose the most obvious one
                City = MapCityName(addressData.CityName), // EOLO expects strict city names and is very picky about accents - see method implementation for details
                PostalCode = addressData.ZipCode,
                DistrictCode = addressData.ProvinceCode
            });

            eoloResult.EnsureSuccess();

            bool isCovered = string.Equals(eoloResult.ResultData.CoverageResult, "OK", StringComparison.InvariantCultureIgnoreCase);
            if (isCovered)
            {
                result.IsFwa100Available = string.Equals(eoloResult.ResultData.EwgData?.EwgResult, "OK", StringComparison.InvariantCultureIgnoreCase) || (eoloResult.ResultData.Technologies?.Contains(Fwa100TechnologyCode, StringComparer.InvariantCultureIgnoreCase) ?? false);
                result.IsFwa200Available = eoloResult.ResultData.EwgData?.IsCoveredBy200 ?? false;
                result.IsFwa300Available = eoloResult.ResultData.EwgData?.IsCoveredBy300 ?? false;
            }

            return result;
        }

        private static string MapCityName(string name)
        {
            // EGON provides city names with ASCII-friendly accents - for example the city of Cantù is returned from EGON as Cantu'
            // EOLO expects city names to contain the proper accents, so Cantù in the above case
            // an attempt to use ASCII-friendly accent (Cantu') or unaccented version (Cantu) will result in a fatal error returned from EOLO

            // for letters [a,i,o,u] we can easily map ASCII-friendly accents into the proper ones
            // accented letter [e] is problematic because it can be è or é
            // because of that we are using a list of custom mappings on which we've put all cities containing é
            // cities not present on the list will be mapped using the simple accent mapping logic

            if (string.IsNullOrWhiteSpace(name)) return name;

            name = name.Trim();

            string mappedCityName = CityMappings.Where(mapping => CityMappingsComparer.Equals(mapping.EgonCityName, name)).Select(mapping => mapping.EoloCityName).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(mappedCityName))
            {
                mappedCityName = MapAccents(name);
            }

            return mappedCityName;
        }

        private static string FormatAddressNumber(string number, string numberExtension) => !string.IsNullOrWhiteSpace(numberExtension) ? $"{number}/{numberExtension}" : number;

        private static string MapAccents(string text) => text?
            .Replace("A'", "À")
            .Replace("a'", "à")
            .Replace("E'", "È") // this is not strictly correct since there's also é, however EOLO doesn't care about it (except when used in a city name), so we can use this simplified logic
            .Replace("e'", "è")
            .Replace("I'", "Ì")
            .Replace("i'", "ì")
            .Replace("O'", "Ò")
            .Replace("o'", "ò")
            .Replace("U'", "Ù")
            .Replace("u'", "ù");

        class CityMapping
        {
            public string EgonCityName { get; set; }
            public string EoloCityName { get; set; }
        }
    }
}