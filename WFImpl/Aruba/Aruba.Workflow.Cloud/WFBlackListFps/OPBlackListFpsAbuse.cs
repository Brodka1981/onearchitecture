using System;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.WsAdminMaster;
using Aruba.Workflow.Cloud.Common;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPBlackListFpsAbuse : OperationBase<DTO.BlacklistFps, RM.BlacklistFpsResult, NullWorkflowOperationValidator<DTO.BlacklistFps>>
    {
        const string STATE_KEY = "BLACKLIST_LOGIN_CLOUD_ABUSE";

        WsAdminMasterClient _adminMasterClient;
        TECHNO_CLOUD_ReadModelInterface _technoCloudRM;
        TECHNO_CUST_ReadModelInterface _technoCustRM;
        CUST_ReadModelInterface _custRM;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPBlackListFpsAbuse(DTO.BlacklistFps parameter) : base(parameter)
        {
        }

        public override void Reverse()
        { }

        bool IsToBeRemoved(MasterUser mu)
        {
            var status = mu.Status.ToLowerInvariant();
            return status == "reactivated";
        }

        bool IsToBeInserted(MasterUser mu)
        {
            var status = mu.Status.ToLowerInvariant();
            if (status == "suspended" || status == "deleted")
            {
                return _technoCloudRM.IsAbuse(mu.UserId);
            }
            return false;
        }

        FPSWebApiCaller.InsertInCloudBlacklistRequest Map(MasterUser u)
        {
            string email = null, cell = null, tel = null;

            var cc = _technoCloudRM.GetCloudComputingByUserID(u.UserId);
            if (cc != null)
            {
                var idAnagrafica = _technoCustRM.GetAnagraficaIDByLoginId(cc.IDLogin);
                if (idAnagrafica != null)
                {
                    var anag = _custRM.GetAnagraficaByIDAnagrafica(idAnagrafica.Value);
                    if (anag != null)
                    {
                        email = anag.Email;
                        cell = anag.Cell;
                        tel = anag.Telefono;
                    }
                }
            }

            return new FPSWebApiCaller.InsertInCloudBlacklistRequest
            {
                AccountCloud = u.Username,
                EmailComunicazioni = u.Email,
                CellulareComunicazioni = u.MobileNumber,
                EmailAnagrafica = email,
                CellulareAnagrafica = cell,
                TelefonoAnagrafica = tel
            };
        }

        BlackListUpdaterBase.QueryResult QueryFn(DateTime fromDate, int pageNum, int batchSize)
        {
            var r = _adminMasterClient.GetArubaUsersWithChangedStatus(new GetArubaUsersWithChangedStatusFilters
            {
                DtRiferimento = fromDate,
                Pagination = new Pagination { Take = batchSize, Skip = (pageNum - 1) * batchSize }
            });

            if (!r.Success)
                throw new Exception($"WsAdminMaster Response: {r.ResultCode} - {r.ResultMessage}");

            return new BlackListUpdaterBase.QueryResult
            {
                ToBeInserted = r.Value.Items.Where(IsToBeInserted).Select(Map).ToList(),
                ToBeRemoved = r.Value.Items.Where(IsToBeRemoved).Select(c => c.Username).ToList(),
            };
        }

        public override void Run()
        {
            _technoCloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _technoCustRM = new TECHNO_CUST_ReadModelInterface(UserContext);
            _custRM = new CUST_ReadModelInterface(UserContext);

            using (_adminMasterClient = new ServiceManager().GetWsAdminMasterClient())
            {
                Result = new BlackListUpdaterCloudAbuse(
                            wf: ParentWorkflow,
                            stateKey: STATE_KEY,
                            queryFn: QueryFn,
                            parameter: Parameter
                         )
                         .Run();
            }
        }
    }
}
