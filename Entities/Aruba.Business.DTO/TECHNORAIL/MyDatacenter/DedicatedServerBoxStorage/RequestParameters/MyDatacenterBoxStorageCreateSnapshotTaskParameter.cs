using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterBoxStorageCreateSnapshotTaskParameter
    {
        public int IdBoxStorage { get; set; }
        
        public string DatasetName { get; set; }

        public int LifeTimeValue { get; set; }

        public bool Enabled { get; set; }

        public Enums.LifeTimeUnits LifeTimeUnit {  get; set; } 

        public MyDatacenterBoxStorageSnapshotTaskSchedule SnapshotSchedule { get; set; }

        public MyDatacenterBoxStorageCreateSnapshotTaskParameter() 
        {
            Enabled = true;
        }
    }
}
