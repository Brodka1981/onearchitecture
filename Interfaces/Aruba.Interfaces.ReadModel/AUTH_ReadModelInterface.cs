using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.ServiceReferences;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;

namespace Aruba.Interfaces.ReadModel
{
    public class AUTH_ReadModelInterface : ModelInterfaceBase
    {
        public class Operation
        {
            public int OperationID { get; set; }
            public string Controller { get; set; }
            public string Action { get; set; }

            public List<Role> Roles { get; set; }
        }

        public class Role
        {
            public int RoleID { get; set; }
            public string Description { get; set; }
        }

        ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
        ArubaRegistryReadDAL dalRegistry = new ArubaRegistryReadDAL();
        ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        private static List<Role> _roles = null;
        private static List<Operation> _operations = null;
        private static object objLock = new object();
        
        public int? BrandID { get; set; }
        
        public AUTH_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }
        
        public bool IsOperationAuthorized(string serviceName, string operationName, int roleID)
        {
            //return dalRegistry.Context.IsOperationAuthorized(serviceName, operationName, roleID).First().Value;

            var operations = GetOperations();

            return operations.Any(o =>
                o.Controller.Equals(serviceName, StringComparison.InvariantCultureIgnoreCase)
                && o.Action.Equals(operationName, StringComparison.InvariantCultureIgnoreCase)
                && o.Roles.Any(r => r.RoleID == roleID));
        }

        public bool IsOperationAuthorized(string serviceName, string operationName, List<UserRole> userRoles)
        {
            //return dalRegistry.Context.IsOperationAuthorized(serviceName, operationName, roleID).First().Value;

            var operations = GetOperations();
            return operations.Any(o =>
                o.Controller.Equals(serviceName, StringComparison.InvariantCultureIgnoreCase)
                && o.Action.Equals(operationName, StringComparison.InvariantCultureIgnoreCase)
                && o.Roles.Any(r => userRoles.Any(r2 => r2.RoleID == r.RoleID)));
        }

        public List<UserRole> GetUserRoles(int userId)
        {
            var userRoles = new List<UserRole>();

            userRoles = dalRegistry.Context.GetAuthUserRoles(userId).Select(p => new UserRole() 
            {
                UserRoleID = p.UserRoleID,
                Username = p.Username,
                RoleID = p.RoleID,
                RoleName = p.Description,
                UserId = p.UserId.GetValueOrDefault()

            }).ToList();

            return userRoles;
        }

        public User GetUserByUsername(string username, int companyID)
        {
            return dalRegistry.Context.GetUserByUsername(username, companyID).Select(us => new User()
            {
                UserId = us.UserId,
                Username = us.Username,
                CompanyId = us.CompanyId,
                SubjectId = us.SubjectId,
                StatusId = us.StatusId
            }).FirstOrDefault();
        }

        public User GetUserByID(int userID, int companyID)
        {
            return dalRegistry.Context.GetUserByUserId(userID).Select(us => new User()
            {
                UserId = us.UserId,
                Username = us.Username,
                CompanyId = us.CompanyId,
                StatusId = us.StatusId
            }).FirstOrDefault();
        }

        public int? GetUserId(string username, int companyID)
        {
            int? result = null;

            var user = dalRegistry.Context.GetUserByUsername(username, companyID).FirstOrDefault();

            if (user != null)
            {
                return user.UserId;
            }

            return result;
        }

        public bool IsCustomerLoginValidByBrand(string username, int companyID, int brandID, out int? customerID)
        {
            customerID = (int?)dalCommSys.Context.GetCustomerIDByLoginByBrand(username, companyID, brandID).FirstOrDefault();

            if (customerID != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public bool ValidatePasswordResetToken(string token, int tokenValidityHours)
        {
            ObjectParameter IsValid = new ObjectParameter("IsValid", typeof(bool));
            dalRegistry.Context.ValidatePasswordResetToken(token, tokenValidityHours, IsValid);

            return (bool)IsValid.Value;
        }

        public PasswordResetRequest GetPasswordResetRequestByToken(string token)
        {
            return dalRegistry.Context.GetPasswordResetRequestByToken(token).Select(p => new PasswordResetRequest()
                {
                    PasswordResetRequestID = p.PasswordResetRequestID,
                    RequestToken = p.RequestToken,
                    UserID = p.UserID,
                    IsProcessed = p.IsProcessed,
                    CreatedOnUtc = p.CreatedOnUtc,
                    CreatedBy = p.CreatedBy,
                    ModifyOnUtc = p.ModifyOnUtc,
                    ModifiedBy = p.ModifiedBy
                }).FirstOrDefault();
        }

        public LoggedUserInfo GetCustomerInfo(string username)
        {
            if (CompatibilityLevel == enCompatibilityLevel.NewArch)
            {
                var results = dalCommSys.Context.GetLoggedCustomerInfo(username, this.CompanyID).ToList();

                LoggedUserInfo ret = new LoggedUserInfo();

                if (results != null && results.Any())
                {
                    var result = results.FirstOrDefault();

                    SubjectLegalType customerType = (SubjectLegalType)result.SubjectIdentityLegalTypeId;

                    ret.Email = result.Email;
                    ret.Username = result.UserName;

                    switch (customerType)
                    {
                        case SubjectLegalType.Individual:
                            ret.Name = result.FirstName + " " + result.LastName;
                            break;
                        case SubjectLegalType.Freelance:
                            ret.Name = result.FirstName + " " + result.LastName;
                            break;
                        case SubjectLegalType.Company_Business:
                            ret.Name = result.BusinessName;
                            break;
                        case SubjectLegalType.IndividualBusiness:
                            ret.Name = result.FirstName + " " + result.LastName;
                            break;
                        default:
                            break;
                    }

                }
                else
                {
                    ret.Username = username;
                }


                return ret;
            }
            else
            {
                var userInfo = dalTechnorail.ArubaTechnorailContext.USP_GetUserInfo(username).FirstOrDefault();
                if (userInfo != null)
                {
                    return new LoggedUserInfo()
                    {
                        Email = userInfo.Email,
                        Username = userInfo.Login,
                        Name = userInfo.Nome + " " + userInfo.CognomeRs,
                        Language = userInfo.Language,
                        CloudCompanyId = userInfo.CloudCompanyId,
                        ParentCloudCompanyId = userInfo.ParentCloudCompanyId
                    };
                }

                return null;
            }
            
        }
        
        public List<OperationAuthorization> GetOperationAuthorizations(int userId)
        {
            return dalRegistry.Context.GetOperationAuthorizations(userId).Select(r => new OperationAuthorization()
            {
                IsAuthorized = r.IsAllowed.GetValueOrDefault(),
                OperationName = r.OperationName,
                ServiceName = r.ServiceName
            }).ToList();

        }
        
        public bool IsUserExisting(string username)
        {
            return dalRegistry.Context.IsUserExisting(username, UserContext.CompanyID).First().Value;
        }
        
        public List<UserRole> GetUserRolesByName(string roleDescription)
        {
            var userRoles = new List<UserRole>();

            //userRoles = dalRegistry.Context.GetRoleByName(roleDescription).Select(p => new UserRole()
            //{
            //    //UserRoleID = p.UserRoleID is Null
            //    //Username = p.Username is Null
            //    RoleID = p.RoleID,
            //    RoleName = p.Description,
            //    //UserId = p.UserId.GetValueOrDefault() is Null

            //}).ToList();

            var roles = GetRoles();

            userRoles = roles.Where(x => x.Description.Equals(roleDescription, StringComparison.InvariantCultureIgnoreCase)).Select(p => new UserRole()
            {
                //UserRoleID = p.UserRoleID is Null
                //Username = p.Username is Null
                RoleID = p.RoleID,
                RoleName = p.Description,
                //UserId = p.UserId.GetValueOrDefault() is Null

            }).ToList();

            return userRoles;
        }
        
        public List<OperationAuthorization> GetOperationAuthorizationsByRoleName(string roleDescription)
        {
            //return dalRegistry.Context.GetOperationAuthorizationsByRoleName(roleDescription).Select(r => new OperationAuthorization()
            //{
            //    IsAuthorized = r.IsAllowed.GetValueOrDefault(),
            //    OperationName = r.OperationName,
            //    ServiceName = r.ServiceName
            //}).ToList();

            var operations = GetOperations();

            return operations.Select(o => new OperationAuthorization()
            {
                IsAuthorized = o.Roles.Any(r => r.Description.Equals(roleDescription, StringComparison.InvariantCultureIgnoreCase)),
                ServiceName = o.Controller,
                OperationName = o.Action
            }).ToList();

        }

        public List<OperationAuthorization> GetOperationAuthorizationsByUserRoles(List<UserRole> userRoles)
        {
            var operations = GetOperations();

            return operations.Select(o => new OperationAuthorization()
            {   
                IsAuthorized = o.Roles.Any(r => userRoles.Any(r2 => r2.RoleID == r.RoleID)),
                ServiceName = o.Controller,
                OperationName = o.Action
            }).ToList();

        }

        public string GetHashPwdFromCerbero(string clientIP, string pwd)
        {
            bool pw_hash = ConfigurationManager.AppSettings["MailFreeRestorePassword.pw_hash"].ToBool(true);

            if (!pw_hash)
            {
                return pwd;
            }
            else
            {
                var serviceManager = new ServiceManager();
                var cerberoService = serviceManager.GetCerberoService();

                cerberoService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CerberoUserName"];
                cerberoService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["CerberoUserPassword"];

                var res = cerberoService.ConvertToHashed(new Aruba.ServiceReferences.CerberoService.ConvertToHashedRequest()
                {
                    ConvertType = Aruba.ServiceReferences.CerberoService.ConvertToHashedRequest.eConvertType.standard,
                    Password = pwd,
                    IPRequest = clientIP,
                });

                if (res.ResponseResult.Success)
                {
                    return res.ResponseData.hashedValue;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_FREEMAIL_RESETPSW_HASH_FAILED);
                }
            }
        }
                
        private static void LoadOperationsAndRoles()
        {
            if (_operations == null || _roles == null)
            {
                lock (objLock)
                {
                    if (_operations == null || _roles == null)
                    {
                        ArubaRegistryReadDAL dalRegistryLoadCache = new ArubaRegistryReadDAL();
                        var ops = dalRegistryLoadCache.Context.GetOperationsAndRoles().ToList();

                        _roles = ops.GroupBy(x => new { RoleID = x.RoleID, Description = x.Description }).Select(x => new Role() { RoleID = x.Key.RoleID, Description = x.Key.Description }).ToList();

                        _operations = ops
                            .GroupBy(x => new { OperationID = x.OperationID, Controller = x.ServiceName, Action = x.OperationName })
                            .Select(grp => new Operation() { OperationID = grp.Key.OperationID, Controller = grp.Key.Controller, Action = grp.Key.Action, Roles = grp.Select(r => new Role() { RoleID = r.RoleID, Description = r.Description }).ToList() })
                            .ToList();

                        //var _operations = from o in ops
                        //                  group o by new { OperationID = o.OperationID, Controller = o.ServiceName, Action = o.OperationName } into grp
                        //                  select new Operation()
                        //                  {
                        //                      OperationID = grp.Key.OperationID,
                        //                      Controller = grp.Key.Controller,
                        //                      Action = grp.Key.Action,
                        //                      Roles = grp.Select(r => new Role() { RoleID = r.RoleID, Description = r.Description }).ToList()
                        //                  };
                    }
                }
            }
        }

        private static List<Operation> GetOperations()
        {
            LoadOperationsAndRoles();
            return _operations;
        }

        private static List<Role> GetRoles()
        {
            LoadOperationsAndRoles();
            return _roles;
        }

        public static void ReloadChache()
        {
            _roles = null;
            _operations = null;
            LoadOperationsAndRoles();
        }
        
    }
}