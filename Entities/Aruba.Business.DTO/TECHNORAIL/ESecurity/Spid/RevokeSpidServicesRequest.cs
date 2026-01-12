using System;

namespace Aruba.Business.DTO
{
    public class RevokeSpidServicesRequest
    {
        public int OrderGraceDays { get; set; }
        public DateTime StartingDateTime { get; set; }
        public bool PermitDelete { get; set; }
        public int MaxServicesToRevoke { get; set; }

        public int DayFromNoteToSkip { get; set; }

        public RevokeSpidServicesRequest(
            DateTime startingDateTime, 
            int orderGraceDays, 
            bool permitDelete, 
            int setMaxServicesToRevoke,
            int setDayFromNoteToSkip
        )
        {
            StartingDateTime = startingDateTime;
            OrderGraceDays = orderGraceDays;
            PermitDelete = permitDelete;
            MaxServicesToRevoke = setMaxServicesToRevoke;
            DayFromNoteToSkip = setDayFromNoteToSkip;
        }
    }
}
