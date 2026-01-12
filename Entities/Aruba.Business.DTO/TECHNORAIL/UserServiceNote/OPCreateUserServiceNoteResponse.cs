namespace Aruba.Business.DTO
{
    public class OPCreateUserServiceNoteResponse
    {
        public bool Result { get; set; }
        public int? UserServiceNoteID { get; set; }
        public OPCreateUserServiceNoteResponse(bool result, int? serviceNoteID)
        {
            this.Result = result;
            this.UserServiceNoteID = serviceNoteID;
        }
    }
}
