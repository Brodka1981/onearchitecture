using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
//using System.Web.Mvc;

namespace Aruba.WebApi.Cloud.Controllers.C4C
{
    public class C4CController : ApiControllerBase
    {
        /// <summary>
        /// Returns the services changed on the indicated date "ReferenceDate"
        /// </summary>
        /// <param name="referenceDate">Reference date for the request of changes</param>
        /// <param name="pageSize">Number of records per page in pagination (if not specified, no limit)</param>
        /// <param name="pageNum">Pagination page number (1 based, if not specified the default is 1)</param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<CloudC4CGetChangedServicesResponse> GetChangedServices(DateTime referenceDate, int? pageSize = null, int? pageNum = null)
        {
            var response = new ApiResponse<CloudC4CGetChangedServicesResponse>();

            try
            {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                var FlexContr = readModelInterface.GetFlexibleContracts(
                    pageSize: pageSize ?? int.MaxValue,
                    pageNum: !pageNum.HasValue || pageNum.Value == 0 ? 1 : pageNum.Value,
                    userID: null,
                    login: null,
                    creationDateFromUtc: null,
                    creationDateToUtc: null,
                    contractStatusFilter: null,
                    companyCode: null,
                    contractStatusID: (int)Business.DTO.Enums.FlexibleContractStatus.Activated,
                    cloudStatusID: 2,
                    hasMonthlyCommitment: null,
                    hasMonthlyProjection: null);
                
                var contracts = FlexContr.Items.Where(x => x.UserID.HasValue).OrderBy(x => x.UserID).ToList();

                response.Body = readModelInterface.GetChangedServices(referenceDate, contracts);
               
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<CloudC4CGetChangedServicesResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<CloudC4CGetChangedServicesResponse>(MessageCodesCloud.ERR_CLOUD_GET_CHANGEDSERVICES_FAILED)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        /// <summary>
        /// Returns the list of users with information on Commitments
        /// </summary>
        /// <param name="pageSize">Number of records per page in pagination (if not specified, no limit)</param>
        /// <param name="pageNum">Pagination page number (1 based, if not specified the default is 1)</param>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<CloudC4CGetCommitmentsResponse> GetCommitments(int? pageSize = null, int? pageNum = null)
        {
            var response = new ApiResponse<CloudC4CGetCommitmentsResponse>();
            try
            {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                int pn = !pageNum.HasValue || pageNum.Value == 0 ? 1 : pageNum.Value;
                int ps = pageSize ?? int.MaxValue;

                var FlexContr = readModelInterface.GetFlexibleContracts(
                    pageSize: ps,
                    pageNum: pn,
                    userID: null,
                    login: null,
                    creationDateFromUtc: null,
                    creationDateToUtc: null,
                    contractStatusFilter: null,
                    companyCode: null,
                    contractStatusID: (int)Business.DTO.Enums.FlexibleContractStatus.Activated,
                    cloudStatusID: null,
                    hasMonthlyCommitment: true,
                    hasMonthlyProjection: true);
                
                var contracts = FlexContr.Items.Where(x => x.UserID.HasValue).OrderBy(x => x.UserID.Value).ToList();

                var C4CComm = new CloudC4CGetCommitmentsResponse();
                foreach (var x in contracts)
                {
                    C4CComm.Users.Add(new C4CCommUser()
                    {
                        ReferenceDate = x.MonthlyProjectionUpdatedOnUtc.HasValue ?
                        x.MonthlyProjectionUpdatedOnUtc.Value.ToLocalTime().Date.ToString("yyyy-MM-dd") :
                        string.Empty,
                        UserName = x.Username,
                        PIVA = x.PartitaIva,
                        ExpectedCommitment = x.MonthlyCommitment,
                        MonthlyProjection = x.MonthlyProjection,
                    });
                }

                response.Body = C4CComm;

                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<CloudC4CGetCommitmentsResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<CloudC4CGetCommitmentsResponse>(MessageCodesCloud.ERR_CLOUD_GET_COMMITMENTS_FAILED)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }
    }
}
