using Aruba.Business.Infrastructure.Model.ReadModel.Operator;
using Aruba.Business.Infrastructure.Model.ReadModel.Permission;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.Infrastructure.Model.Common;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class REGISTRY_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaRegistryReadDAL dalRegistry = new ArubaRegistryReadDAL();
        ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        public REGISTRY_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }

        protected void SetDal(ArubaRegistryReadDAL dal)
        {
            dalRegistry = dal;
        }

        public PaginatedResult<Operator> GetOperators(int pageNum, int pageSize, int? userId = null, int? statusId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var operatorSubjects = dalCommSys.Context.Infrastructure_GetOperatorSubjects().Select(s => s.SubjectId).Distinct().ToArray();
                var subjectIDs = string.Join("|", operatorSubjects);

                var items = dalRegistry.Context.Infrastructure_GetUsers(subjectIDs, contains, userId, statusId, roleId, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(u => new Operator
                    {
                        UserId = u.UserId,
                        Username = u.Username,
                        SubjectId = u.SubjectId,
                        StatusId = u.StatusId,
                        CompanyId = u.CompanyId,
                        CreatedOnUtc = u.CreatedOnUtc,
                        CreatedBy = u.CreatedBy,
                        ModifyOnUtc = u.ModifyOnUtc,
                        ModifiedBy = u.ModifiedBy,
                        UserDefined = u.UserDefined,
                        Roles = null
                    }).ToList();

                var userIds = string.Join("|", items.Select(u => u.UserId));
                var roles = dalRegistry.Context.Infrastructure_GetUserRoles(userIds).ToArray();
                items.ForEach(u =>
                {
                    u.Roles = roles.Where(r => r.UserId.HasValue && r.UserId.Value == u.UserId)
                        .Select(r => new OperatorRole
                        {
                            RoleID = r.RoleID,
                            Description = r.Description,
                            UserDefined = r.UserDefined
                        }).ToList();
                });

                return new PaginatedResult<Operator>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public Operator GetUserById(int? userId)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalRegistry.Context.Infrastructure_GetUserById(userId)
                    .Select(u => new Operator
                    {
                        UserId = u.UserId,
                        Username = u.Username,
                        SubjectId = u.SubjectId,
                        StatusId = u.StatusId,
                        CompanyId = u.CompanyId,
                        UserDefined = u.UserDefined
                    })
                    .SingleOrDefault();
            });
        }

        public Operator GetUserByUsername(string userName)
        {
            return RemapInfrastructureSqlException(() =>
            {
                return dalRegistry.Context.Infrastructure_GetUserByUsername(userName)
                    .Select(u => new Operator
                    {
                        UserId = u.UserId,
                        Username = u.Username,
                        SubjectId = u.SubjectId,
                        StatusId = u.StatusId,
                        CompanyId = u.CompanyId,
                        UserDefined = u.UserDefined
                    })
                    .SingleOrDefault();
            });
        }


        public PaginatedResult<Operation> GetOperations(int pageNum, int pageSize, int? operationId = null, int? permissionId = null, int? userId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalRegistry.Context.Infrastructure_GetOperations(contains, operationId, permissionId, userId, roleId, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(o => new Operation
                    {
                        OperationID = o.OperationID,
                        OperationName = o.OperationName,
                        ServiceName = o.ServiceName
                    }).ToList();

                return new PaginatedResult<Operation>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<Permission> GetPermissions(int pageNum, int pageSize, int? permissionId = null, int? operationId = null, int? roleId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalRegistry.Context.Infrastructure_GetPermissions(contains, permissionId, operationId, roleId, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(p => new Permission
                    {
                        PermissionID = p.PermissionID,
                        Description = p.Description,
                        UserDefined = p.UserDefined
                    }).ToList();

                return new PaginatedResult<Permission>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<Role> GetRoles(int pageNum, int pageSize, int? roleId = null, int? permissionId = null, string contains = null, string sortBy = null, string sortMode = null)
        {
            return RemapInfrastructureSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalRegistry.Context.Infrastructure_GetRoles(contains, roleId, permissionId, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(r => new Role
                    {
                        RoleID = r.RoleID,
                        Description = r.Description,
                        UserDefined = r.UserDefined
                    }).ToList();

                return new PaginatedResult<Role>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }
    }
}
