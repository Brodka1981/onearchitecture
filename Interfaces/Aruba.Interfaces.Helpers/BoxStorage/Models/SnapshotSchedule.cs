using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models
{
    public class SnapshotSchedule
    {
        public string minute { get; set; }  //00 to 59
        public string hour { get; set; }    //00 to 23
        public string dom { get; set; }     //day of month - 1 to 31
        public string month { get; set; }   //1 to 12
        public string dow { get; set; }     //day of week - 1 to 7

        public SnapshotSchedule() { }
        public SnapshotSchedule(string minute, string hour, string dom, string month, string dow)
        {
            this.minute = minute;
            this.hour = hour;
            this.dom = dom;
            this.month = month;
            this.dow = dow;
        }
    }
}
