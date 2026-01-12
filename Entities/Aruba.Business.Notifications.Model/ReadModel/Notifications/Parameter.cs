using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class Parameter
    {
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
        public bool IsMandatory { get; set; }
        public bool ToObfuscate { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public string Note { get; set; }
        public int Occurrences { get; set; }
    }
}