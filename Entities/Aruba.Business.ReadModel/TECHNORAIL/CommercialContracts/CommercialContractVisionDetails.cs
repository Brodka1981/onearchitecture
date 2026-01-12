namespace Aruba.Business.ReadModel
{
    public class CommercialContractVisionDetails : CommercialContractVision
    {
        new public CommercialContractVisionVersionDetails PreviousVersion { get; set; }
        new public CommercialContractVisionVersionDetails CurrentVersion { get; set; }
    }
}