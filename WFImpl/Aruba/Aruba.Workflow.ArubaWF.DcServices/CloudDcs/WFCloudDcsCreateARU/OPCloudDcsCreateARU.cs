using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    //change OperationBase first param
    public class OPCloudDcsCreateARU : OperationBase<DTO.CloudDcsCreateARU, PostOrderMyDatacenterResult, NullWorkflowOperationValidator<DTO.CloudDcsCreateARU>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        TECHNO_COMM_ModelInterface _tCommModelInterface;
        TECHNO_SERV_ModelInterface _tServModelInterface;
        TECHNO_SERV_ReadModelInterface _tServReadModelInterface;
        public OPCloudDcsCreateARU(DTO.CloudDcsCreateARU parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface) : base(parameter)
        {
            _tCommModelInterface = technoCommModelInterface;
            _tServModelInterface = technoServModelInterface;
            _tServReadModelInterface = technoServReadModelInterface;
        }

        public override void Run()
        {
            var modelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var cReadModel = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            //Short circuit: if aru already present (and usually it would be like that!), it's ok and I can exit this operation
            var aruUsername = UserContext.IsCloudUser() ? UserContext.ProviderLogin : readModelInterface.GetAruUsernameByLogin(UserContext.IDLoginTechnorail.Value);
            
            if (string.IsNullOrEmpty(aruUsername))
            {
                bool isOrderCreatingARU = false;
                try
                {
                    isOrderCreatingARU = _tServReadModelInterface.IsOrderCreatingAru(Parameter.MultiOrderId, Parameter.Login);
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == -2)
                    {
                        //timeout
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CHECKORDERFAILS.AddPar(new string[] { Parameter.MultiOrderId, $"{sqlEx.Message}" }));
                    }
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CHECKORDERFAILS.AddPar(new string[] { Parameter.MultiOrderId, $"{ex.Message}" }));
                }

                try
                {
                    if (isOrderCreatingARU && !(UserContext.IsCloudUser()))
                    {
                        //check if user exists in CloudComputing, return enum 
                        ReadModel.Enums.CloudServiceState? cloudComputingUser = _tServReadModelInterface.GetCloudComputingStatusFromIdLogin((int)Parameter.Login);

                        var IdCloudComputingFromPreviewMultiorders = _tServReadModelInterface.GetIdCloudComputingFromPreviewMultiOrders((int)Parameter.Login);

                        if (cloudComputingUser.HasValue)
                        {
                            switch (cloudComputingUser)
                            {
                                case ReadModel.Enums.CloudServiceState.Active:
                                    //nothing to do, already exists a record in CloudComputing active (2) ignore this MO, 
                                    break;
                                case ReadModel.Enums.CloudServiceState.WaitingForPayment:
                                    //already exists a CloudComputing record with status = 6, just add the MO into table for activation
                                    if (IdCloudComputingFromPreviewMultiorders == null)
                                    {
                                        _tServModelInterface.EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(Parameter.MultiOrderId, (int)Parameter.Login, IdCloudComputingFromPreviewMultiorders, $"Record already in status 6 but not from SD workflow");

                                    }
                                    else
                                    {
                                        _tServModelInterface.EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(Parameter.MultiOrderId, (int)Parameter.Login, IdCloudComputingFromPreviewMultiorders, $"Record already in status 6 from another SD order");

                                    }
                                    break;
                                case ReadModel.Enums.CloudServiceState.InActivation:
                                    //record are in status 1 that mean migration is ongoing, set to elaborate it will be discard when login will be migrated
                                    _tServModelInterface.EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(Parameter.MultiOrderId, (int)Parameter.Login, IdCloudComputingFromPreviewMultiorders, $"Idlogin {Parameter.Login} is in Activation");
                                    break;
                            }
                        }
                        else
                        {
                            //order is a first order and no record in cloudComputing
                            _tServModelInterface.EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(Parameter.MultiOrderId, (int)Parameter.Login, null, string.Empty);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //_tServModelInterface.EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(Parameter.MultiOrderId, (int)Parameter.Login, null, $"Error:{ex.Message}");
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CHECKANDMAP_LOGIN_TO_ARU.AddPar($"{ex.Message}"));
                }
            }

            Result = Parameter;
        }

        public override void Reverse()
        {

        }
    }
}
