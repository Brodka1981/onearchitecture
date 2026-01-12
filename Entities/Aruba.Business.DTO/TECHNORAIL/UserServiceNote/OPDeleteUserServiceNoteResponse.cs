namespace Aruba.Business.DTO
{
    public class OPDeleteUserServiceNoteResponse
    {
        public bool Result { get; set; }

        public OPDeleteUserServiceNoteResponse(bool result)
        {
            this.Result = result;
        }
    }
}