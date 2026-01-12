using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Cloud.Controllers.SchedaProduct
{
    public class SchedaProductController : ApiControllerBase
    {
        /// <summary>
        /// Returns the list of scheda products
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<List<ReadModel.SchedaProduct>> GetSchedaProductList()
        {
            var response = new ApiResponse<List<ReadModel.SchedaProduct>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var validator = new SchedaProductValidators(this);
                validator.Validate(SchedaProductOperationType.Get, null);

                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetSchedaProductList();
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                return
                    new ApiResponse<List<ReadModel.SchedaProduct>>(ex.MessageCode);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<List<ReadModel.SchedaProduct>>(
                        MessageCodesCloud.ERR_CLOUD_GET_SCHEDA_PRODUCTS.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<int> InsertSchedaProduct([FromBody] DTO.SchedaProduct schedaProduct)
        {
            ApiResponse<int> response;

            try
            {
                var validator = new SchedaProductValidators(this);
                validator.Validate(SchedaProductOperationType.Insert, schedaProduct);

                response = ExecuteWorkflow<DTO.SchedaProduct, int>(schedaProduct);
            }
            catch (WorkflowOperationException ex)
            {
                return
                    new ApiResponse<int>(ex.MessageCode);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<int>(
                        MessageCodesCloud.ERR_CLOUD_POST_SCHEDA_PRODUCT.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse UpdateSchedaProduct(DTO.SchedaProduct schedaProduct)
        {
            ApiResponse<bool> response;

            try
            {
                var validator = new SchedaProductValidators(this);
                validator.Validate(SchedaProductOperationType.Update, schedaProduct);

                response = ExecuteWorkflow<DTO.SchedaProduct, bool>(schedaProduct);
            }
            catch (WorkflowOperationException ex)
            {
                return
                    new ApiResponse<bool>(ex.MessageCode);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CLOUD_PUT_SCHEDA_PRODUCT.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse DeleteSchedaProduct([FromBody] DTO.SchedaProduct schedaProduct)
        {
            ApiResponse<bool> response;
            try
            {
                var validator = new SchedaProductValidators(this);
                validator.Validate(SchedaProductOperationType.Delete, schedaProduct);

                response = ExecuteWorkflow<DTO.SchedaProduct, bool>(schedaProduct);
            }
            catch (WorkflowOperationException ex)
            {
                return
                    new ApiResponse<bool>(ex.MessageCode);
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CLOUD_DELETE_SCHEDA_PRODUCT.AddPar(UserContext.UserID))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }
            return response;
        }
    }
}