namespace Aruba.Business.DTO
{
    public class GetUserServiceNotesRequest
    {
        public int ServiceID { get; set; }
        public string ServiceType { get; set; }
        public string NoteType { get; set; }

        public GetUserServiceNotesRequest(int serviceID, string serviceType, string noteType)
        {
            this.ServiceID = serviceID;
            this.ServiceType = serviceType;
            this.NoteType = noteType;
        }
    }
}
