namespace Aruba.Business.ReadModel.Enums
{

    /// <see cref="Aruba.Business.DTO.Enums.DedicatedServerBoxStorageProvisioningType"/>
    public enum DedicatedServerBoxStorageProvisioningType
    {
        /// <summary>
        /// Sends service creation request on TrueNas by Classidra
        /// </summary>
        FirstOrder                           = 1,
        /// <summary>
        /// Fulfill first order request after service creation in TrueNas
        /// </summary>
        FirstOrderFulfillment                = 2,
        
        /// <summary>
        /// Sends service renew with upgrade request on Classidra
        /// </summary>
        RenewOrder                           = 3,
        RenewOrderFulfillment                = 4,    

        /// <summary>
        /// Sends service renew with upgrade request on Classidra
        /// </summary>
        UpgradeOrder                         = 5,
        UpgradeOrderFulfillment              = 6,
        
        /// <summary>
        /// Sends service renew with upgrade request on Classidra
        /// </summary>
        RenewUpgradeOrder                    = 7,
        RenewUpgradeOrderFulfillment         = 8,    

        /// <summary>
        /// Configures service suspension status on Technorail for a given expired service suspended on TrueNas
        /// </summary>
        /// <remarks>This is an "event" raised by Classidra after it has suspended the service on TrueNas</remarks>
        ExpiredServiceSuspended              = 9,

        /// <summary>
        /// Configures service cancellation status on Technorail for a given expired service suspended on TrueNas
        /// </summary>
        /// <remarks>This is an "event" raised by Classidra after it has deleted the service on TrueNas</remarks>
        ExpiredServiceDeleted = 10,   
        
        /// <summary>
        /// Sends service suspension request on TrueNas by Classidra (forcing normal checks)
        /// </summary>
        ForceSuspensionRequest               = 11,   
        ForceSuspensionRequestFulfillment    = 12,   
        
        /// <summary>
        /// Sends service reactivation request on TrueNas by Classidra (forcing normal checks) 
        /// </summary>
        ForceReactivationRequest             = 13,   
        ForceReactivationRequestFulfillment  = 14,

        /// <summary>
        /// Sends service cancellation request on TrueNas by Classidra (forcing normal checks: expiry status, days offset after expiration, etc... )
        /// </summary>
        ForceDeletionRequest                 = 15,   
        ForceDeletionRequestFulfillment      = 16

    }
}