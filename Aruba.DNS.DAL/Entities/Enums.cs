using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Entities
{
    public enum DomainStatuses
    {
        Unknown = 0,
        //A	Aggiunto al DNS
        Added,
        //D	Da cancellare dal DNS
        Deleting,
        //E	Errore
        Error,
        //M	Modificato
        Updating,
        //N	Nuovo da aggiungere
        New,
        //R	Modifica di massa
        MassUpdating,
        //S	Modifiche effettuate
        Updated,
        //T	Transitorio
        Temporary,
        //U	Ok attivo e funzionante e non modificato
        Ready,
        //X	Scaduto (zona 51)
        Expired
    }
}
