USE [ArubaCommSys]

if not exists (select [Username] from [Users] where [Username] = 'admin-monitor@aruba.it')
begin

declare @id int = (select UserID from [ArubaRegistry].[dbo].[Users] where [Username] = 'admin-monitor@aruba.it')

INSERT INTO [dbo].[Users]
           ([UserID]
		   ,[Username]
           ,[SubjectId]
           ,[StatusId]
           ,[CompanyId]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy])
     VALUES
           (@id
		   ,'admin-monitor@aruba.it'
           ,1
           ,1
           ,1
           ,GETDATE()
           ,'system'
           ,GETDATE()
           ,'system')
end
