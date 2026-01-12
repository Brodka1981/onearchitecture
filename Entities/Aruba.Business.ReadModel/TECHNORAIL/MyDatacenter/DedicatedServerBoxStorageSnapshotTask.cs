using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageSnapshotTask
    {
        public int SnapshotTaskId { get; set; }
        //public string Name { get; set; }
        public string DatasetName { get; set; }
        public DateTime? CreationDate { get; set; }
        public bool Enabled { get; set; }
        public int Iterations { get; set; }
        public string ScheduleType { get; set; }
        public SnapshotTaskSchedule Schedule { get; set; }

        public DedicatedServerBoxStorageSnapshotTask() { }

        public class SnapshotTaskSchedule 
        {
            public int Minutes { get; set; }
            public int? Hours { get; set; }
            public int? DayOfMonth { get; set; }
            public int? Month { get; set; }
            public int? DayOfWeek { get; set; }

            public SnapshotTaskSchedule() { }

            public SnapshotTaskSchedule(int minutes, int hours, int? dayOfMonth, int? month, int? dayOfWeek)
            {
                Minutes = minutes;
                Hours = hours;
                DayOfMonth = dayOfMonth;
                Month = month;
                DayOfWeek = dayOfWeek;
            }

            public SnapshotTaskSchedule(string minutes, string hours = "", string dayOfMonth = "", string month = "", string dayOfWeek = "")
            {
                Minutes = Convert.ToInt32(minutes);
                Hours = hours == "*" ? (int?)null : Convert.ToInt32(hours);
                DayOfMonth = dayOfMonth == "*" ? (int?)null : Convert.ToInt32(dayOfMonth);
                Month = month == "*" ? (int?)null : Convert.ToInt32(month);
                DayOfWeek = dayOfWeek == "*" ? (int?)null : Convert.ToInt32(dayOfWeek);
            }
        }
    }
}
