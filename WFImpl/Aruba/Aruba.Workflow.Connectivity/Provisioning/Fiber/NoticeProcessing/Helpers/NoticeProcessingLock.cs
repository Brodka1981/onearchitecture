using Aruba.Interfaces.Model;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers
{
    abstract class NoticeProcessingLock
    {
        private static readonly int? ProcessingInProgressTimeoutSec = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.NoticeProcessing.ProcessingInProgressTimeoutSec").ToIntNull();
        private static readonly int ProcessingInProgressCheckIntervalMs = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.NoticeProcessing.ProcessingInProgressCheckIntervalMs").ToInt(500);
        private const int MaxProcessingInProgressTimeoutSec = 30;
        private const int MaxProcessingInProgressCheckIntervalMs = 30000;

        public static NoticeProcessingLock Create(ReadModel.FiberServiceWorkOrder serviceWorkOrder) => new NoticeProcessingServiceLock(serviceWorkOrder);
        public static NoticeProcessingLock Create(ReadModel.FiberServiceMigration migrationData) => new NoticeProcessingMigrationLock(migrationData);

        protected DELIVERY_ModelInterface deliveryModelInterface;

        private int? lockId;

        public bool? Set(DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;

            if (!CanLock) return null;

            lockId = SetProvisioningLock(OpenFiberProvisioningConstants.ProvisioningLockTimeoutSec);
            if (!lockId.HasValue && ProcessingInProgressTimeoutSec.HasValue)
            {
                int processingInProgressTimeoutSec = Math.Min(ProcessingInProgressTimeoutSec.Value, MaxProcessingInProgressTimeoutSec);
                int processingInProgressCheckIntervalMs = Math.Min(ProcessingInProgressCheckIntervalMs, MaxProcessingInProgressCheckIntervalMs);

                TimeSpan waitLimit = TimeSpan.FromSeconds(processingInProgressTimeoutSec);
                TimeSpan waitInterval = TimeSpan.FromMilliseconds(processingInProgressCheckIntervalMs);
                DateTime waitStart = DateTime.Now;
                TimeSpan waitTime = waitInterval;

                while (!lockId.HasValue && waitTime <= waitLimit)
                {
                    System.Threading.Thread.Sleep(processingInProgressCheckIntervalMs);

                    lockId = SetProvisioningLock(OpenFiberProvisioningConstants.ProvisioningLockTimeoutSec);

                    waitTime = (DateTime.Now - waitStart).Add(waitInterval);
                }
            }

            return lockId.HasValue;
        }

        public void Release()
        {
            if (!lockId.HasValue) return;

            try
            {
                SetProvisioningLockFree(lockId.Value);
            }
            catch
            {
                // do nothing - lock will be released automatically after timeout
            }

            lockId = null;
        }

        protected abstract int? SetProvisioningLock(int lockTimeoutSeconds);
        protected abstract void SetProvisioningLockFree(int lockId);

        public abstract string LockTargetIdentity { get; }
        protected abstract bool CanLock { get; }
    }

    class NoticeProcessingServiceLock : NoticeProcessingLock
    {
        private readonly ReadModel.FiberServiceWorkOrder lockedServiceWorkOrder;

        public NoticeProcessingServiceLock(ReadModel.FiberServiceWorkOrder serviceWorkOrder)
        {
            lockedServiceWorkOrder = serviceWorkOrder;
        }

        protected override bool CanLock => lockedServiceWorkOrder?.ServiceId != null;
        public override string LockTargetIdentity => lockedServiceWorkOrder?.OrderCodeOLO;

        protected override int? SetProvisioningLock(int lockTimeoutSeconds) => deliveryModelInterface.SetFiberServiceProvisioningLock(lockedServiceWorkOrder.ServiceId.Value, lockTimeoutSeconds);

        protected override void SetProvisioningLockFree(int lockId) => deliveryModelInterface.SetFiberServiceProvisioningLockFree(lockedServiceWorkOrder.ServiceId.Value, lockId);
    }

    class NoticeProcessingMigrationLock : NoticeProcessingLock
    {
        private readonly ReadModel.FiberServiceMigration lockedMigrationData;

        public NoticeProcessingMigrationLock(ReadModel.FiberServiceMigration migrationData)
        {
            lockedMigrationData = migrationData;
        }

        protected override bool CanLock => lockedMigrationData != null;
        public override string LockTargetIdentity => lockedMigrationData?.RequestOrderCode;

        protected override int? SetProvisioningLock(int lockTimeoutSeconds) => deliveryModelInterface.SetFiberServiceMigrationProvisioningLock(lockedMigrationData.MigrationId, lockTimeoutSeconds);

        protected override void SetProvisioningLockFree(int lockId) => deliveryModelInterface.SetFiberServiceMigrationProvisioningLockFree(lockedMigrationData.MigrationId, lockId);
    }
}