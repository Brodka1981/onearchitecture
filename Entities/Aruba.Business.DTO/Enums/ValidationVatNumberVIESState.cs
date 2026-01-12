using System;

namespace Aruba.Business.DTO.Enums
{
    public enum ValidationVatNumberVIESState
    {
        Valid = 1,
        Invalid = 0,
        ServiceError = 2,
        CountryNotInEU = 3
    }
}