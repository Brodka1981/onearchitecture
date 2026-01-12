using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ADSLRegionImportRequest
    {
        public string CSVFilePath { get; set; }
        public string Suffix { get; set; }
    }
}
