using System;
using System.Collections.Generic;


namespace Aruba.Business.ReadModel
{
    public class WFExecProcessPleskLicense_Response
    {
        public List<WFExecProcessPleskLicense_Response_DataProcessed> DataProcessed { get; set; }

        public WFExecProcessPleskLicense_Response()
        {
            DataProcessed = new List<WFExecProcessPleskLicense_Response_DataProcessed>();
        }
    }
    
    public class WFExecProcessPleskLicense_Response_DataProcessed
    {
        
        public int IDPleskLicense { get; set; }
        public string MetodoPlesk { get; set; }
        public int IDLicenza { get; set; }
        public string CodiceLicenza { get; set; }
        public string ServizioChiamante { get; set; }
        public string StatoProcesso { get; set; }
        public int? NumeroFase { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
