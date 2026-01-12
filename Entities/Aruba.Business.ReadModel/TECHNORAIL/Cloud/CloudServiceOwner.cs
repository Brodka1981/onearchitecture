using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudServiceOwner
    {
        public int IDTabServizio { get; set; }
        public string NomeTabServizio { get; set; }
        public int IDDatiIntestatarioServizio { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public string RagioneSociale { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string DocumentoIdentita { get; set; }
        public string Indirizzo { get; set; }
        public string Comune { get; set; }
        public string Cap { get; set; }
        public string Pr { get; set; }
        public string Stato { get; set; }
        public string Nazionalita { get; set; }
        public string Tel { get; set; }
        public string Fax { get; set; }
        public string NumeroCellulare { get; set; }
        public string Email { get; set; }
        public string PivaRiferimento { get; set; }
        public string AziendaRiferimento { get; set; }
        public string Sesso { get; set; }
        public Nullable<System.DateTime> DataNascita { get; set; }
        public string Comunenascita { get; set; }
        public string ProvinciaNascita { get; set; }
        public string NazioneNascita { get; set; }
        public bool FlagDocumentazioneValidata { get; set; }
        public Nullable<System.DateTime> DataDocumentazioneValidata { get; set; }
        public System.DateTime LastUpdate { get; set; }
        public Nullable<int> IDAnagrafica { get; set; }
        public Nullable<int> IDTipoUtenteInt { get; set; }
        public string DescrizioneUtenteInt { get; set; }
        public bool? FlagEsenteIva { get; set; }
        public bool? FlagPivaNonDisponibile { get; set; }
        public string CommLanguage { get; set; }
    }
}
