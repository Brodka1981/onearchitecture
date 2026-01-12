using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity
{
    public class DocFlyLoginResponse
    {
        public string AuthToken { get; set; }
        public bool IsSignedIn { get; set; }

        public bool InfoAziendaSuccess { get; set; }
        public GetInfoAziendaResponseDetail InfoAzienda { get; set; }
    }
}
