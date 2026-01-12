using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel.Cache;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel.CONNECTIVITY;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Managment.DAL.Contexts;

namespace Aruba.Interfaces.ReadModel
{
    public class GDPR_ReadModelInterface : ModelInterfaceBase
    {
        private GDPRReadDAL GDPRReadDal = new GDPRReadDAL();        

        public GDPR_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {            
        }

        public List<GdprContractConsensusAutoAffini> GetContractConsensusAutoAffini(string contractCode)
        {
            GDPRReadDal.Context.Database.CommandTimeout = 10000;
            return GDPRReadDal.Context.USP_GetConsensiInformativaAutoAffini(contractCode).Select(c => new GdprContractConsensusAutoAffini()
            {
                ChannelId = c.IDCanaleContatto,
                ContractConsensusId = c.IDConsenso,
                ContractId = c.IDInformativa,
                IsAutoAffini = c.IsAutoAffini ?? false,
                ReferenceId = c.IdRiferimento,
                Consensus = c.Consenso
            }).ToList();
        }

        public List<GdprContractSignature> GetGdprLegalContracts(string serviceCode, string languageIsoCode = null, string contractCode = null)
        {
            return GDPRReadDal.Context.USP_GetInformative(serviceCode, languageIsoCode, contractCode).Select(c => new GdprContractSignature()
            {
                ContractId = c.IDInformativa,
                ContractTypeCode = c.CodiceInformativa,
                LanguageIsoCode = c.Lingua,
                FrontEndUri = c.FileURLFrontEnd,
                BackEndUri = c.FileURLBackEnd,
                Text = c.TestoFrontEnd,
                Version = c.Versione ?? 0,
                IsMandatory = c.Obbligatorio,
                OrderIndex = c.Ordinamento,
                ImplicitConsensus = c.ConsensoImplicito ?? false,
                TextDetail = c.TestoDettaglioFrontEnd
            }).ToList();            
        }

        public List<GdprConsensiDati> GetConsensiDati(byte IdTipoRiferimento, int IdRiferimento, string CodiceInformativa)
        {
            return GDPRReadDal.Context.USP_GetConsensiDati(IdTipoRiferimento, IdRiferimento, CodiceInformativa).Select(c => new GdprConsensiDati()
            {
                IDInformativa = c.IDInformativa ,
                CodiceInformativa = c.CodiceInformativa,
                Consenso = c.Consenso,
                IDCanaleContatto = c.IDCanaleContatto 
            }).ToList();
        }
    }
}