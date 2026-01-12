using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.XboxGamePass.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.XboxGamePass
{
    public class FiberXboxGamePassController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberXboxGamePassVoucherResult> GetVouchers([FromUri] DTO.FiberXboxGamePassVoucherParameters parameters)
        {
            var response = new ApiResponse<ReadModel.FiberXboxGamePassVoucherResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                if (IsCustomer)
                {
                    if (!parameters.ServiceId.HasValue) return response;

                    ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(parameters.ServiceId.Value);
                    if (serviceOwnership == null || UserContext.UserName != serviceOwnership.Login) return response;
                }

                response.Body = deliveryReadModelInterface.GetFiberXboxGamePassVouchers(
                    serviceId: parameters.ServiceId,
                    ofResourceId: parameters.OfResourceId,
                    serialNumber: parameters.SerialNumber,
                    voucherStatus: parameters.VoucherStatus,
                    includeNotActiveFibers: parameters.IncludeNotActiveFibers,
                    sortBy: parameters.SortBy,
                    sortMode: parameters.SortMode,
                    currentPage: parameters.CurrentPage,
                    pageSize: parameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_GETVOUCHERS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberXboxGamePassVoucher> GetCurrentVoucher(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberXboxGamePassVoucher>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.FiberXboxGamePassVoucher currentVoucher = null;

                ReadModel.FiberServiceOwnership serviceOwnership = deliveryReadModelInterface.GetFiberServiceOwnership(serviceId);
                if (serviceOwnership != null && UserContext.UserName == serviceOwnership.Login)
                {
                    currentVoucher = deliveryReadModelInterface.GetFiberXboxGamePassVouchers(serviceId: serviceId, includeNotActiveFibers: true, sortBy: "RequestedOnUtc", sortMode: "DESC", currentPage: 1, pageSize: 1).Vouchers.SingleOrDefault();
                    if (currentVoucher != null)
                    {
                        ReadModel.FiberOrderInfo order = technoServReadModelInterface.GetFiberOrderInfo(currentVoucher.OrderId);

                        if (currentVoucher.IsProcessed && (order.IsPaid || currentVoucher.VoucherStatus == ReadModel.Enums.FiberXboxGamePassVoucherStatus.Revoked))
                        {
                            currentVoucher = null;
                        }

                        if (currentVoucher?.VoucherStatus == ReadModel.Enums.FiberXboxGamePassVoucherStatus.WaitingForPayment && (order.IsPaid || order.IsSddPaymentInProgress))
                        {
                            currentVoucher.VoucherStatus = ReadModel.Enums.FiberXboxGamePassVoucherStatus.Generating;
                        }
                    }
                }

                response.Body = currentVoucher;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_GETCURRENTVOUCHER_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.OrderFiberXboxGamePassVoucherResult> OrderVoucher([FromBody] DTO.OrderFiberXboxGamePassVoucherRequest request)
        {
            return ExecuteWorkflow<DTO.OrderFiberXboxGamePassVoucherRequest, ReadModel.OrderFiberXboxGamePassVoucherResult>(request, new OrderVoucherValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.RevokeFiberXboxGamePassVoucherResult> RevokeVoucher([FromBody] DTO.RevokeFiberXboxGamePassVoucherRequest request)
        {
            return ExecuteWorkflow<DTO.RevokeFiberXboxGamePassVoucherRequest, ReadModel.RevokeFiberXboxGamePassVoucherResult>(request, new RevokeVoucherValidator(this));
        }
    }
}