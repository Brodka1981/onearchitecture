using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceSvlanToImportResult
    {
        public List<FiberServiceSvlanToImport> Svlans { get; set; }
    }

    public class FiberServiceSvlanToImport
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int Svlan { get; set; }
    }
}