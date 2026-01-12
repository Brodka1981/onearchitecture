using Aruba.DAL.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common
{
    public abstract class ModelInterfaceBase
    {
        public int? CompanyID 
        { 
            get
            {
                if (UserContext != null)
                    return UserContext.CompanyID;
                return null;
            }
        }
        
        public UserContext UserContext { get; private set; }
        public enCompatibilityLevel CompatibilityLevel 
        {
            get 
            {
                if (UserContext != null)
                    return UserContext.CompanyCompatibilityLevel;
                return enCompatibilityLevel.Undefined;
            }
        }

        public ModelInterfaceBase(UserContext userContext)
        {
            UserContext = userContext;
        }

        protected ModelInterfaceBase()//AMSASTS-135
        { }

        public static UserContext GetUserContext(string companyCode, string userName)
        {
            string originalTechnorailLogin = "";

            ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();
            var userContext = dalCommSys.Context.GetUserContext(companyCode, userName).Select(o => new UserContext()
            {
                UserID = o.UserId,
                UserName = o.UserName,
                UserStatus = o.StatusId,

                SubjectID = o.SubjectId,
                SubjectCode = o.SubjectCode,
                SubjectTypeID = o.SubjectTypeId,
                SubjectStatusID = o.SubjectStatusId,

                CompanyID = o.CompanyId,
                CompanyCode = o.CompanyCode,
                CompanyTypeID = o.CompanyTypeId,
                CompanyStatusID = o.CompanyStatusId,
                CompanyCompatibilityLevelId = o.CompanyCompatibilityLevelId,
                CompanyCerberoCompanyId = o.CompanyCerberoCompanyId,

                ParentCompanyBrandID = o.ParentSubjectBrandId,
                ParentCompanyBrandCode = o.ParentSubjectBrandCode,

            }).FirstOrDefault();

            if (userContext == null)
            {
                throw new Exception(string.Format("Company {0} not found", companyCode));
            }

            if (userContext.CompanyCompatibilityLevel == enCompatibilityLevel.OldArch)
            {
                //var serviceManager = new ServiceManager();
                if (!userContext.SubjectID.HasValue)
                {
                    //var loginService = serviceManager.GetLoginService();
                    //var loginResult = loginService.GetLoginByLogin(userName);
                    //if (!loginResult.Success)
                    //{
                    //    throw new Exception(string.Format("Login service error: {0}", loginResult.ResultMessage));
                    //}

                    var arubaTechnorailDAL = new ArubaTechnorailDAL();
                    
                    var uspCheckLoginResults = arubaTechnorailDAL.ArubaTechnorailContext.USP_NewArch_CheckLogin(userName).ToList();
                    if (uspCheckLoginResults == null || uspCheckLoginResults.Count() == 0)
                        throw new Exception(string.Format("Login {0} not found", userName));

                    var uspCheckLoginResult = uspCheckLoginResults.FirstOrDefault();
                    if (uspCheckLoginResult == null)
                        throw new Exception(string.Format("Login {0} not found", userName));

                    if (uspCheckLoginResult.IsDisabled.GetValueOrDefault())
                        throw new Exception(string.Format("Login {0} is disabled", userName));

                    if (uspCheckLoginResult.IsInBlackList.GetValueOrDefault())
                        throw new Exception(string.Format("Login {0} is in black list", userName));

                    userContext.IDAnagraficaTechnorail = uspCheckLoginResult.IDAnagrafica; // loginResult.Value.IDAnagrafica;
                    userContext.IDLoginTechnorail = uspCheckLoginResult.IDLogin; // loginResult.Value.IDLogin;
                    userContext.SubjectTypeID = (int)SubjectType.Customer;
                    userContext.SubjectStatusID = 1;
                    originalTechnorailLogin = uspCheckLoginResult.Login;

                    // Fix for oldarch
                    userContext.SubjectCode = userContext.IDAnagraficaTechnorail.ToString();
                }

                if (!userContext.UserID.HasValue)
                {
                    if (!string.IsNullOrEmpty(originalTechnorailLogin))
                        userContext.UserName = originalTechnorailLogin;
                    else
                        userContext.UserName = userName;
                    userContext.UserStatus = 1;
                }
            }
            else
            {
                if (!userContext.UserID.HasValue)
                {
                    throw new Exception(string.Format("User does not exist: {0}", userName));
                }
            }

            return userContext;
        }         
    }
}
