using System;

namespace Aruba.Config.Validation
{
    internal enum ValueValidationMethod
    {
        Unsupported,
        Numeric,
        Text,
        Date,
        Reference,
        SafeString
    }
}