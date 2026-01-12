namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class FormAttachment
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
        
        public FormAttachment(string fileName, byte[] content)
        {
            FileName = fileName;
            Content = content;
        }
    }
}