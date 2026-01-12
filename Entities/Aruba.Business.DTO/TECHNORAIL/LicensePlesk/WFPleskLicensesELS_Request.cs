using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class WFPleskLicensesELS_Request
    {
        public int? MaxDataToProcess { get; set; } /* numero massimo di contratti da processare ad ogni ciclo nell'elaborazione massiva - per non impostare il limite lasciare il valore a null o 0 */
    }
}
