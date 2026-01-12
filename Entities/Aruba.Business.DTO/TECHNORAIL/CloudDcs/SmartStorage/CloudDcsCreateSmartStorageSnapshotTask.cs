using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsCreateSmartStorageSnapshotTask
    {
        public int Id { get; set; }

        public string SmartFolderName { get; set; }

        public int LifeTimeValue { get; set; }

        public bool Enabled { get; set; }

        public Enums.LifeTimeUnits LifeTimeUnit { get; set; }

        public CloudDcsSmartStorageSnapshotTaskSchedule SnapshotSchedule { get; set; }

        public CloudDcsCreateSmartStorageSnapshotTask()
        {
            Enabled = true;
        }

        public MyDatacenterBoxStorageCreateSnapshotTaskParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageCreateSnapshotTaskParameter()
            {
                DatasetName = this.SmartFolderName,
                Enabled = this.Enabled,
                IdBoxStorage = this.Id,
                LifeTimeUnit = this.LifeTimeUnit,
                LifeTimeValue = this.LifeTimeValue,
                SnapshotSchedule = this.SnapshotSchedule.ToMyDatacenterParameter()
            };

            return result;
        }
    }
}
