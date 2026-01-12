USE [ArubaRegistry]

if not exists (select [Username] from [Users] where [Username] = 'admin-monitor@aruba.it')
begin

INSERT INTO [dbo].[Users]
           ([Username]
           ,[SubjectId]
           ,[StatusId]
           ,[CompanyId]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy])
     VALUES
           ('admin-monitor@aruba.it'
           ,1
           ,1
           ,1
           ,GETDATE()
           ,'system'
           ,GETDATE()
           ,'system')
end

declare @id int = (select [UserID] from [Users] where [Username] = 'admin-monitor@aruba.it')

if not exists (select 1 from UserRoles where UserID = @id)
begin

insert into UserRoles (RoleID, Username, UserId) values (4, 'admin-monitor@aruba.it', @id)

end
