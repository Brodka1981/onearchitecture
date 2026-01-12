using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPPreparaExportResponse
    {
        public bool IsValid { get; set; }
        public List<string> ContractsPrepared { get; set; }
        public List<string> ContractsToPrepare { get; set; }
        public List<string> ContractsExported { get; set; }
        public List<string> ContractsDowngradeToEvade { get; set; }
        public List<CommercialContractSAPPreparaExportResponse_DataProcessed> ContractProcessed { get; set; }
        public CommercialContractSAPExportData ExportDataFile { get; set; }
    }
    public class CommercialContractSAPExportData
    {
        public string Filename { get; set; }
        public byte[] Content { get; set; }

    }
    public class CommercialContractSAPPreparaExportResponse_DataProcessed
    {
        public int IDExport { get; set; }
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
        public string CodiceContratto { get; set; }
        public int? IDCloudComputing { get; set; }
        public bool? IsInitialized { get; set; }
        public bool? IsActionDone { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }

    }
    public class CommercialContractSAPPreparaExport_DataProcessed
    {
        public int IDExport { get; set; }
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
        public string CodiceContratto { get; set; }
        public int? IDCloudComputing { get; set; }
        public bool? IsInitialized { get; set; }
        public bool? IsActionDone { get; set; }
        public bool? IsToPrepare { get; set; }
        public bool? IsToExport { get; set; }
        public string StatoOperazione { get; set; }
        public int IdStatoOperazione { get; set; }
        public bool Success { get; set; }
        public int? ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
    }
}
