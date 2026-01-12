namespace Aruba.Business.DTO.ESecurity
{
    public class SubjectLegalTypeRequest
    {
        public string ResidenceState { get; }
        public string Name { get; }
        public string Surname { get; }
        public string Businessname { get; }
        public string Fiscalcode { get; }
        public string Vat { get; }

        public SubjectLegalTypeRequest(
            string residencestate,
            string name,
            string surname,
            string businessname,
            string fiscalcode,
            string vat)
        {
            ResidenceState = residencestate;
            Name = name;
            Surname = surname;
            Businessname = businessname;
            Fiscalcode = fiscalcode;
            Vat = vat;
        }
    }
}
