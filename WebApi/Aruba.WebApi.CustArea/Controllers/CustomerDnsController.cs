using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.CustArea.Controllers
{
    public class CustomerDnsController : ApiControllerBase
    {
        public ApiResponse<ReadModel.IPAddressInfoResult> GetReversDNS(int? serviceTypeID = null, int? serverID = null, string nameIpAddress = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.IPAddressInfoResult>() { Success = false };

            try
            {                                
                var readModel = new CUST_ReadModelInterface(UserContext);
                response.Body = readModel.GetIPAddressListForReversDNS(Helper.GetApiRequest(), UserContext.UserName, serviceTypeID, serverID, nameIpAddress, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.IPAddressInfoResult>(MessageCodesReverseDns.ERR_REVERSE_GET_REVERSE_DNS_LIST)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
		}

		/// <summary>
		/// Sets specified Reverse DNS record on Server DNS.
		/// </summary>
		/// <param name="value">
		/// IPAddressID: the IP Address ID for wich has request the Reverse DNS;
		/// Hosts: list of hosts to be associated.
		/// </param>
		/// <returns></returns>
		public ApiResponse<bool> PostSetReverseDNS([FromBody] DTO.ReverseDNS.RDnsUpdateModel value)
		{
            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                return readModel.SetReverseDNS(Helper.GetApiRequest(), UserContext.UserName, value.IPAddressID, value.Hosts);
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesReverseDns.ERR_REVERSE_DNS_SET_REVERSE_DNS)
                {
                    ExceptionMessage = e.ToString()
                };
            }            
		}

        public ApiResponse<bool> PostMyDatacenterSetReverseDNS([FromBody] DTO.ReverseDNS.MyDatacenterRDnsUpdate value)
        {
            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                return readModel.SetMyDatacenterReverseDNS(Helper.GetApiRequest(), UserContext.UserName, value.IPAddressID, value.Hosts, value.CustomName);
            }
            catch (Exception e)
            {
                return new ApiResponse<bool>(MessageCodesReverseDns.ERR_REVERSE_DNS_SET_REVERSE_DNS)
                {
                    ExceptionMessage = e.ToString()
                };
            }
        }


        public ApiResponse<ReadModel.IPAddressDetailInfo> GetReversDNSDetails(int ipAddressID)
		{
			var response = new ApiResponse<ReadModel.IPAddressDetailInfo>() { Success = false };

			try
			{
				var readModel = new CUST_ReadModelInterface(UserContext);
				response.Body = readModel.GetIPAddressDetail(Helper.GetApiRequest(), UserContext.UserName, ipAddressID);
				response.Success = true;
			}
			catch (UnauthorizedAccessException ex)
			{
				return new ApiResponse<ReadModel.IPAddressDetailInfo>(MessageCodeAuth.ACCESS_FORBIDDEN)
				{
					ExceptionMessage = ex.ToString(),
				};
			}
			catch (Exception e)
			{
				return new ApiResponse<ReadModel.IPAddressDetailInfo>(MessageCodesReverseDns.ERR_REVERSE_GET_REVERSE_DNS_DETAIL)
				{
					ExceptionMessage = e.ToString()
				};
			}

			return response;
		}

        public ApiResponse<ReadModel.MyDatacenterIPAddressResult> GetMyDatacenterReverseDNS(int serviceTypeID, int serviceID, string searchString = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.MyDatacenterIPAddressResult>() { Success = false };

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                if (UserContext.IDAnagraficaTechnorail.HasValue)
                {
                    if (typeof(DTO.Enums.MyDatacenterModuleType).IsEnumDefined(serviceTypeID))
                    {
                        DTO.Enums.MyDatacenterModuleType serviceType = (DTO.Enums.MyDatacenterModuleType)serviceTypeID;
                        response.Body = readModel. GetMyDatacenterServiceIPsForReverseDNS(Helper.GetApiRequest(), UserContext.IDLoginTechnorail.Value, serviceType, serviceID, searchString, currentPage, pageSize, sortBy, sortMode);
                        response.Success = true;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.SET_MYDC_SERVICETYPE_NOT_VALID);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
                }

            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.MyDatacenterIPAddressResult>(MessageCodesReverseDns.ERR_REVERSE_GET_REVERSE_DNS_LIST)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

    }
}