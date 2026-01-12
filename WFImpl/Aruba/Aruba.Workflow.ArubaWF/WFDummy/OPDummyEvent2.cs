using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFDummy
{
    public class OPDummyEvent2 : OperationBase<DTO.Dummy, ReadModel.DummyInfo, NewDummyValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDummyEvent2(DTO.Dummy parameter) : base(parameter) { }

        public override void Run()
        {
            var confPar = ConfigurationManager.AppSettings.Get("TestParameter");

            int dammyID = 1; // Dal.InsertDummy(Result.DummyID)
            Result = new ReadModel.DummyInfo() { DummyID = dammyID, Name = "Aruba Test 1", PrefixCode = confPar };
        }

        public override void Reverse()
        {
            if (Result != null)
            {
                // Dal.DeleteDummy(Result.DummyID)
            }
        }
    }
}
