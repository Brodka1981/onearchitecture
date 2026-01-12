using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Core.EntityClient;
using Aruba.Managment.DAL.Contexts;
using Aruba.DAL.Common;

namespace Aruba.Managment.DAL.ReadDAL
{
    public class ArubaVoucherReadDAL : DalBase
    {
        #region Fields
        
        private string arubaVoucherContextConnectionString;
        private Lazy<ArubaVoucherEntities> arubaVoucherContext;
        
        #endregion Fields

        #region Properties

        private ArubaVoucherEntities ArubaVoucherFactory()
        {
            return new ArubaVoucherEntities(arubaVoucherContextConnectionString);
        }

        public ArubaVoucherEntities Context
        {
            get { return arubaVoucherContext.Value; }
        }

        

        #endregion Properties

        public ArubaVoucherReadDAL()
            : base("ArubaVoucher")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaVoucherEntities.Metadata
            };

            arubaVoucherContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaVoucherContext = new Lazy<ArubaVoucherEntities>(ArubaVoucherFactory);
            
        }

        
    }
}
