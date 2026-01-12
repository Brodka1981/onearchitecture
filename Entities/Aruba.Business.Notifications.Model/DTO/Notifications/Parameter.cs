namespace Aruba.Business.Notifications.Model.DTO
{
    public class Parameter
    {
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
        public bool IsMandatory { get; set; }
        public bool ToObfuscate { get; set; }
        public string Note { get; set; }
    }
}