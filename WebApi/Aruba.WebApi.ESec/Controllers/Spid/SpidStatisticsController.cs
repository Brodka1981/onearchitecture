using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class SpidStatisticsController : ApiControllerBase
    {
        public ApiResponse<List<SpidStatisticheResult>> GetSpidOrderStatistics(DateTime startDate, DateTime endDate)
        {
            var response = new ApiResponse<List<SpidStatisticheResult>> {Success = false};

            try
            {
                TECHNO_PEC_ReadModelInterface technoReadOnly = new TECHNO_PEC_ReadModelInterface(UserContext);

                var stats = technoReadOnly.USP_SPID_Statistiche(startDate, endDate);
            
                response.Success = true;
                response.Body = stats;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<SpidStatisticheResult>>(MessageCodesPec.ERR_SPID_ORDER_STATS_NOT_FOUND)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<SpidIdentificationTypeStatisticsResult>> GetSpidIdentificationTypeStatistics(DateTime startDate, DateTime endDate)
        {
            var response = new ApiResponse<List<SpidIdentificationTypeStatisticsResult>> { Success = false };

            try
            {
                DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(UserContext);

                var stats = deliveryReadOnly.GetSpidIdentityTypeStatistics(startDate, endDate);

                response.Success = true;
                response.Body = stats;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<SpidIdentificationTypeStatisticsResult>>(MessageCodesPec.ERR_SPID_IDENTIFICATION_TYPE_STATS_NOT_FOUND)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<SpidAidpOrderStat>> GetSpidAidpOrdersStatistics(DateTime startDate, DateTime endDate)
        {
            var response = new ApiResponse<List<SpidAidpOrderStat>> { Success = false };

            try
            {
                TECHNO_PEC_ReadModelInterface technoReadOnly = new TECHNO_PEC_ReadModelInterface(UserContext);

                var stats = technoReadOnly.USP_SPID_AidpOrdersStatistiche(startDate, endDate);

                response.Success = true;
                response.Body = stats;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<SpidAidpOrderStat>>(MessageCodesPec.ERR_SPID_AIDPSTAT_NOT_FOUND)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<IEnumerable<ConventionData>>GetAllSpidConventions(DateTime? validUntil)
        {
            var response = new ApiResponse<IEnumerable<ConventionData>> { Success = false };

            try
            {
                var commInterface = new COMM_ReadModelInterface(UserContext);
                var endDate = validUntil.HasValue ? validUntil.Value : DateTime.Now;
                var validConventions = commInterface.GetConventionData(null, endDate);
                response.Success = true;
                response.Body = validConventions;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<IEnumerable<ConventionData>>(MessageCodesPec.ERR_SPID_CONVENTIONS_NOT_FOUND)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}
