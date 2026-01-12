USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetExpiringSubConservationImport')
	DROP PROCEDURE [dbo].[GetExpiringSubConservationImport]
GO

CREATE PROCEDURE [dbo].[GetExpiringSubConservationImport]	
	@ExpireDays INT
AS	
BEGIN

	 SELECT imp.[ID] as IdDocFly
		   ,imp.[UserName]
           ,imp.[ExpireDate]
           ,imp.[Email]
           ,imp.[ServiceId]
		   ,  s.[CustomerID]
		   ,  s.[CompanyID]
		   ,  s.[LoginID]
	   FROM     [SubConservationServicesDocFlyImport] imp
  LEFT JOIN     [Services] s
		 ON   s.[ServiceId] = imp.[ServiceId]
      WHERE imp.[Enabled] = 1
	    AND DATEDIFF(DAY,CONVERT(DATE,imp.[ExpireDate]),GETDATE()) = @ExpireDays
	  --  AND (
		 --   imp.[ServiceId] IS NULL
		 --OR   s.[ServiceStatusID] = 16 /* Importing */)
	
END
GO


GO


