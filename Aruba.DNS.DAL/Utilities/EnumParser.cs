using Aruba.DNS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Utilities
{
    internal static class EnumParser
    {
        internal static DomainStatuses ParseDomainStatuses(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new NotSupportedException("Unsupported Domain Status");

            switch (value.ToUpper())
            {
                case "A": //A	Aggiunto al DNS
                    return DomainStatuses.Added;
                case "D": //D	Da cancellare dal DNS
                    return DomainStatuses.Deleting;
                case "E": //E	Errore
                    return DomainStatuses.Error;
                case "M": //M	Modificato
                    return DomainStatuses.Updating;
                case "N": //N	Nuovo da aggiungere
                    return DomainStatuses.New;
                case "R": //R	Modifica di massa
                    return DomainStatuses.MassUpdating;
                case "S": //S	Modifiche effettuate
                    return DomainStatuses.Updated;
                case "T": //T	Transitorio
                    return DomainStatuses.Temporary;
                case "U": //U	Ok attivo e funzionante e non modificato
                    return DomainStatuses.Ready;
                case "X": //X	Scaduto (zona 51)
                    return DomainStatuses.Expired;
                default:
                    throw new NotSupportedException("Unsupported Domain Status");
            }
        }
    }
}
