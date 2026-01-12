namespace Aruba.Business.DTO
{
    public class DocFlyResponseResult<T> where T : class
    {
        public T Data { get; set; }

        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}
