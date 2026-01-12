using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GoogleRecaptchaSettings
    {
        //public bool isAbilited { get; set; }
        public decimal minScore { get; set; }
        public decimal minScoreSignup { get; set; }

    }
}
