using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class MigrationStatusResponse
    {
        public string Result { get; set; }
        public long? Timestamp { get; set; }
        public long? ErrorType { get; set; }
        public string Error { get; set; }
        public int Status { get; set; }
    }
}
