using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSetEndlessUser : OperationBase<
        DTO.SetEndlessUserRequest, object,
        NullWorkflowOperationValidator<DTO.SetEndlessUserRequest>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OPSetEndlessUser(DTO.SetEndlessUserRequest parameter)
            : base(parameter)
        { }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {            
            var serviceManager = new ServiceManager();

            var request = new ServiceReferences.WsAdminMaster.SetEndlessUserRequest
            {
                UserID = Parameter.UserId,
                Enabled = Parameter.Enabled,
                Type = Parameter.Type,
                ExpirationDate = Parameter.ExpirationDate
            };

            using (var wsAdmin = serviceManager.GetWsAdminMasterClient())
            {
                var setResult = wsAdmin.SetEndlessUsers(request);
                if (!setResult.Success)
                    throw new Exception(setResult.ResultMessage);

            }

            //Inserimento note

            TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            TECHNO_CLOUD_ModelInterface TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);

            var aruCC = TechnoCloudRMI.GetCloudComputingByUserID(Parameter.UserId);

            try
            {
                TechnoCloudMI.InsertNote(aruCC.IDCloudComputing, "CloudComputing", Parameter.Note, Parameter.OperatorName);
            }
            catch
            {
                //se fallisce la InsertNote non importa
            }

        }
    }
}
