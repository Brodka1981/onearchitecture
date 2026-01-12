using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ReadModel = Aruba.Business.ReadModel;
using System.Web.Mvc;

namespace Aruba.WebApi.Cloud.Controllers.Coupons.Helpers
{
    public class ValidatorHelpers
    {
        ///Spostare in comune
        public static bool userHasActiveService(IEnumerable<ReadModel.CloudComputing> cloudComputingList)
        {
            var userHasActiveService = cloudComputingList.Where(c => c.ServiceState == CloudServiceState.Active || c.ServiceState == CloudServiceState.InActivation).Any();

            return userHasActiveService;
        }

        public static bool userHasInactiveServicesForLessThan(int months, IEnumerable<ReadModel.CloudComputing> cloudComputingList)
        {
            var latestCloudComputing = cloudComputingList.FirstOrDefault(c => c.IDCloudComputing == cloudComputingList.Max(cc => cc.IDCloudComputing));

            var latestCloudComputingIsDeactivated = latestCloudComputing?.DeactivationDate.HasValue ?? false;

            return latestCloudComputingIsDeactivated && latestCloudComputing.DeactivationDate.Value.AddMonths(months) > DateTime.Now;
        }
    }
}
