USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[GetExpiredSpidServicesFromDate]
	@ExpirationStartDate DateTime,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
    DECLARE @ClassOfServiceID INT = 25 , 
	@Today DATE = CONVERT(DATE, GETUTCDATE()) , 
	@FromDate DATE = NULL;
	
	SET @FromDate = CONVERT(DATE, @ExpirationStartDate);
	
	IF @FromDate IS NULL 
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
	   AND CONVERT(DATE, [ExpiresOnUtc]) >= @FromDate
	   AND CONVERT(DATE, [ExpiresOnUtc]) < @Today
	   AND ServiceStatusID IN (2, 4)
       AND [ParentServiceID] IS NOT NULL

   SET @returnValue = 1
END
GO
