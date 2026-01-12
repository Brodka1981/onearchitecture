using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    class OPInsertAbuseCloud : OperationBase<DTO.AbuseCloud, int, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public OPInsertAbuseCloud(DTO.AbuseCloud parameter) : base(parameter) { }
        public override void Reverse() { }

        public override void Run()
        {
            Result = 0;
            try
            {
                TECHNO_CLOUD_ReadModelInterface a = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                CloudComputing cloudComputing = null;
                if (Parameter.UserID.HasValue)
                {
                    cloudComputing = a.GetCloudComputingByUserID(Parameter.UserID.Value);
                }

                if (cloudComputing == null && Parameter.OrderId.HasValue)
                {
                    cloudComputing = a.GetCloudComputingByOrderID(Parameter.OrderId.Value);
                }

                if (cloudComputing == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_USER_NOT_FOUND_IN_CLOUDCOMPUTING);
                }


                Parameter.IDLogin = cloudComputing.IDLogin;

                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);

                // if it's an order abuse check whether there's one open abuse for the same order id
                // and block th e insert
                if (Parameter.IDTipoSegnalazione == 1)
                {
                    var check = a.GetAbuseCloud(new DTO.GetAbuseCloudRequest
                    {
                        OrderId = Parameter.OrderId,
                        IDsTipoSegnalazione = new List<int>() {1},
                        IDsStatoSegnalazione = new List<int>() {1, 2, 3, 4, 8}
                    });

                    if (check.Items.Any())
                    {
                        throw new WorkflowOperationException(
                            MessageCodesCloud.ERR_CLOUD_ABUSE_ALREADY_OPEN_SAME_ORDER.AddPar(Parameter.OrderId));
                    }


                }

                var res = cloudModelInterface.InsertAbuseCloud(Parameter);

                Result = res;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    SystemException = e
                };
            }
        }
    }
}
