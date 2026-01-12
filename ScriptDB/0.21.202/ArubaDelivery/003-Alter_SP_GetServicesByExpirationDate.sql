SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'GetServicesByExpirationDate')
	DROP PROCEDURE [dbo].[GetServicesByExpirationDate]
GO

CREATE PROCEDURE [dbo].[GetServicesByExpirationDate]
	@ClassOfServiceID INT,
	@ExpirationDays INT,
	@IncludeSuspended BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
	
	IF @ClassOfServiceID IS NULL BEGIN		
		SET @errorDesc = 'ClassOfServiceID must be speicified.'
		SET @returnValue = -1
	RETURN
	END
	
	IF @ExpirationDays IS NULL BEGIN		
		SET @errorDesc = 'ExpirationDays is required.'
		SET @returnValue = -1
	RETURN
	END

	DECLARE @FormatExpireDate DATE = CONVERT(DATE, DATEADD(DAY, @ExpirationDays, GETDATE()));
		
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
	   AND CONVERT(DATE, [ExpiresOnUtc]) < @FormatExpireDate
	   AND 
	   (
		(@IncludeSuspended = 0 AND ServiceStatusID = 2)
		OR
		(@IncludeSuspended = 1 AND ServiceStatusID IN (2, 4))  
	   )

   SET @returnValue = 1
END
GO

COMMIT TRAN
GO
