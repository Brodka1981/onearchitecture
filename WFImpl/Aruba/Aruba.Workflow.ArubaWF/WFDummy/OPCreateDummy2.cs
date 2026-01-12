using Aruba.Business.DTO;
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
    public class OPCreateDummy2 : OperationBase<DTO.Dummy, ReadModel.DummyInfo, NullWorkflowOperationValidator<DTO.Dummy>>
    {
        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public OPCreateDummy2(DTO.Dummy parameter)
            :base(parameter)
        {
        }

        public override void Run()
        {
            // Example
            var name = Parameter.Name;

            // For Testing Purpose
            if (Parameter.WaitForSeconds.HasValue)
            {
                var milliseconds = Parameter.WaitForSeconds.Value * 1000;
                if (milliseconds > 180000)
                    milliseconds = 180000;
                System.Threading.Thread.Sleep(milliseconds);
            }

            bool canGenerateError = true;
            if (Parameter.StopGenerateTestErrorAtAttemp.HasValue && CurrentAttemp >= Parameter.StopGenerateTestErrorAtAttemp.Value)
                canGenerateError = false;

            if (canGenerateError && Parameter.GenerateTestError)
            {
                throw new WorkflowOperationException(MessageCodesDummy.ERR_DUMMY_TEST);
            }

            if (canGenerateError && Parameter.GenerateTestRandomError)
            {
                Random r = new Random();
                var i = r.Next(1, 100);
                if (i <= 10)
                {
                    throw new WorkflowOperationException(MessageCodesDummy.ERR_DUMMY_TEST);
                }
            }

            var confPar = ConfigurationManager.AppSettings.Get("TestParameter");
            Result = new ReadModel.DummyInfo() { DummyID = 1, Name = "Aruba Test 1", PrefixCode = confPar };

            //var eventData = new Dummy() { DummyID = 1, Name = "Aruba Test 1", PrefixCode = confPar };
            //var evt = new EventBase() { EventName = "evt.Dummy", CompanyCode = UserContext.CompanyCode, BrandCode = UserContext.ParentCompanyBrandCode, UserName = UserContext.UserName, EventData = eventData};
            //var eventInfo = SendEventAsync(evt);
        }

        public override void Reverse()
        {
            
        }

    }
}
