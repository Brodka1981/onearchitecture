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
    public class OPSetBloccoFatturazione : OperationBase<
        DTO.SetBloccoFatturazioneRequest, ReadModel.SetBloccoFatturazioneResponse,
        NullWorkflowOperationValidator<DTO.SetBloccoFatturazioneRequest>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public OPSetBloccoFatturazione(DTO.SetBloccoFatturazioneRequest parameter)
            : base(parameter)
        { }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            Result = new ReadModel.SetBloccoFatturazioneResponse();

            var serviceManager = new ServiceManager();

            using (var wsAdmin = serviceManager.GetWsAdminService())
            {
                var getUserResult = wsAdmin.GetUserById(Parameter.UserId);
                if (!getUserResult.Success)
                    throw new Exception(getUserResult.ResultMessage);

                if (getUserResult.Value == null)
                    throw new Exception("User is null");

                if (getUserResult.Value.Status != ServiceReferences.WsAdminService.UserStatus.Active)
                    throw new Exception("User is not active");

                Result.UserId = Parameter.UserId;
                Result.UserName = getUserResult.Value.Username;
            }

            var technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            var cloudComputings = technoCloudReadModelInterface.GetAllCloudComputingByUserID(Parameter.UserId);
            if (!cloudComputings.Any(cc => cc.ServiceState == ReadModel.Enums.CloudServiceState.Active))
            {
                Result.Message = "Unable to find an active cloud computing. Update not performed.";
            }
            else 
            {
                technoCloudModelInterface.SetBloccoFatturazione(
                    Parameter.UserId,
                    Parameter.BloccoFatturazione);

                Result.Success = true;
            }
        }
    }
}
