using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ManageSubConservationServicesResult
    {

        public ManageSubConservationServicesResult()
        {
            Results = new List<ManageSubConservationServices>();
        }

        public List<ManageSubConservationServices> Results { get; set; }
    }


    public class ManageSubConservationServices
    {
        public bool Success
        {
            get
            {
                return (DocFlyResult?.Success).GetValueOrDefault(false)
                    && (DeliveryResult?.Success).GetValueOrDefault(false);
            }
        }

        public DateTime TimeStamp { get; set; }

        public SubConservationServiceOperationTypes OperationType { get; set; }
        public int ServiceID { get; set; }

        public int? OrderID { get; set; }

        public int CustomerID { get; set; }

        public SubConservationDeliveryResult DeliveryResult { get; set; }

        public SubConservationDocFlyResult DocFlyResult { get; set; }

        public DeleteSubConservationService DeletedUnpayedRenewOrder { get; set; }

        public ManageSubConservationServices()
        {
            TimeStamp = DateTime.Now;
        }
    }

    public class DeleteSubConservationService
    {
        public int ServiceID { get; set; }

        public int? OrderID { get; set; }

        public int CustomerID { get; set; }
        public bool Success { get; set; }
        public string Exception { get; set; }
    }

    public enum SubConservationServiceOperationTypes
    {
        Suspend,
        Delete
    }
}
