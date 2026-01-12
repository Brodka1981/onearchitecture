using System;

namespace Aruba.Business.DTO
{
    public class WFSyncPleskComunicazioniLicenze_Request
    {
        public int? MaxCommunicationsToProcess { get; set; }
        public DateTime MinDateToProcess { get; set; }
        public int ProcessingLatencyDays { get; set; }
    }
}
