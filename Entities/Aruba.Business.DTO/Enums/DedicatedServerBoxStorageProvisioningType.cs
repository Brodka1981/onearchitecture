using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{

    /// <see cref="Aruba.Business.ReadModel.Enums.DedicatedServerBoxStorageProvisioningType"/>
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
        RenewOrderFulfillment                = 4,    //esegue un check sul campo ServiceStatus restituito da Classidra e in base al suo valore riattiva o meno il servizio su technorail (eventualmente sospeso)
        
        /// <summary>
        /// Sends service renew with upgrade request on Classidra
        /// </summary>
        UpgradeOrder                         = 5,
        UpgradeOrderFulfillment              = 6,
        
        /// <summary>
        /// Sends service renew with upgrade request on Classidra
        /// </summary>
        RenewUpgradeOrder                    = 7,
        RenewUpgradeOrderFulfillment         = 8,    //esegue un check sul campo ServiceStatus restituito da Classidra e in base al suo valore riattiva o meno il servizio su technorail (eventualmente sospeso)

        /// <summary>
        /// Configures service suspension status on Technorail for a given expired service suspended on TrueNas
        /// </summary>
        ExpiredServiceSuspended              = 9,    //configurazione dello stato sospeso del servizio su Technorail (la sospensione del servizio è già stata eseguita su TrueNas direttamente da Classidra e poi via callback su Technorail)

        /// <summary>
        /// Configures service cancellation status on Technorail for a given expired service suspended on TrueNas
        /// </summary>
        ExpiredServiceDeleted                = 10,   //configurazione dello stato spianato del servizio su Technorail (la cancellazione "fisica" del servizio è già stata eseguita su TrueNas direttamente da Classidra e poi via callback su Technorail)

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
