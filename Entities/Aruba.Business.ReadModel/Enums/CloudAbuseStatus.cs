using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CloudAbuseStatus
    {
        Open = 1,
        AbuseMailSent = 2,
        UserSuspended = 3,
        SoftSuspend = 4,
        CloseGracefully = 5,
        CloseNegative = 6,
        Deleted = 7,
        LockVM = 8

        /*
            (1, 'Aperto'),
            (2, 'Invio mail abuso'),
            (3, 'Sospenzione (utente + risorse)'),	
            (4, 'Sospensione Soft (disconnessione scheda)'),
            (5, 'Chiusa Positivo (riattiva l''utente)'),
            (6, 'Chiusa Negativo (cancellazione utente)'),
            (7, 'Cancellazione (cancellazione logica)');
            (8, 'LockVM');
         */
    }
}
