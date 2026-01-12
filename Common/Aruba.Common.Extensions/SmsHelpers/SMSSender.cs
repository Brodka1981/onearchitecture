using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.SmsHelpers
{
    public class SMSSender : PhoneNumber
    {

        public SMSSender(String tpoa) : base(tpoa)
        {
        }

        public override bool isValid()
        {
            return this.Number != null && Nation.isValidTPOA(this.Number);
        }

        public override string ToString()
        {
            return new StringBuilder().Append("(tpoa=").Append(this.number).Append(')').ToString();
        }

    }
}