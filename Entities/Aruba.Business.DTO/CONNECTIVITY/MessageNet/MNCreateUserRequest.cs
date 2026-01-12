using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNCreateUserRequest
    {
        [FormFieldPropertyName(Name = "password")]
        public string Password { get; set; }

        [FormFieldPropertyName(Name = "nome")]
        [Required]
        public string FirstName { get; set; }

        [FormFieldPropertyName(Name = "cognome")]
        [Required]
        public string LastName { get; set; }

        [FormFieldPropertyName(Name = "indirizzo")]
        public string Address { get; set; }

        [FormFieldPropertyName(Name = "provincia")]
        public string Province { get; set; }

        [FormFieldPropertyName(Name = "localita")]
        public string City { get; set; }

        [FormFieldPropertyName(Name = "cap")]
        public string ZipCode { get; set; }

        [FormFieldPropertyName(Name = "email")]
        [Required]
        public string Email { get; set; }

        [FormFieldPropertyName(Name = "privato")]
        [Required]
        public int Private { get; set; }

        /*required se nazionalita = IT e privato = 1*/
        [FormFieldPropertyName(Name = "codice_fiscale")]
        public string CF { get; set; }

        /*required se nazionalita = IT e privato = 0*/
        [FormFieldPropertyName(Name = "partita_iva")]
        public string VatNumber { get; set; }

        [FormFieldPropertyName(Name = "data_nasc")]
        public string DateOfBirth { get; set; }
        
        /*can be string.empty*/
        [FormFieldPropertyName(Name = "azienda")]
        [Required]
        public string Company { get; set; }

        [FormFieldPropertyName(Name = "nazionalita")]
        public string Nationality { get; set; }

        [FormFieldPropertyName(Name = "professione")]
        public string Profession { get; set; }

        [FormFieldPropertyName(Name = "sesso")]
        public string Gender { get; set; }

        [FormFieldPropertyName(Name = "provenienza")]
        public string Origin { get; set; }
    }
}
