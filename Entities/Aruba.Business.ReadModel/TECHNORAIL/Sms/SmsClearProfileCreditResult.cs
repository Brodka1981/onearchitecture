using System;

namespace Aruba.Business.ReadModel
{
    public class SmsClearProfileCreditResult
    {
        public int IdSmsMobyt { get; set; }
        public string ProfileName { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public Exception Exception { get; set; }
    }
}