using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudUserType
    {
        #region Constructor
        public CloudUserType()
        {
            this.UserType = UserType.User;
            ResellerName = String.Empty;
            ResellerTag = String.Empty;
            IDTipoPagamentiFido = null;
        }

        #endregion

        #region  Properties
        /// <summary>
        /// Tipo Servizio Reseller/Utente Finale
        /// </summary>
        public UserType UserType
        {
            get;
            set;
        }

        /// <summary>
        /// Nome rivenditore
        /// </summary>
        public String ResellerName
        {
            get;
            set;
        }

        /// <summary>
        /// Prefisso rivenditore ad esempio ARU
        /// </summary>
        public String ResellerTag
        {
            get;
            set;
        }

        /// <summary>
        /// Tipo Pagamento
        /// </summary>
        public int? IDTipoPagamentiFido
        {
            get;
            set;
        }
        #endregion
    }
}
