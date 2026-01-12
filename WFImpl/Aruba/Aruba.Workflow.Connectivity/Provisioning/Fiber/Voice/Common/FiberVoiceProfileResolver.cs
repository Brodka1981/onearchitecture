using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System.Linq;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class FiberVoiceProfileResolver
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public FiberVoiceProfileResolver(DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
        }

        public FiberServiceVoiceProfile GetDefault()
        {
            return deliveryReadModelInterface.GetFiberServiceVoiceProfiles()
                .FirstOrDefault(x => x.IsDefault);
        }

        public FiberServiceVoiceProfile GetProfileById(int profileId)
        {
            return deliveryReadModelInterface.GetFiberServiceVoiceProfiles()
                .FirstOrDefault(x => x.VoiceProfileId == profileId);
        }

    }
}
