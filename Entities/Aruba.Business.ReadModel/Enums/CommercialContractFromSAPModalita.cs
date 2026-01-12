using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CommercialContractFromSAPModalita
    {
        NonDefinita = -1,
        Evasione = 0,
        Inserimento = 1,
        Modifica = 2,
        Disdetta = 3,
        Estensione = 4,
        Subentro = 5
    }
    public enum CommercialContractFromSAPTipoMateriale
    {
        undefined = -1,
        package=0,
        master=1,
        item=2
    }

}
