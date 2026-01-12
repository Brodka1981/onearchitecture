using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365.Provisioning
{
    public class RefreshTokenExpiredException: Exception
    {
        public RefreshTokenExpiredException(string message) : base(message)
        {

        }

        public RefreshTokenExpiredException(string message, Exception innerException): base(message, innerException)
        { 
        
        }
    }
}
