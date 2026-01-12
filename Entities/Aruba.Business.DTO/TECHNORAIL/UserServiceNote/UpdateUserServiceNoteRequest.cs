namespace Aruba.Business.DTO
{
    public class UpdateUserServiceNoteRequest
    {
        public int UserServiceNoteID { get; set; }
        public string TextToAppend { get; set; }
        public string OperatorName { get; set; }
    }
}
