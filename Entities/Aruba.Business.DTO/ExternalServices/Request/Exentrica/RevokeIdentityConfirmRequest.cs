using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class RevokeIdentityConfirmRequest
    {
        public string IdSpid { get; set; }
        public tipoCausaStatoIdentitaEnum TipoCausaStatoIdentita { get; set; }
        public string FileNameModuloRevoca { get; set; }
        public byte[] FileModuloRevoca {  get; set; }

        public RevokeIdentityConfirmRequest(string idSpid, tipoCausaStatoIdentitaEnum tipoCausaStatoIdentitaEnum, string fileNameModuloRevoca, byte[] fileModuloRevoca)
        {
            IdSpid = idSpid;
            TipoCausaStatoIdentita = tipoCausaStatoIdentitaEnum;
            FileNameModuloRevoca = fileNameModuloRevoca;
            FileModuloRevoca = fileModuloRevoca;
        }

    }
}
