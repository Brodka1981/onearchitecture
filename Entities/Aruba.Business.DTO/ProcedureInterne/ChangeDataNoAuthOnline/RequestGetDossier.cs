using System;

namespace Aruba.Business.DTO
{
    public class RequestGetDossier
    {
        public Guid? DossierGuid { get; set; }
        public string Pec { get; set; }
        public int IdsTransactionId { get; set; }
        public string Status { get; set; }
        public string DossierType { get; set; }
        public int? StatusId { get; set; } =null;
        public string IdsStatus{ get; set; }

        public void Validate()
        {
            if (!string.IsNullOrEmpty(Pec) && !Utils.ValidationHelper.IsValidEmailAddress(Pec))
                throw new ArgumentException("Invalid email address", nameof(DossierGuid));

            if (string.IsNullOrEmpty(Pec) && !Utils.ValidationHelper.IsValidGuid(DossierGuid))
                throw new ArgumentException("Invalid guid format", nameof(DossierGuid));

            if (!Utils.ValidationHelper.IsValidGuid(DossierGuid) && string.IsNullOrEmpty(Pec))
                throw new ArgumentException("DossierGuid parameter or Pec parameter, must have a value, both parameter cannot be null", nameof(DossierGuid));
        }
    }
}
