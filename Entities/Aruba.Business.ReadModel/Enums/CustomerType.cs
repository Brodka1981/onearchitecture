using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum SubjectLegalType
    {
        Unknown = -1,
        Other = 0,
        Individual = 1,
        Freelance = 2,
        Company_Business = 3,
        IndividualBusiness = 4,

        ////Other = 0 is for subcategory of Company_Business 
        No_Profit_Organization = 5, //Ente No Profit 
        //Public_Authority = 6, //Ente Pubblico
        //Other_Subjects = 7 //Altri Soggetti
    }
}
