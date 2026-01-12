
namespace Aruba.Business.Infrastructure.Model.DTO.Permission
{
    public class DeletePermissionInternal
    {
        public int PermissionID { get; set; }

        public DeletePermissionInternal()
        { }

        public DeletePermissionInternal(DeletePermission entity)
        {
            PermissionID = entity.PermissionID;
        }
    }
}
