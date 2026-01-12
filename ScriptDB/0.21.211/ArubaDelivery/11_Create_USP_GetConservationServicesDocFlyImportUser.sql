USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetConservationServicesDocFlyImportUser')
	DROP PROCEDURE [dbo].[GetConservationServicesDocFlyImportUser]
GO

CREATE PROCEDURE [dbo].[GetConservationServicesDocFlyImportUser]	
	@servicesIs as varchar(Max)
AS	
BEGIN

	SELECT imp.[ID]
      ,imp.[UserName]
      ,imp.[ExpireDate]
      ,imp.[Email]
      ,imp.[Enabled]
      ,imp.[ServiceId]
  FROM [dbo].[SubConservationServicesDocFlyImport] imp
  JOIN (SELECT Item as ServiceId FROM [dbo].[fn_SplitString](@servicesIs,',')) AS x ON x.ServiceId = imp.ServiceId   
  

END

GO


