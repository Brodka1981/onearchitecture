using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterOrderInfoForCloudComputing
    {
        public int IdOrdine { get; set; }
        public int? IdPagamento { get; set; }
        public int IdLogin { get; set; }

    }

    public enum CloudComputingStatusToElaborate
    {
        ToDo,
        AlreadyEnqueue,
        Done,
        Error,
        InActivation,
        MultipleRecords
    }
}
