using System;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNCreateRequestRequest
    {
        [FormFieldPropertyName(Name = "userid")]
        [Required]
        public string UserId { get; set; }

        [FormFieldPropertyName(Name = "ported_number")]
        [Required]
        public string PortedNumber { get; set; }

        [FormFieldPropertyName(Name = "type")]
        [Required]
        public string Type { get; set; }

        [FormFieldPropertyName(Name = "service")]
        [Required]
        public string Service { get; set; }

        [FormFieldPropertyName(Name = "additional_numbers")]
        [Required]
        public int AdditionalNumber { get; set; }

        [FormFieldPropertyName(Name = "addnum")]
        public string AddNum { get; set; }

        [FormFieldPropertyName(Name = "addserv")]
        public string AddServ { get; set; }

        [FormFieldPropertyName(Name = "migration_code")]
        [Required] 
        public string MigrationCode { get; set; }

        [FormFieldPropertyName(Name = "name")]
        public string Name { get; set; }
        
        [FormFieldPropertyName(Name = "surname_company_name")]
        [Required]
        public string SurnameCompanyName { get; set; }

        [FormFieldPropertyName(Name = "cf_pi")]
        public string CFoPI { get; set; }

        [FormFieldPropertyName(Name = "address")]
        public string Address { get; set; }

        [FormFieldPropertyName(Name = "house_number")]
        [Required]
        public string HouseNumber { get; set; }

        [FormFieldPropertyName(Name = "localita")]
        public string Place { get; set; }

        [FormFieldPropertyName(Name = "cod_istat")]
        [Required]
        public string CodIstat { get; set; }

        [FormFieldPropertyName(Name = "uri")]
        public string Uri { get; set; }

        [FormFieldPropertyName(Name = "root")]
        public int? Root { get; set; }

        [FormFieldPropertyName(Name = "size")]
        public int? Size { get; set; }

        [FormFieldPropertyName(Name = "mobile")]
        public int? Mobile { get; set; }

        [FormFieldPropertyName(Name = "dac")]
        public DateTime? Dac { get; set; }

        [FormFieldPropertyName(Name = "del82")]
        public int? Del82 { get; set; }
    }
}
