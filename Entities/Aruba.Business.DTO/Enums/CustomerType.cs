namespace Aruba.Business.DTO.Enums
{
    public enum SubjectLegalType
    {
        Other = 0,
        Individual = 1,
        Freelance = 2,
        Company_Business = 3,
        IndividualBusiness = 4,                
        ////Other = 0 is for subcategory of Company_Business 
        No_Profit_Organization =5, //Ente No Profit 
        //Public_Authority=6, //Ente Pubblico
        //Other_Subjects=7 //Altri Soggetti
    }

    public static class Ex
    {
        public static bool IsAzienda(this SubjectLegalType customerType)
        {
            ////Other = 0 is for subcategory of Company_Business 
            return
                customerType == SubjectLegalType.IndividualBusiness ||
                customerType == SubjectLegalType.Company_Business ||
                customerType == SubjectLegalType.Freelance ||
                customerType == SubjectLegalType.Other;
        }
    }
}
