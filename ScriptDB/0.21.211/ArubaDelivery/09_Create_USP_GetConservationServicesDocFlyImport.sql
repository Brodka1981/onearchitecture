USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetConservationServicesDocFlyImportUserByUserName')
	DROP PROCEDURE [dbo].[GetConservationServicesDocFlyImportUserByUserName]
GO

CREATE PROCEDURE [dbo].[GetConservationServicesDocFlyImportUserByUserName]	
	@UserName varchar(100)	
AS	
BEGIN

	SELECT [ID]
      ,[UserName]
      ,[ExpireDate]
      ,[Email]
      ,[Enabled]
      ,[ServiceId]
  FROM [dbo].[SubConservationServicesDocFlyImport]
WHERE  [UserName] = @UserName

END
GO


