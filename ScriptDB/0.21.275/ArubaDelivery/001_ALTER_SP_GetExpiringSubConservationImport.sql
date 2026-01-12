USE [ArubaDelivery]
GO

IF EXISTS ( SELECT 1 FROM SYS.OBJECTS WHERE TYPE='P' AND NAME='GetExpiringSubConservationImport' )
BEGIN
    DROP PROCEDURE [dbo].[GetExpiringSubConservationImport]
END
GO

CREATE PROCEDURE [dbo].[GetExpiringSubConservationImport]	
	@ExpireDaysLeft INT,
    @ExpireDaysRight INT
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
	    AND DATEDIFF(DAY,CONVERT(DATE,imp.[ExpireDate]),GETDATE()) >= @ExpireDaysLeft
        AND DATEDIFF(DAY,CONVERT(DATE,imp.[ExpireDate]),GETDATE()) < @ExpireDaysRight
        	
END
GO

/***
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
		 --  Importing 
		 -- OR   s.[ServiceStatusID] = 16 ) 	
END
GO
***/