using Aruba.Business.ReadModel.CONNECTIVITY.Egon;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Connectivity.Egon
{
    public class EgonServiceProvider : IEgonServiceProvider
    {
        public List<NormalizedAddress> GetNormalizedAddress(string city, string address, string number, string zipCode, string provinceCode)
        {
            var results = new List<NormalizedAddress>();

            try
            {
                var egonClient = new ApiClient();

                ApiResult<NormalizedAddressResponse> normalizedAddressResult = egonClient.GetNormalizedAddress(new NormalizedAddressRequest
                {
                    CountryCode = "ITA",
                    CityName = city,
                    AddressName = address,
                    AddressNumber = number,
                    ProvinceCode = provinceCode,
                    ZipCode = zipCode
                });

                normalizedAddressResult.EnsureSuccess();

                foreach (var result in normalizedAddressResult.ResultData.Results)
                {
                    results.Add(new NormalizedAddress
                    {
                        IstatCode = result.NormalizedData?.IstatCode?.Value
                    });
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EGONAPI_GETNORMALIZEDADDRESSFAILURE, ex);
            }

            return results;
        }
    }
}
