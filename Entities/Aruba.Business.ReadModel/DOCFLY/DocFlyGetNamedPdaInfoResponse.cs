using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PdvValidati
    {
        public string title { get; set; }
        public string value { get; set; }
        public string pdvid { get; set; }
    }

    public class PdaInfo
    {
        public string stato { get; set; }
        public long dataVersamento { get; set; }
        public long dataConservazione { get; set; }
        public string pecRespProd { get; set; }
        public string pecRespCons { get; set; }
        public string pdaNoderef { get; set; }
        public string pdaName { get; set; }
        public List<PdvValidati> pdvValidati { get; set; }
    }

    public class DocFlyGetNamedPdaInfoResponse
    {
        public long timestamp { get; set; }
        public PdaInfo pdaInfo { get; set; }
        public string error { get; set; }
        public string errortype { get; set; }
    }
}
