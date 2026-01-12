USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetServiceUserReferentHistory')
    DROP PROCEDURE [dbo].[GetServiceUserReferentHistory]
GO


CREATE PROCEDURE [dbo].[GetServiceUserReferentHistory]
(
    @fiberServiceID INT
	
)

AS
BEGIN
  
   
SELECT [ID]
      ,[FiberServiceID]
      ,[FirstName]
      ,[LastName]
      ,[PhoneNumber]
      ,[PhoneNumberCountryCode]
      ,[Login]
      ,[IPAddress]
      ,[UpdateDate]
  FROM [dbo].[ServiceUserReferentHistory]
  WHERE FiberServiceID = @fiberServiceID

END
