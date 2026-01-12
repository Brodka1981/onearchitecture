using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSmartStorageSnapshotTaskSchedule
    {
        [Range(0, 59)]
        public int Minutes { get; set; }  //0 to 59

        [Range(0, 23)]
        public int? Hours { get; set; }    //0 to 23

        [Range(1, 31)]
        public int? DayOfMonth { get; set; }     //day of month - 1 to 31

        [Range(1, 12)]
        public int? Month { get; set; }   //1 to 12

        [Range(0, 7)]
        public int? DayOfWeek { get; set; }     //day of week - 0 to 7, 0 and 7 is Sunday

        public CloudDcsSmartStorageSnapshotTaskSchedule() { }

        public MyDatacenterBoxStorageSnapshotTaskSchedule ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageSnapshotTaskSchedule()
            {
                DayOfMonth = this.DayOfMonth,
                DayOfWeek = this.DayOfWeek,
                Hours = this.Hours,
                Minutes = this.Minutes,
                Month = this.Month
            };

            return result;

        }

    }
}
