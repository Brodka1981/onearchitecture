using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudStartPrice
    {
        public CloudStartPrice()
        {
            DescrizioneFullArt = this.DescrizioneFullArt;
            DescrizioneArt = this.DescrizioneArt;
            Costo = this.Costo;
            CreditoExtra = this.CreditoExtra;
        }



        public string DescrizioneFullArt { get; set; }
        public string DescrizioneArt { get; set; }
        public decimal Costo { get; set; }
        public decimal CreditoExtra { get; set; }

    }

}
