SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PutConfiguration')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PutConfiguration]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PutConfiguration]
	@ProductCode NVARCHAR(50),
	@ProductName NVARCHAR(50),
	@ProductType INT,
    @UserDataSourceType INT,
	@UserDataSourceIdentifier NVARCHAR(150),
	@ServiceDataSourceType INT,
	@ServiceDataSourceIdentifier NVARCHAR(150),
    @DefaultLanguageCode NVARCHAR(10)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationConfiguration] WHERE [ProductCode]  = @ProductCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CONFIGURATION_PRODUCT_CODE_NOT_EXISTS|No configuration with the provided ProductCode found.', 16, 1);
        RETURN;
    END
	   
	UPDATE [dbo].[ServiceExpiryNotificationConfiguration]
	 SET [ProductName] = @ProductName
      ,[ProductType] = @ProductType
      ,[UserDataSourceType] = @UserDataSourceType
      ,[UserDataSourceIdentifier] = @UserDataSourceIdentifier
      ,[ServiceDataSourceType] = @ServiceDataSourceType
      ,[ServiceDataSourceIdentifier] = @ServiceDataSourceIdentifier
      ,[DefaultLanguageCode] = @DefaultLanguageCode
    WHERE [ProductCode] = @ProductCode 

END
GO
 
COMMIT TRAN
GO