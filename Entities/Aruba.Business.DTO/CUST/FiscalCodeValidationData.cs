using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiscalCodeValidationData
    {
        public string FiscalCode { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CountryCode { get; set; }
        public SubjectLegalType SubjectLegalType { get; set; }
        public bool? CheckExistence { get; set; }
        public bool NoName {  get; set; }=false;
    }
}
