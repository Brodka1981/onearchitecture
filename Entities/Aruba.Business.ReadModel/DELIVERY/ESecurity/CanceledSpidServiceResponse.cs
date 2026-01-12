using System;

namespace Aruba.Business.ReadModel
{
    public class CanceledSpidServiceResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public int? ServiceId { get; set; }   
    }
}
