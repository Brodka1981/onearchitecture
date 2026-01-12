SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'GetServicesExpireInDate')
	DROP PROCEDURE [dbo].[GetServicesExpireInDate]
GO

CREATE PROCEDURE [dbo].[GetServicesExpireInDate]
	@ClassOfServiceID	INT,
	@ExpireDays INT,
	@OverrideStatuses NVARCHAR(50),
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
	DECLARE @ExpDate AS DATE;

	IF @ClassOfServiceID IS NULL 
	BEGIN		
		SET @errorDesc = 'ClassOfServiceID must be speicified.'
		SET @returnValue = -1
		RETURN
	END
	
	IF @ExpireDays IS NULL 
	BEGIN		
		SET @errorDesc = 'ExpireDays is required.'
		SET @returnValue = -1
		RETURN
	END

	IF @OverrideStatuses = '' 
	BEGIN		
		SET @OverrideStatuses = NULL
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
	   AND DATEDIFF(DAY,CONVERT(DATE,[ExpiresOnUtc]),GETDATE()) = @ExpireDays
	   AND  
	   (
			(@OverrideStatuses IS NULL AND @ExpireDays <= 0 AND ServiceStatusID = 2)
			OR
			(@OverrideStatuses IS NULL AND @ExpireDays > 0 AND ServiceStatusID IN (2, 4))
			OR
			(@OverrideStatuses IS NOT NULL AND ServiceStatusID IN (SELECT Item FROM [dbo].[fn_SplitString](@OverrideStatuses,',')))  
	   )

   SET @returnValue = 1
END
GO

COMMIT TRAN
GO
