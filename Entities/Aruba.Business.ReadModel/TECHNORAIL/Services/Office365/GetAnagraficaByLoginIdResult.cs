namespace Aruba.Business.ReadModel
{
    public class GetAnagraficaByLoginIdResult
    {
        public int IDAnagrafica { get; set; }

        public string FirstName { get; set; }
        public string BusinessName { get; set; }
        public string FiscalCodeVat { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string ProvinceCode { get; set; }
        public string StateCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CommLanguage { get; set; }
        public int? IDTipoUtenteAnagrafica { get; set; }
    }
}
