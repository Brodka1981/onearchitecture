using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public class FiberProvisioningProfileResolver
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public FiberProvisioningProfileResolver(DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
        }

        public FiberServiceProfile GetProfile(
            FiberServiceType fiberType,
            FiberServiceConnectionType connectionType,
            FiberServiceConnectionTypeVariant? connectionTypeVariant,
            string areaCode,
            FiberServiceAdditionalServiceType? extraBandwidthType
        )
        {
            List<FiberServiceProfile> allProfiles = deliveryReadModelInterface.GetFiberServiceProfiles();

            List<FiberServiceProfile> matchingProfiles = allProfiles
                .Where(profile => profile.IsActive
                    && profile.FiberType == fiberType
                    && profile.ConnectionType == connectionType
                    && profile.ConnectionTypeVariant == connectionTypeVariant
                    && profile.AreaCode == areaCode
                    && profile.ExtraBandwidthAdditionalServiceType == extraBandwidthType).ToList();

            return matchingProfiles.Count == 1
                ? matchingProfiles[0]
                : null;
        }

        public FiberServiceProfile GetProfileById(int profileId)
        {
            return deliveryReadModelInterface.GetFiberServiceProfiles()
                .FirstOrDefault(x => x.ProfileId == profileId);
        }

    }
}