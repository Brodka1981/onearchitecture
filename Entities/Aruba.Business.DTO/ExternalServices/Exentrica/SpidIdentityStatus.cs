namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidIdentityStatus
    {
        public Enums.AidpIdentityStates Status { get; }
        public Enums.SpidIdentityCausesState CauseState { get; }

        public SpidIdentityStatus(
        Enums.AidpIdentityStates status,
        Enums.SpidIdentityCausesState causeState
            )
        {
            Status = status;
            CauseState = causeState;
        }
    }
}
