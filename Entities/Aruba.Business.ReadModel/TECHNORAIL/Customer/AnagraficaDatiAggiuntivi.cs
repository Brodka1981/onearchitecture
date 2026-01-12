using System;

namespace Aruba.Business.ReadModel
{
    public class AnagraficaDatiAggiuntivi
    {
        public int IDAnagraficaDatiAggiuntivi
        {
            get;
            set;
        }

        public int IDAnagrafica
        {
            get;
            set;
        }

        public DateTime DataNascita
        {
            get;
            set;
        }

        public string ComuneNascita
        {
            get;
            set;
        }

        public string ProvinciaNascita
        {
            get;
            set;
        }

        public int IDAnagraficaDocumenti
        {
            get;
            set;
        }

        public string NumeroDocumento
        {
            get;
            set;
        }

        public string EnteRilascioDocumento
        {
            get;
            set;
        }

        public DateTime DataRilascioDocumento
        {
            get;
            set;
        }

        public string Email
        {
            get;
            set;
        }

        public string EmailCertificata
        {
            get;
            set;
        }

        public string StatoNascita
        {
            get;
            set;
        }

        public string Skype
        {
            get;
            set;
        }

        public string Facebook
        {
            get;
            set;
        }

        public string Twitter
        {
            get;
            set;
        }

        public char? Sesso
        {
            get;
            set;
        }

        public string Cognome
        {
            get;
            set;
        }

        public string CommLanguage
        {
            get;
            set;
        }

        public bool? FlagEsenteIva
        {
            get;
            set;
        }

        public bool? FlagPivaNonDisponibile
        {
            get;
            set;
        }
    }
}