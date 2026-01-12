using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
    public class ExistOrderNotPayedResult
    {
        public ExistOrderNotPayedResult(bool success, bool existOrderNotPayed, List<string> errorMessages)
        {
            Success = success;
            ErrorMessages = errorMessages;
            ExistOrderNotPayed = existOrderNotPayed;
        }

        public bool Success { get; }
        public bool ExistOrderNotPayed { get; }
        public List<string> ErrorMessages { get; }
    }
}
