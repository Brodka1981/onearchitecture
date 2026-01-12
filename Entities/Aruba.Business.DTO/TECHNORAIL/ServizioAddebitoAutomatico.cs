using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.TECHNORAIL
{
    public class ServizioAddebitoAutomatico
    {
        public int IDServizioAddebitoAutomatico { get; set; }
        public int Company { get; set; }
        public int ProductType { get; set; }
        public int ServiceType { get; set; }
        public int DeviceType { get; set; }
        public int DeviceID { get; set; }
        public int ServiceID { get; set; }
        public bool Blocked { get; set; }
        public bool Enabled { get; set; }
        public string OrderID { get; set; }
        public string RenewMessage { get; set; }
        public ServizioAddebitoAutomaticoTicket Ticket { get; set; }

        public override string ToString()
        {
            string toReturn = string.Concat("IDServizioAddebitoAutomatico:", this.IDServizioAddebitoAutomatico,
                "; Company:", this.Company,
                "; ProductType:", this.ProductType,
                "; ServiceType:", this.ServiceType,
                "; DeviceType:", this.DeviceType,
                "; DeviceID:", this.DeviceID,
                "; ServiceID:", this.ServiceID,
                "; Blocked:", this.Blocked,
                "; Enabled:", this.Enabled,
                "; OrderID:", this.OrderID ?? string.Empty,
                "; RenewMessage:", this.RenewMessage ?? string.Empty);

            return toReturn;
        }
    }
}
