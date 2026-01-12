using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractsSAPExportContractsData
    {
        public int IDExport { get; set; }
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
        public int? IDCloudComputing { get; set; }
        public string CodiceContratto { get; set; }
        public bool IsCloudServices { get; set; }
        public bool IsFlexible { get; set; }
        public DateTime? DataAccodamento { get; set; }
        public int? IDStatoPreparazione { get; set; }
        public string ErrorePreparazione { get; set; }
        public DateTime? DataRichiestaPreparazione { get; set; }
        public DateTime? DataPreparazione { get; set; }
        public int? IDStatoExport { get; set; }
        public string ErroreExport { get; set; }
        public DateTime? DataRichiestaExport { get; set; }
        public DateTime? DataExport { get; set; }
        public int? prep_IDDetail { get; set; }
        public DateTime? prep_DataInizio { get; set; }
        public DateTime? prep_DataPreparazione { get; set; }
        public int? exp_IDDetail { get; set; }
        public DateTime? exp_DataInizio { get; set; }
        public DateTime? exp_DataExport { get; set; }
        public string StatoPreparazione { get; set; }
        public string StatoExport { get; set; }
        public int? NumeroTentativiPreparazione { get; set; }
        public int? NumeroTentativiExport { get; set; }
        public string NoteExport { get; set; }
    }
}
