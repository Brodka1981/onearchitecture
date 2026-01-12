using Aruba.Business.ReadModel.ReverseDNS;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.ReadModel
{
    public class WebApiInterface
    {
        ApiRequest _apiRequest;
        public WebApiInterface()
        {
        }

        public WebApiInterface(ApiRequest apiRequest)
        {
            _apiRequest = apiRequest;
        }

        internal ApiResponse<List<ReverseDNSResult>> GetReverseDnsItems(string ipAddresses)
        {
            return
                    new WebApiCaller(WebApiCaller.enWebApiUrlType.DNS)
                        .CallWebApiGet<List<ReverseDNSResult>>(_apiRequest, "ReverseDNS", "GetReverseDNSByIps",
                            string.Format("ipaddresses={0}", ipAddresses));
        }

		internal ApiResponse<bool> PostSetReverseDNS(DTO.ReverseDNS.SetReverseDNSInternal value)
		{
			ApiRequest<DTO.ReverseDNS.SetReverseDNSInternal> apiRequest = new ApiRequest<DTO.ReverseDNS.SetReverseDNSInternal>(_apiRequest);
			apiRequest.Body = value;

			return 
				new WebApiCaller(WebApiCaller.enWebApiUrlType.DNS)
					.CallWebApiPost<DTO.ReverseDNS.SetReverseDNSInternal, bool>(apiRequest, "ReverseDNS", "PostSetReverseDNS");
		}
	}
}