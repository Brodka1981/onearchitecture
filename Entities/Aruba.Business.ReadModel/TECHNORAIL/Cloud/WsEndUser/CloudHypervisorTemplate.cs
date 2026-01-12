using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CloudHypervisorTemplate
    {
        public int ID { get; set; }

        public string IdentificationCode { get; set; }

        public string Description { get; set; }

        public string TemplateName { get; set; }

        public string OSFamily { get; set; }

        public string TemplateType { get; set; }

    }
}
