using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class VoiceProvisioningContext
    {
        public DateTime ProcessingDateUtc { get; }

        public FiberService FiberService { get; }
        public FiberServiceAdditionalService FiberServiceVoiceAdditionalService { get; }
        public FiberServiceVoice FiberServiceVoice { get; }
        public FiberServiceVoiceProfile FiberServiceVoiceProfile { get; set; }
        public CustomerInfoContactData CustomerInfoContactData { get; }
        public FiberServiceWorkOrder WorkOrder { get; }

        public string PhonePrefix { get; }
        public MNUserInfoResult MessageNetUserInfo { get; }

        public IntegrationHelper IntegrationHelper { get; }
        public FiberOrderFactory FiberOrderFactory { get; }

        public VoiceProvisioningContext(FiberService fiberService, FiberServiceAdditionalService fiberServiceVoiceAdditionalService,
            FiberServiceVoice fiberServiceVoice, FiberServiceVoiceProfile fiberServiceVoiceProfile,
            CustomerInfoContactData customerInfoContactData, FiberServiceWorkOrder workOrder,
            string phonePrefix, MNUserInfoResult messageNetUserInfo, IntegrationHelper integrationHelper, FiberOrderFactory fiberOrderFactory)
        {
            ProcessingDateUtc = DateTime.UtcNow;

            FiberService = fiberService;
            FiberServiceVoiceAdditionalService = fiberServiceVoiceAdditionalService;
            FiberServiceVoice = fiberServiceVoice;
            FiberServiceVoiceProfile = fiberServiceVoiceProfile;
            CustomerInfoContactData = customerInfoContactData;
            WorkOrder = workOrder;

            PhonePrefix = phonePrefix;
            MessageNetUserInfo = messageNetUserInfo;

            IntegrationHelper = integrationHelper;
            FiberOrderFactory = fiberOrderFactory;
        }

        public bool IsVoiceFromCart => FiberServiceVoice.RequestedFrom == ReadModel.Enums.TypologyRequestedFrom.Carrello;
        public bool IsVoiceMigration => FiberServiceVoice.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration;
        public bool IsDataMigration => FiberService.ActivationType.IsMigration();

        public int ServiceId => FiberService.ServiceID;
        public int WorkOrderId => WorkOrder.WorkOrderId;
        public string MNUserId => FiberServiceVoice.MessageNetUserId;
        public string MNUri => FiberServiceVoice.MessageNetUri;
        public MNUriInfo MessageNetUriInfo => MessageNetUserInfo?.Uris?.FirstOrDefault(x => x.Uri == FiberServiceVoice.MessageNetUri);
    }
}
