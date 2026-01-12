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
    public class AUTH_ModelInterface : ModelInterfaceBase
    {
        ArubaRegistryFullDAL registryDal = new ArubaRegistryFullDAL();

        //public AUTH_ModelInterface(int companyID)
        //    : base(companyID)
        //{
        //}

        public AUTH_ModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public string GeneratePasswordResetRequest(int userID, string createdBy)
        {
            var id = Guid.NewGuid().ToString();
            registryDal.Context.GeneratePasswordResetRequest(id, userID, createdBy);
            return id;
        }

        //public void GeneratePasswordResetRequest(int userID, string createdBy, string ssoToken)
        //{
        //    registryDal.Context.GeneratePasswordResetRequest(ssoToken, userID, createdBy);
        //}

        public void SetPasswordResetRequestAsProcessed(string token, string modifiedBy)
        {
            registryDal.Context.SetPasswordResetRequestAsProcessed(token, modifiedBy);
        }

        public void DeletePasswordResetToken(string token)
        {
            registryDal.Context.DeletePasswordResetToken(token);
        }
    }
}