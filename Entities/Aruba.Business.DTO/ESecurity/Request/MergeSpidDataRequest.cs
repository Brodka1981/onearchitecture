using Aruba.Business.DTO.ExternalServices.Exentrica;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class MergeSpidDataRequest
    {
        public int IDAnagraficaTechnorail { get; set; }
        public List<Spid> SpidsFromProvider { get; set; }

    }
}
