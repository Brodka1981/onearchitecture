using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum SslCertificateCAStatus
    {
        ERR,
        AUT,
        PEN,
        ISS,
        PUB,
	    SUS,
        REV,
        EXP
    }

    public enum SslCertificateCAChangeStatus
    {
        SUS,
        RES,
        REV
    }
}
