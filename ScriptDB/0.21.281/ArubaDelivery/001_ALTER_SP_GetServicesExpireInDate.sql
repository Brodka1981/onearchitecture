USE [ArubaDelivery]
GO

IF EXISTS ( SELECT 1 FROM SYS.OBJECTS WHERE TYPE='P' AND NAME='GetServicesExpireInDate' )
BEGIN
    DROP PROCEDURE [dbo].[GetServicesExpireInDate]
END
GO

CREATE PROCEDURE [dbo].[GetServicesExpireInDate]
	@ClassOfServiceID	INT,
	@ExpireDaysLeft INT,
	@ExpireDaysRight INT,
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
	
	IF @ExpireDaysLeft IS NULL 
	BEGIN		
		SET @errorDesc = 'ExpireDaysLeft is required.'
		SET @returnValue = -1
		RETURN
	END

	IF @ExpireDaysRight IS NULL 
	BEGIN		
		SET @errorDesc = 'ExpireDaysRight is required.'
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
	   AND DATEDIFF(DAY,CONVERT(DATE,[ExpiresOnUtc]),GETDATE()) >= @ExpireDaysLeft 
	   AND DATEDIFF(DAY,CONVERT(DATE,[ExpiresOnUtc]),GETDATE()) <  @ExpireDaysRight
	   AND  
	   (
			(@OverrideStatuses IS NULL AND @ExpireDaysLeft <= 0 AND ServiceStatusID = 2)
			OR
			(@OverrideStatuses IS NULL AND @ExpireDaysLeft > 0 AND ServiceStatusID IN (2, 4))
			OR
			(@OverrideStatuses IS NOT NULL AND ServiceStatusID IN (SELECT Item FROM [dbo].[fn_SplitString](@OverrideStatuses,',')))  
	   )

   SET @returnValue = 1
END
GO
