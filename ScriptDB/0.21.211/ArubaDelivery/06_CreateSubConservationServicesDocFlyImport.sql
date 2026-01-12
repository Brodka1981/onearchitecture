USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateSubConservationServicesDocFlyImport')
	DROP PROCEDURE [dbo].[CreateSubConservationServicesDocFlyImport]
GO

create procedure CreateSubConservationServicesDocFlyImport
	@UserName varchar(150),
	@ExpireDate as datetime,
	@Email as varchar(50),
	@DescErrore  VARCHAR(500) = NULL OUTPUT,
	@Return INT = NULL OUTPUT
as

if not exists (select * from SubConservationServicesDocFlyImport where UserName = @UserName)
begin

INSERT INTO [dbo].[SubConservationServicesDocFlyImport]
           ([UserName]
           ,[ExpireDate]
           ,[Email]
           ,[Enabled])
     VALUES
           (@UserName
           ,@ExpireDate
           ,@Email
           ,1)
	set @Return = 1
end
else
begin
	Update [SubConservationServicesDocFlyImport]
	set
		[ExpireDate] = @ExpireDate,
		[Email] = @Email,
		[Enabled] = 1
	where 
		[UserName] =  @UserName
			   
	set @Return = 1	
end

GO


