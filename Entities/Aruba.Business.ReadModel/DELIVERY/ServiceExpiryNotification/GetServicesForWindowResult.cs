
namespace Aruba.Business.ReadModel
{
    using System;

    public class GetServicesForWindowResult
    {
        public int ServiceId { get; set; }
        public int ServiceType { get; set; }
        public Nullable<System.DateTime> DataScadenza { get; set; }
        public string ServiceName { get; set; }
        public bool ServiceActive { get; set; }
        public int IDAnagrafica { get; set; }
        public string Login { get; set; }
        public string NomeTabServizio { get; set; }
    }
}
