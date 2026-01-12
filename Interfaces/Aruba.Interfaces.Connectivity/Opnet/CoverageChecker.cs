using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Connectivity.Opnet
{
    public class CoverageChecker
    {
        private static readonly string Fwa5G300TechnologyCode = ConfigurationManager.AppSettings.Get("Fiber.Opnet.ConnectivityProductCode.Fwa5G300")?.Trim() ?? "PN-0301";
        private static readonly string Fwa5G100TechnologyCode = ConfigurationManager.AppSettings.Get("Fiber.Opnet.ConnectivityProductCode.Fwa5G100")?.Trim() ?? "EW";
        private static readonly string Fwa5G100LteTechnologyCode = ConfigurationManager.AppSettings.Get("Fiber.Opnet.ConnectivityProductCode.Fwa5G100Lte")?.Trim() ?? "EW";

        private readonly ApiClient opnetApiClient = new ApiClient();

        public ReadModel.ConnectivityOpnetAddressAvailabilityResult GetAddressAvailability(DTO.ConnectivityOpnetAddressAvailabilityRequest addressData)
        {
            var result = new ReadModel.ConnectivityOpnetAddressAvailabilityResult();

            ApiResult<GpsAddressResult> getAddressGpsResult = opnetApiClient.GetAddressGps(new GpsAddressRequest
            {
                City = addressData.CityName,
                Address = addressData.StreetName,
                AddressNumber = addressData.HouseNumber,
                AddressNumberExtension = addressData.HouseNumberExtension
            });

            getAddressGpsResult.EnsureSuccess();

            ApiResult<GenericCoverageResult> coverageResult = opnetApiClient.CheckGenericCoverage(new GenericCoverageRequest
            {
                AppId = 100,
                Egon = getAddressGpsResult.ResultData.Details.Egon,
                //error from opnet api, the coordinates are inverted
                Longitude = NormalizeGeographicCoordinate(getAddressGpsResult.ResultData.Details.Latitude),
                Latitude = NormalizeGeographicCoordinate(getAddressGpsResult.ResultData.Details.Longitude)
            });

            coverageResult.EnsureSuccess();

            bool isCovered = coverageResult.ResultData.Data.Products.Any();
            if (isCovered)
            {
                result.Is5G300Available = coverageResult.ResultData.Data.Products.Where(w => w.ConnectivityProductCode == Fwa5G300TechnologyCode).Any();
                result.Is5G100Available = coverageResult.ResultData.Data.Products.Where(w => w.ConnectivityProductCode == Fwa5G100TechnologyCode).Any();
                result.Is5G100LteAvailable = coverageResult.ResultData.Data.Products.Where(w => w.ConnectivityProductCode == Fwa5G100LteTechnologyCode).Any();
            }

            return result;
        }

        private string NormalizeGeographicCoordinate(string coordinate)
        {
            return coordinate?.Replace(',', '.');
        }
    }
}