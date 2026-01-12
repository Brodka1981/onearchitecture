using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public class ServiceProvisioningLock
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private int? lockedServiceId;
        private int? lockId;

        public ServiceProvisioningLock(DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
        }

        public int? AcquiredLockId => lockId;

        public void Set(int serviceId)
        {
            lockId = deliveryModelInterface.SetFiberServiceProvisioningLock(serviceId, OpenFiberProvisioningConstants.ProvisioningLockTimeoutSec);
            if (!lockId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROCESSINGINPROGRESS);
            }

            lockedServiceId = serviceId;
        }

        public void Release()
        {
            if (!lockId.HasValue) return;

            try
            {
                deliveryModelInterface.SetFiberServiceProvisioningLockFree(lockedServiceId.Value, lockId.Value);
            }
            catch
            {
                // do nothing - lock will be released automatically after timeout
            }

            lockedServiceId = null;
            lockId = null;
        }

        public void Release(int serviceId, int lockId)
        {
            lockedServiceId = serviceId;
            this.lockId = lockId;

            Release();
        }
    }

    public class MigrationProvisioningLock
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private int? lockedMigrationId;
        private int? lockId;

        public MigrationProvisioningLock(DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
        }

        public void Set(int migrationId)
        {
            lockId = deliveryModelInterface.SetFiberServiceMigrationProvisioningLock(migrationId, OpenFiberProvisioningConstants.ProvisioningLockTimeoutSec);
            if (!lockId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_PROCESSINGINPROGRESS);
            }

            lockedMigrationId = migrationId;
        }

        public void Release()
        {
            if (!lockId.HasValue) return;

            try
            {
                deliveryModelInterface.SetFiberServiceMigrationProvisioningLockFree(lockedMigrationId.Value, lockId.Value);
            }
            catch
            {
                // do nothing - lock will be released automatically after timeout
            }

            lockedMigrationId = null;
            lockId = null;
        }
    }
}