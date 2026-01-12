using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo;

namespace Aruba.WebApi.Operator.Controllers
{
    public class OperatorServiceInfoController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.DedicatedServerInfo>> GetDedicatedServerInfo(string serverIp, int? orderId = null, string serverName = null)
        {

            var response = new ApiResponse<List<ReadModel.DedicatedServerInfo>>();
            var result = new List<ReadModel.DedicatedServerInfo>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                var servers = readModel.GetDedicatedServerIds(serverIp, orderId, serverName);

                //var listserver = new List<ReadModel.DedicatedServerId>();
                //listserver.Add(new ReadModel.DedicatedServerId { ServerId = 50230, ServerArticleId = 5703 });
                //servers = listserver;

                foreach (var server in servers)
                {
                    result.Add(readModel.GetDedicatedServerInfo(server.ServerId, server.ServerArticleId));
                }

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.DedicatedServerToActivate>> GetDedicatedServerToActivate()
        {
            var response = new ApiResponse<List<ReadModel.DedicatedServerToActivate>>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                var servers = readModel.GetDedicatedServerToActivate();

                var details = readModel.GetDedicatedServerToActivateDetails(string.Join(",", servers.Select(s => s.IdOrdine)));

                servers.ForEach(s => s.Items = details.Where(d => d.IdOrdine == s.IdOrdine).ToList());

                response.Body = servers;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.DedicatedServerPosition> GetServerListByRackPosition(
            int? serverFarmCode = null,
            int? islandCode = null,
            string room = null,
            string row = null,
            int? rack = null,
            bool? attivo = null,
            bool? spianato = null,
            bool? staccato = null)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerPosition>();

            if (serverFarmCode == null)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_REQUIREDFIELD);
                return response;
            }

            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);

                var serverPositions = readModel.GetServerListByRackPosition((int)serverFarmCode, islandCode, room, row, rack, attivo, spianato, staccato);

                response.Body = serverPositions;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETSERVERLISTBYRACKPOSITION_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.DedicatedServerInfoPosition>> GetDedicatedServerReboot()
        {

            var response = new ApiResponse<List<ReadModel.DedicatedServerInfoPosition>>();
            var result = new List<ReadModel.DedicatedServerInfoPosition>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                var servers = readModel.GetRiavviiSD_Position();

                foreach (var server in servers)
                {
                    result.Add(readModel.GetDedicatedServerInfoPosition(server));
                }

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.DedicatedServerInfo>> GetDedicatedServerExpired(string listType)
        {

            var response = new ApiResponse<List<ReadModel.DedicatedServerInfo>>();
            var result = new List<ReadModel.DedicatedServerInfo>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                 result = readModel.GetDedicatedServerIdsBylistType(listType);



                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<string>> GetDedicatedServerUpDowngrade()
        {

            var response = new ApiResponse<List<string>>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);

                response.Body = readModel.GetDedicatedServerUpDowngrade();
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETDEDICATEDSERVERINFO_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.MultiSearchResult>> GetLoginServices(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                return new ApiResponse<List<ReadModel.MultiSearchResult>>(MessageCodesOperatorServiceInfo.VLD_OPERATORSERVICEINFO_GETLOGINSERVICES_LOGINREQUIRED);
            }

            var response = new ApiResponse<List<ReadModel.MultiSearchResult>>();

            try
            {
                var technoOperReadModelInterface = new TECHNO_OPER_ReadModelInterface(UserContext);

                int orderTypeAllOrders = 1;

                response.Body = technoOperReadModelInterface.GetMultiSearchData(idAnagrafica: null, includeCanceled: false, login: login.Trim(), orderId: null, orderType: orderTypeAllOrders, filter: null);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETLOGINSERVICES_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}