using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;


// ReSharper disable once CheckNamespace
namespace Aruba.Workflow.Cloud
{
    public class OpReactivateSuspendedOrdersCloud : OperationBase<ReactivateCloudOrders, ActivateCloudOrdersResult, NullWorkflowOperationValidator<ReactivateCloudOrders>>
    {
        private TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OpReactivateSuspendedOrdersCloud(ReactivateCloudOrders parameter) : base(parameter)
        {
            
        }

        public override void Reverse() { }

        public override void Run()
        {
            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);

            Result = new ActivateCloudOrdersResult();
            // the returned ienumerable can be here materialized since it's coming from a sp
            // this will prevent any possible further execution
            var cloudModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            var suspendedOrdersResult = cloudModelInterface.GetOrdersIntranet(
                orderId: null,
                serviceStatus: null,
                paymentStatus: null,
                fromDate: null,
                toDate: null,
                login: null,
                name: null,
                surname: null,
                businessName: null,
                vatNumber: null,
                email: null,
                taxCode: null,
                userId: null,
                account: null,
                country: null,
                voucherCode: null,
                orderStatus: (int)CloudRechargeStatus.Suspended,
                isFirstOrder: null,
                orderType: null,
                companyId: null,
                salesArea: null,
                isAutoRecharge: null,
                currentPage: 1,
                pageSize: this.Parameter.NumberOfOrders,
                userIds: null
                );

            List <IntranetOrder> suspendedOrders = null;

            if (suspendedOrdersResult != null)
            {
                suspendedOrders = suspendedOrdersResult.IntranetOrderList;
            }

            // Find cloud users in active status   
            if (suspendedOrders == null || !suspendedOrders.Any())
                return;

            var users = suspendedOrders.Where(x => x.UserID.HasValue).Select(x => x.UserID.Value).ToArray();

            if (!users.Any())
                return;

            // if any, their orders will not be processed and marked as suspended
            var cloudUsers = _technoCloudModelInterface.GetCloudUsers(new[] { 1, 3 }, users);

            if (!cloudUsers.Any())
                return;

            var ordersToReactivate = suspendedOrders.Where(x => x.IdItems.HasValue && x.UserID.HasValue).Where(x => cloudUsers.Where(cu => cu.Status == CloudUserStatus.Active).Select(au => au.ID).Contains(x.UserID.Value) && x.IDPagamento > 0).ToList();

            ordersToReactivate.ForEach(o =>
            {
                // ReSharper disable once PossibleInvalidOperationException o.IdItems.Value checked below
                _technoCloudModelInterface.SetCloudRechargeStatus(o.IdItems.Value, (int)CloudRechargeStatus.Validated);
            });

            var ordersToCancel = suspendedOrders.Where(x => x.IdItems.HasValue && x.UserID.HasValue).Where(x => cloudUsers.Where(cu => cu.Status == CloudUserStatus.Deleted).Select(au => au.ID).Contains(x.UserID.Value) && x.IDPagamento <= 0).ToList();

            ordersToCancel.ForEach(o =>
            {
                // ReSharper disable once PossibleInvalidOperationException o.IdItems.Value checked below
                _technoCloudModelInterface.SetCloudRechargeStatus(o.IdItems.Value, (int)CloudRechargeStatus.Cancelled);
            });

        }
    }
}