using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// Get Changed Services for C4C
    /// </summary>
    public class CloudC4CGetChangedServicesResponse
    {
        /// <summary>
        /// C4C Reference Date
        /// </summary>
        public DateTime ReferenceDate { get; set; }

        /// <summary>
        /// C4C User infos
        /// </summary>
        public List<C4CUser> Users { get; set; }

        public CloudC4CGetChangedServicesResponse()
        {
            Users = new List<C4CUser>();
        }
    }

    /// <summary>
    /// C4C User Info
    /// </summary>
    public class C4CUser
    {
        /// <summary>
        /// Username
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Vat number
        /// </summary>
        public string PIVA { get; set; }

        /// <summary>
        /// ChangedService info list
        /// </summary>
        public List<ChangedService> ChangedServices { get; set; }

        public C4CUser()
        {
            ChangedServices = new List<ChangedService>();
        }
    }

    /// <summary>
    /// Changed service info
    /// </summary>
    public class ChangedService
    {
        /// <summary>
        /// Service type (PrivateCloud, ecc..)
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Service ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Service name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Datacenter name (IT1, ecc..)
        /// </summary>
        public string DataCenter { get; set; }

        /// <summary>
        /// Change type (Modified, Removed, ecc..)
        /// </summary>
        public string ChangeType { get; set; }

        /// <summary>
        /// Change info list
        /// </summary>
        public List<Change> Changes { get; set; }

        public ChangedService()
        {
            Changes = new List<Change>();
        }
    }

    /// <summary>
    /// Change info
    /// </summary>
    public class Change
    {
        /// <summary>
        /// Resource ID
        /// </summary>
        public int ResourceID { get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Quantity
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Change type (Removed, Added, Upgrade)
        /// </summary>
        public string ChangeType { get; set; }

        /// <summary>
        /// Quantity variation
        /// </summary>
        public int Delta { get; set; }
    }
}
