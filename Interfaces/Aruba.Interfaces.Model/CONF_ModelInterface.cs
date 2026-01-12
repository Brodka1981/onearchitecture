using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Model
{
    public class CONF_ModelInterface : ModelInterfaceBase
    {
        ArubaConfigFullDAL configDal = new ArubaConfigFullDAL();        

        public CONF_ModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public void UpdateCacheDateForCompany(DTO.CacheManagerConfig config){
            configDal.Context.UpdateCacheDateForCompany(config.CacheName, config.CompanyCode, config.CacheDate);
        }
    }
}