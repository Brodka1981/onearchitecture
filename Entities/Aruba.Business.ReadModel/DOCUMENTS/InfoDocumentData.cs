using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractDocument
    {
        public string FileName { get; set; }

        public byte[] Data { get; set; }
    }

    public class TokenResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string scope { get; set; }
    }

    public class DocInfo
    {
        public string FileName { get; set; }
        public string FileId { get; set; }
    }

    public class CommercialContractWelcomePacks
    {
        public int ServerFarmId { get; set; }
        public string Name { get; set; }
    }
}
