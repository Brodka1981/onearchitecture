SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSpidChildServices') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].GetSpidChildServices
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].GetSpidChildServices
(
	@ParentServiceID INT,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
)
AS
BEGIN

IF @ParentServiceID IS NULL BEGIN		
	SET @errorDesc = 'ParentServiceID is required.'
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
  FROM [ArubaDelivery].[dbo].[Services]
  WHERE [ParentServiceID] = @ParentServiceID
  	  AND    (@IncludeDeleted = 1 OR [ServiceStatusID] <> 10)


END

SET @returnValue = 1

GO

COMMIT TRAN