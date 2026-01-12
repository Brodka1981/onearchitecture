using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class Dummy
    {
        public int DummyID { get; set; }
        public string Name { get; set; }
        public string PrefixCode { get; set; }

        public bool GenerateTestError { get; set; }
        public bool GenerateTestRandomError { get; set; }

        public int? StopGenerateTestErrorAtAttemp { get; set; }

        public int? WaitForSeconds { get; set; }
    }
}
