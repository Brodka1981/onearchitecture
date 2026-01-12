using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.WsAdminService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid;


namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OPCloudDcsSetCloudDcsUsername : OperationBase<DTO.CloudDcsSetCloudDcsUsernameParameter, bool, NullWorkflowOperationValidator<DTO.CloudDcsSetCloudDcsUsernameParameter>>
    {
        const int IDTIpoPagamentoCredito = (int)ArubaPaymentTypes.Credito;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        TECHNO_SERV_ModelInterface _technoServModelInterface;
        TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        //private TECHNO_CLOUD_ModelInterface technoCloudModelInterface;

        public OPCloudDcsSetCloudDcsUsername(DTO.CloudDcsSetCloudDcsUsernameParameter parameter) : base(parameter)
        {

        }

        public override void Run()
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            string cloudComputingUsername = string.Empty;
            try
            {
                foreach (var idMultiOrdine in Parameter.Multiorders)
                {
                    cloudComputingUsername = tReadModel.GetUsernameFromMultiOrdine(idMultiOrdine);
                    if (string.IsNullOrEmpty(cloudComputingUsername))
                    {
                        continue;
                        //throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNOTACTIVEINCLOUDCOMPUTING.AddPar(new string[] { idMultiOrdine }));  
                    }
                    //UpdateCloudDcsUsername(tReadModel.ServicesToBeUpdated(idMultiOrdine), cloudComputingUsername);
                }

                foreach (var order in Parameter.Orders)
                {
                    //check ARU
                    cloudComputingUsername = tReadModel.GetUsernameFromMultiOrdine(string.Empty, order);
                    if (string.IsNullOrEmpty(cloudComputingUsername))
                    {
                        continue;
                        //throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNOTACTIVEINCLOUDCOMPUTING.AddPar(new string[] { idMultiOrdine }));  
                    }

                    //UpdateCloudDcsUsername(tReadModel.ServicesToBeUpdated(string.Empty, order), cloudComputingUsername);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SETCLOUDDCSUSERNAME.AddPar(new string[] { $"{ex.Message}" }));
            }
        }

        public override void Reverse()
        {

        }

        public void UpdateCloudDcsUsername(List<MyDatacenterOrderInfoForCloudDcsUpdate> servicesToUpdate, string cloudComputingUsername)
        {
            string tableName = string.Empty;
            string idTableName = string.Empty;
            foreach (var s in servicesToUpdate)
            {
                //serviceId = s.IdServizio;
                switch ((int)s.IdArticolo)
                {
                    case 6192:
                        //update switch
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Switch, s.IdServizio, cloudComputingUsername);
                        break;

                    case 6193:
                        //update firewall
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Firewall, s.IdServizio, cloudComputingUsername);
                        break;

                    //case 6166:
                    //    //update smartstorage
                    // _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.BoxStorage, s.IdServizio, cloudComputingUsername);
                    //    break;

                    case 35:
                        //update server
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Server, s.IdServizio, cloudComputingUsername);
                        break;

                    default:
                        throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVICENOTMAPPED.AddPar(new string[] { s.IdServizio.ToString(), s.IdArticolo.ToString() }));
                        //break;
                }
            }
        }
    }
}