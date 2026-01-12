using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl
{
    public interface IPassiveInvoiceEtl
    {
        IReadOnlyList<string> Columns { get; }
        ValidateResult Validate(ValidateModel inputModel);
        ParseResult Parse(ParseModel inputModel);
    }
}
