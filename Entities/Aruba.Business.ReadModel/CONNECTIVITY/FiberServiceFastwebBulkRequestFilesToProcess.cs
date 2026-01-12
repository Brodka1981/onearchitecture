using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceFastwebBulkRequestFilesToProcess
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string FileNamePrefix { get; set; }
        public FiberServiceFastwebBulkFileTypes FileType { get; set; }
    }
}
