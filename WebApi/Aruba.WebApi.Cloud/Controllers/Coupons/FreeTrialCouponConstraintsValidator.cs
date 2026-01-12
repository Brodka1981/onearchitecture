using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.Coupons.Helpers;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.WebApi.Cloud.Controllers.Coupons
{
    public class FreeTrialCouponConstraintsValidator : ApiControllerValidatorBase<IEnumerable<ReadModel.CloudComputing>>
    {
        public FreeTrialCouponConstraintsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(IEnumerable<ReadModel.CloudComputing> cloudComputingList)
        {
            if (cloudComputingList.Any() && ValidatorHelpers.userHasActiveService(cloudComputingList))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINT_ACTIVE_SERVICE);
            }

            int inactivityMonths = 6;
            int.TryParse(ConfigurationManager.AppSettings["ElapsedInactivityMonthsBeforeCouponCanBeUsed"], out inactivityMonths);
            if (cloudComputingList.Any() && ValidatorHelpers.userHasInactiveServicesForLessThan(inactivityMonths, cloudComputingList))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_FREETRIAL_CONSTRAINTS_INACTIVITY_MONTHS);
            }
        }
    }
}