using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    /// <summary>
    /// It's a company setting like currency, min recharge value and other settings.
    /// </summary>
    public class CloudCompanySetting
    {
        public int CompanyID { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public CloudCompanySettingsStatus Status { get; set; }
        public DateTime CreationDate { get; set; }
        public string CreationUser { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string UpdateUser { get; set; }
    }
}
