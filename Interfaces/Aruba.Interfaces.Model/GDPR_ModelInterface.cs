
using Aruba.Business.DTO;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Aruba.Interfaces.Model
{
    public class GDPR_ModelInterface : ModelInterfaceBase
    {
        readonly GDPRFullDAL _GDPRFullDAL = new GDPRFullDAL();

        public GDPR_ModelInterface(UserContext userContext)
            : base(userContext)
        { }

        public void SetGDPRContractsConsensus(SetGDPRContractsConsensusRequest request)
        {            
            if (request.Details != null)
            {
                var detailsSql = request.Details.Select(d => new GdprContractsConsensusDetailSqlData()
                {
                    IDInformativa = d.ContractId,
                    Consenso = d.Consensus,
                    IDCanaleContatto = (int)d.ChannelType                    
                }).ToList();

                var jsonConsensiString = JsonSerializer.ObjectToString<List<GdprContractsConsensusDetailSqlData>>(detailsSql);

                var res = _GDPRFullDAL.Context.USP_Consensi_Insert(jsonConsensiString, request.ServiceCode, request.ReferenceId, (byte)request.ReferenceType, request.Operator, request.IPAddress);
            }            
        }
    }    
}