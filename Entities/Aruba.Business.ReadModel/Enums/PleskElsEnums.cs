using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum  PleskElsTipoCoda
    {
        AGGIUNTA = 1,
        DISATTIVAZIONE = 2
    }

    public enum PleskElsStatoCoda
    {
        INSERITA = 0,
        PRESAINCARICO = 1,
        ESEGUITA = 2,
        ERRORE = -1
    }
}
