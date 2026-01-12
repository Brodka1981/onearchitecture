using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum DomainVariant
    {
        /// <summary>
        /// Domain Registred in aruba
        /// </summary>
        Registered = 1,
        /// <summary>
        /// Free domain in Aruba
        /// </summary>
        Aruba = 2,
        /// <summary>
        /// Domains not owned in Aruba
        /// </summary>
        External = 3
    }
}
