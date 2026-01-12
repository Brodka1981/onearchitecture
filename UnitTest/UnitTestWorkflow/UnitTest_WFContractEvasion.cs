using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.WFContract;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFContractEvasion : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFContractEvasion_OK()
        {
            //{"ContractId":2622,"VersionId":1,"EvasionDate":"2022-12-19T01:00:00+01:00","ResourceAssignmentDatesKind":0,
            //"ServiceItemsToEvade":[{"ServiceId":29526,"ServiceItemId":283487}],"ServiceItemSubstitutions":null,"SendMail":null}

            DTO.CommercialContractEvasion contract = new DTO.CommercialContractEvasion()
            {
                ContractId = 1524,
                VersionId = 2,
                EvasionDate = System.DateTime.Parse("2022-10-12T00:00:00+01:00")
            };

            contract.ServiceItemsToEvade = new List<ServiceItemToEvade>()
            {
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321574 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321575 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321576 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321577 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321578 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321579 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321580 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321581 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321582 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321583 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321584 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321585 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321586 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321587 },
                new ServiceItemToEvade { ServiceId = 32136,  ServiceItemId = 321594 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321588 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321589 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321590 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321591 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321592 },
                new ServiceItemToEvade { ServiceId = 32137,  ServiceItemId = 321593 },
            };


            /*
            //var stringParameter = "{\"ContractId\":1115,\"VersionId\":1,\"EvasionDate\":\"2022-02-15T01:00:00+01:00\",\"ResourceAssignmentDatesKind\":0,\"ServiceItemsToEvade\":[{\"ServiceId\":23868,\"ServiceItemId\":246097},{\"ServiceId\":23868,\"ServiceItemId\":246098},{\"ServiceId\":23868,\"ServiceItemId\":246099},{\"ServiceId\":23868,\"ServiceItemId\":246109},{\"ServiceId\":23868,\"ServiceItemId\":246110}],\"ServiceItemSubstitutions\":null,\"SendMail\":null}";
            //Aruba.Business.DTO.CommercialContractEvasion contract = Aruba.JsonSerializer.StringToObject<Aruba.Business.DTO.CommercialContractEvasion>(stringParameter);
            Aruba.Business.DTO.CommercialContractEvasion contract = new CommercialContractEvasion
            {
                ContractId = 1339,
                VersionId = 1,
                EvasionDate = System.DateTime.Parse("2022-09-23T12:20:00+02:00"),
                ResourceAssignmentDatesKind = 0,
                ServiceItemsToEvade = new List<ServiceItemToEvade>{
                    new ServiceItemToEvade{
                        ServiceId= 27505,
                        ServiceItemId= 280459
                    },
                    new ServiceItemToEvade{
                        ServiceId= 27505,
                        ServiceItemId= 280460
                    }
                },
                ServiceItemSubstitutions = null,
                SendMail = null
            };
            */

            var messageBrokerRequest = GetMessageBrokerRequest(contract, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFContractEvasion(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}