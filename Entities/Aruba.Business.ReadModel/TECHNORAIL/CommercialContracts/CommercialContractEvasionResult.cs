using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionResult
    {
        public bool IsSuccess { get; set; }
        public CommercialContractEvasionValidationResult ValidationResult { get; set; }
    }
}