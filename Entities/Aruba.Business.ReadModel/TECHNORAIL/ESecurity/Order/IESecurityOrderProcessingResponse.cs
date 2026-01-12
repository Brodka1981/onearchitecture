using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public interface IESecurityOrderProcessingResponse
    {
        List<ESecurityOrderProcessingResult> Results { get; }
    }
}