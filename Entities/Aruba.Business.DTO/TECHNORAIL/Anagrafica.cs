using System;

namespace Aruba.Business.DTO
{
    public class AnagraficaDatiAggiuntivi
    {
        public virtual DateTime DataNascita { get; set; }
        public virtual string ComuneNascita { get; set; }
        public virtual string ProvinciaNascita { get; set; }
        public virtual int IDAnagraficaDocumenti { get; set; }
        public virtual string NumeroDocumento { get; set; }
        public virtual string EnteRilascioDocumento { get; set; }
        public virtual DateTime DataRilascioDocumento { get; set; }
        public virtual string Email { get; set; }
        public virtual string EmailCertificata { get; set; }
        public virtual string StatoNascita { get; set; }
        public virtual string Skype { get; set; }
        public virtual string Facebook { get; set; }
        public virtual string Twitter { get; set; }
        public virtual char? Sesso { get; set; }
        public virtual string Cognome { get; set; }
        public virtual string CommLanguage { get; set; }
        public bool? FlagEsenteIva { get; set; }
        public bool? FlagPivaNonDisponibile { get; set; }
    }

    public class Anagrafica
    {
        public string Abi
        {
            get;
            set;
        }
        public string Cab
        {
            get;
            set;
        }
        public string Cap
        {
            get;
            set;
        }
        public string Cell
        {
            get;
            set;
        }
        public int? CodCliente
        {
            get;
            set;
        }
        public string CodClienteDominiAruba
        {
            get;
            set;
        }
        public string CodFisPi
        {
            get;
            set;
        }
        public int? CodiceAnagrafico
        {
            get;
            set;
        }
        public string CodiceFiscale
        {
            get;
            set;
        }
        public string CodicePasspartout
        {
            get;
            set;
        }
        public string CognomeRs
        {
            get;
            set;
        }
        public string Comune
        {
            get;
            set;
        }
        public string ContoCorrente
        {
            get;
            set;
        }
        public string Email
        {
            get;
            set;
        }
        public string Fax
        {
            get;
            set;
        }
        public bool? FlagAzPr
        {
            get;
            set;
        }
        public int? FlagRivenditore
        {
            get;
            set;
        }
        public int IDAnagrafica
        {
            get;
            set;
        }
        public int? Importato
        {
            get;
            set;
        }
        public string Indirizzo
        {
            get;
            set;
        }
        public string Nome
        {
            get;
            set;
        }
        public string NomeBanca
        {
            get;
            set;
        }
        public string Note
        {
            get;
            set;
        }
        public string NumeroDocumento
        {
            get;
            set;
        }
        public string PartitaIva
        {
            get;
            set;
        }
        public string Password
        {
            get;
            set;
        }
        public string PasswordDominiAruba
        {
            get;
            set;
        }
        public string Provincia
        {
            get;
            set;
        }
        public string Realm
        {
            get;
            set;
        }
        public string Stato
        {
            get;
            set;
        }
        public string Telefono
        {
            get;
            set;
        }
        public string TipoDocumento
        {
            get;
            set;
        }
        public string UserName
        {
            get;
            set;
        }
        public string UserPass
        {
            get;
            set;
        }
        public int? IDTipoUtenteAnagrafica
        {
            get;
            set;
        }

        public AnagraficaDatiAggiuntivi DatiAggiuntivi
        {
            get;
            set;
        }
    }
}