using System;

namespace Aruba.Business.ReadModel
{
    public class GetPleskTuxCareQueuesToProcessResult
    {
        public int QueueID { get; set; }
        public string OperationType { get; set; }
        public int LicenseID { get; set; }
        public int MotherLicenseID { get; set; }
        public int LicenseTypeID { get; set; }
        public string LicenseCode { get; set; }
        public string Status { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime? StartElaborationDate { get; set; }
        public DateTime? EndElaborationDate { get; set; }
        public int DatacenterID { get; set; }
        public int ExternalLicenseID { get; set; }

        public GetPleskTuxCareQueuesToProcessResult(PleskTuxCareQueueToProcess src)
        {
            QueueID = src.IdCoda;
            LicenseID = src.idLicenza;
            MotherLicenseID = src.idLicenzaMadre;
            LicenseTypeID = src.idTipoLicenza;
            LicenseCode = src.CodiceLicenza;
            InsertDate = src.DataInserimento;
            StartElaborationDate = src.DataPresaInCarico;
            EndElaborationDate = src.DataFineElaborazione;
            DatacenterID = src.DatacenterID;
            ExternalLicenseID = src.ExternalLicenseID;

            switch (src.Stato)
            {
                case Enums.PleskTuxCareQueueStatuses.Inserita:
                    Status = "ToProcess";
                    break;

                case Enums.PleskTuxCareQueueStatuses.PresaInCarico:
                    Status = "Processing";
                    break;

                case Enums.PleskTuxCareQueueStatuses.Eseguita:
                    Status = "Done";
                    break;

                case Enums.PleskTuxCareQueueStatuses.Errore:
                    Status = "Error";
                    break;

                default:
                    throw new ArgumentOutOfRangeException("");
            }

            switch (src.TipoOperazione)
            {
                case Enums.PleskTuxCareQueueOperationTypes.Add:
                    OperationType = "ADD";
                    break;

                case Enums.PleskTuxCareQueueOperationTypes.Del:
                    OperationType = "DEL";
                    break;

                default:
                    throw new ArgumentOutOfRangeException("");
            }
        }
    }
}
