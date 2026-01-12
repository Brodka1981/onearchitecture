USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' and name = 'GetExpiredSpidServicesFromDate')
	DROP PROCEDURE [dbo].[GetExpiredSpidServicesFromDate]
GO

CREATE PROCEDURE [dbo].[GetExpiredSpidServicesFromDate]
	@ExpirationStartDate DateTime,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
    DECLARE @ClassOfServiceID INT = 25;
	
	IF @ExpirationStartDate IS NULL 
	BEGIN		
		SET @errorDesc = 'ExpirationStartDate is required.'
		SET @returnValue = -1
		RETURN
	END

	SELECT [ServiceID]
      ,[ParentServiceID]
      ,[CompanyID]
      ,[CustomerID]
      ,[ProvisioningTypeID]
      ,[ActivatedOnUtc]
      ,[ExpiresOnUtc]
      ,[DeactivatedOnUtc]
      ,[ClassOfServiceID]
      ,[Quantity]
      ,[ServiceStatusID]
      ,[OrderID]
      ,[SuspendedOnUtc]
      ,[ServiceDeliveryMessage]
      ,[ServiceDeliveryOnUtc]
      ,[ServiceDeliveryStatusID]
      ,[LoginID]
      ,[Login]
      ,[DeletedOnUtc]
      ,[CreatedOnUtc]
      ,[ModifiedOnUtc]
  FROM [dbo].[Services]
  WHERE 
	   [ClassOfServiceID] = @ClassOfServiceID   
	   AND [ExpiresOnUtc] >= @ExpirationStartDate 
	   AND [ExpiresOnUtc] <=  GETDATE()
	   AND ServiceStatusID IN (2, 4)

   SET @returnValue = 1
END
GO
