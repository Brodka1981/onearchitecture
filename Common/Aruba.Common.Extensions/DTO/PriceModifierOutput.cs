using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class PriceModifierOutput : BaseOutput
    {
        public PriceModifierOutput()
        {
            CustomModifierResults = new List<ReadModel.CustomModifierResult>();
        }

        public List<ReadModel.CustomModifierResult> CustomModifierResults { get; set; }
    }
}
