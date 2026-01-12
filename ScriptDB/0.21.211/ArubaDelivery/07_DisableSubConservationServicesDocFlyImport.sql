USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DisableSubConservationServicesDocFlyImport')
	DROP PROCEDURE [dbo].[DisableSubConservationServicesDocFlyImport]
GO

create procedure DisableSubConservationServicesDocFlyImport
	@UserName varchar(150),
	@DescErrore  VARCHAR(500) = NULL OUTPUT,
	@Return INT = NULL OUTPUT
as

if exists (select * from SubConservationServicesDocFlyImport where UserName = @UserName)
begin
UPDATE [dbo].[SubConservationServicesDocFlyImport]
   SET 
       [Enabled] = 0      
 WHERE [UserName] = @UserName
 set @Return = 1
end
else
begin
	set @DescErrore = 'Username not exist'
	set @Return = 1
end

GO


