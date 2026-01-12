namespace Aruba.Business.DTO
{
    public class CreateUserServiceNoteRequest
    {
        public string Note { get; set; }
        public string NoteType { get; set; }
        public int ServiceID { get; set; }
        public string ServiceType { get; set; }
        public string OperatorName { get; set; }
    }
}