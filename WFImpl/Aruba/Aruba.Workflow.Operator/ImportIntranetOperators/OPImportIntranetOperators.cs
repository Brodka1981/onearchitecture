using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPImportIntranetOperators : OperationBase<DTO.WFImportIntranetOperators_Request, ReadModel.WFImportIntranetOperators_Response, NullWorkflowOperationValidator<DTO.WFImportIntranetOperators_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPImportIntranetOperators(DTO.WFImportIntranetOperators_Request parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var intranetUsersManagerReadModelInterface = new INTRUSRMGR_ReadModelInterface(UserContext);
                var arubaRegistryModelInterface = new REGISTRY_ModelInterface(UserContext);
                var arubaCustModelInterface = new CUST_ModelInterface(UserContext);
                var arubaRegistryReadModelInterface = new REGISTRY_ReadModelInterface(UserContext);

                var creationDateTime = DateTime.Now;
                var creatorName = ConfigurationManager.AppSettings.Get("IntranetOperatorImportTool_CreatorName");
                var cerberoResultCodeUserAlreadyPresent = Convert.ToInt32(ConfigurationManager.AppSettings.Get("IntranetOperatorImportTool_CerberoResponseResultCode_UserAlreadyPresent"));
                var loginSufix = ConfigurationManager.AppSettings.Get("IntranetOperatorImportTool_LoginSufix");
                var serviceNameOperatorNewArch = ConfigurationManager.AppSettings.Get("IntranetOperatorImportTool_ServiceName_OperatorNewArch");
                Dictionary<string, string> operatorRolesMapping = GetOperatorRolesMapping();
                var operatorRole = operatorRolesMapping.ContainsKey("*") ? operatorRolesMapping["*"] : null;

                List<ReadModel.AdministrationUser> intranetAdministrationUsers = intranetUsersManagerReadModelInterface.GetUsersByServiceName();

                Dictionary<string, List<string>> users = intranetAdministrationUsers
                    .GroupBy(administrationUser => administrationUser.Name)
                    .ToDictionary(name => name.Key + loginSufix, administrationUsers => administrationUsers
                                                                                            .Where(administrationUser => !string.IsNullOrWhiteSpace(administrationUser.Role))
                                                                                            .Select(administrationUser => administrationUser.Role)
                                                                                            .ToList());

                var serviceManager = new ServiceManager();
                WSCerberoClient cerberoService = serviceManager.GetCerberoService();

                foreach (KeyValuePair<string, List<string>> user in users)
                {
                    bool? isOperatorUserDefined = arubaRegistryReadModelInterface.IsOperatorUserDefined(user.Key);
                    bool isNewValidUser = !isOperatorUserDefined.HasValue && intranetAdministrationUsers.Any(intranetAdministrationUser => intranetAdministrationUser.Name + loginSufix == user.Key
                        && !string.IsNullOrWhiteSpace(intranetAdministrationUser.ServiceName) && intranetAdministrationUser.ServiceName == serviceNameOperatorNewArch);
                    bool isExistingValidUser = isOperatorUserDefined.HasValue && isOperatorUserDefined.Value;

                    if (isNewValidUser || isExistingValidUser)
                    {
                        Response result = cerberoService.CreateUserAruba(new CreateUserRequest
                        {
                            IPRequest = ClientIP,
                            UserName = user.Key,
                            Password = arubaCustModelInterface.GeneratePassword()
                        });

                        if (!result.ResponseResult.Success && result.ResponseResult.Code != cerberoResultCodeUserAlreadyPresent)
                        {
                            throw new WorkflowOperationException(MessageCodesIntranetOperator.ERR_CREATE_CERBERO_LOGIN_FAILED)
                            {
                                SystemException = new Exception(string.Format("CreateUserAruba failed {0}", result.ResponseResult.Result))
                            };
                        }

                        int userId = 0;
                        using (var transaction = new TransactionScope())
                        {
                            userId = arubaRegistryModelInterface.AddUser(user.Key, 1, 1, 1, creationDateTime, creatorName, creationDateTime, creatorName, true);

                            var operatorNewArchRoles = operatorRolesMapping
                                .Where(operatorRoleMapping => operatorRoleMapping.Key != "*" && operatorRolesMapping.Keys
                                    .Intersect(user.Value)
                                    .Contains(operatorRoleMapping.Key))
                                .Select(role => role.Value);

                            var operatorNewArchRolesToDelete = operatorRolesMapping
                                .Where(roleMapping => roleMapping.Key != "*" && operatorRolesMapping.Keys
                                    .Except(user.Value)
                                    .Contains(roleMapping.Key))
                                .Select(role => role.Value);

                            if (!string.IsNullOrWhiteSpace(operatorRole))
                            {
                                arubaRegistryModelInterface.AddUserRole(user.Key, operatorRole);
                            }

                            foreach (string role in operatorNewArchRoles)
                            {
                                arubaRegistryModelInterface.AddUserRole(user.Key, role);
                            }

                            foreach (string role in operatorNewArchRolesToDelete)
                            {
                                arubaRegistryModelInterface.DeleteUserRole(user.Key, role);
                            }

                            var hasOperatorRolesRemaining = operatorRolesMapping
                                .Where(operatorRoleMapping => operatorRoleMapping.Key != "*" && user.Value.Contains(operatorRoleMapping.Key))
                                .Select(operatorRoleMapping => operatorRoleMapping.Value)
                                .Except(operatorNewArchRolesToDelete)
                                .Any();

                            if (!hasOperatorRolesRemaining)
                            {
                                arubaRegistryModelInterface.DeleteUserRole(user.Key, operatorRole);
                            }

                            transaction.Complete();
                        }

                        using (var transaction = new TransactionScope())
                        {
                            arubaCustModelInterface.AddUser(userId, user.Key, 1, 1, 1, creationDateTime, creatorName, creationDateTime, creatorName, true);

                            transaction.Complete();
                        }
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesIntranetOperator.ERR_IMPORT_INTRANET_OPERATORS_FAILED, ex))
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {
        }

        Dictionary<string,string> GetOperatorRolesMapping()
        {
            var result = new Dictionary<string, string>();

            var operatorRolesMapping = ConfigurationManager.AppSettings.Get("IntranetOperatorImportTool_RolesMapping");
            if (operatorRolesMapping != null)
            {
                result = operatorRolesMapping.Split('|').ToDictionary(x => x.Split(':')[0].Trim(), y => y.Split(':')[1].Trim());
            }

            return result;
        }
    }
}
