using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models
{
    public class SnapshotTask
    {
        public string dataset { get; set; }
        public string naming_schema { get; set; }
        public bool recursive { get; set; }

        public SnapshotSchedule schedule { get; set; }

        public bool allow_empty {  get; set; }
        public bool enabled { get; set; }


        public SnapshotTask()
        {
            recursive = false;
            enabled = true;
            allow_empty = true;
            schedule = null;
        }

        public SnapshotTask(bool enable, SnapshotSchedule mySchedule = null)
        {
            recursive = false;
            enabled = enable;
            allow_empty = true;
            schedule = mySchedule;
        }

        public void SetSchedule(string minute, string hour, string dom, string month, string dow)
        {
            schedule = new SnapshotSchedule(minute, hour, dom, month, dow);
        }

    }
}
