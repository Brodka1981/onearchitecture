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
    public class OPCreateDummyMail : OperationBase<DTO.Dummy, ReadModel.DummyInfo, NullWorkflowOperationValidator<DTO.Dummy>>
    {
        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public OPCreateDummyMail(DTO.Dummy parameter)
            :base(parameter)
        {
        }

        public override void Run()
        {
            // Example
            var name = Parameter.Name;

            // For Testing Purpose
            if (ParentWorkflow != null && ParentWorkflow.GetWorkflowParameterValue<bool>("GenerateTestError"))
            {
                try
                {
                    int x = 0;
                    var i = 1 / x;
                }
                catch (Exception)
                {
                    throw new WorkflowOperationException(MessageCodesDummy.ERR_DUMMY_TEST);
                }
            }

            if (ParentWorkflow != null && ParentWorkflow.GetWorkflowParameterValue<bool>("GenerateTestRandomError"))
            {
                Random r = new Random();
                var i = r.Next(1, 100);
                if (i <= 10)
                {
                    try
                    {
                        int x = 0;
                        var i2 = 1 / x;
                    }
                    catch (Exception)
                    {
                        throw new WorkflowOperationException(MessageCodesDummy.ERR_DUMMY_TEST);
                    }
                }
            }

            var confPar = ConfigurationManager.AppSettings.Get("TestParameter");
            Result = new ReadModel.DummyInfo() { DummyID = 1, Name = "Aruba Test 1", PrefixCode = confPar };
        }

        public override void Reverse()
        {
            
        }

    }
}
