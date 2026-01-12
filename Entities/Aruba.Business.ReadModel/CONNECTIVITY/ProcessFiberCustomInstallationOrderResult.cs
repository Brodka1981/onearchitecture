using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberCustomInstallationOrderResult
    {
        public int NumServicesFound { get; set; }
        public int NumServicesManagedFound
        {
            get { return Details != null ? Details.Where(d => string.IsNullOrWhiteSpace(d.Errors)).Count() : 0; }
        }
        public int NumErrors
        {
            get { return Details != null ? Details.Where(d => !string.IsNullOrWhiteSpace(d.Errors)).Count() : 0; }
        }
        public List<ProcessFiberCustomInstallationOrderDetail> Details { get; set; }
    }

    public class ProcessFiberCustomInstallationOrderDetail
    {
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public string Errors { get; set; }
    }
}

