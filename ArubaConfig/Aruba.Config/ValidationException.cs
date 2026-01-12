using Aruba.Config.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Config
{
    public class ValidationException : Exception
    {
        public ValidationResultSummary ValidationSummary { get; set; }

        public ValidationException()
            : base()
        {

        }

        public ValidationException(ValidationResultSummary validationSummary)
            : base()
        {
            ValidationSummary = validationSummary;            
        }
    }
}
