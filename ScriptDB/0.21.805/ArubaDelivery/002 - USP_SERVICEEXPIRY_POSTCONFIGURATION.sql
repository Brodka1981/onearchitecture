SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PostConfiguration')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PostConfiguration]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PostConfiguration]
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
     
    IF EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationConfiguration] WHERE [ProductCode]  = @ProductCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CONFIGURATION_PRODUCT_CODE_ALREADY_EXISTS|Configuration already exists for the same product code.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[ServiceExpiryNotificationConfiguration]
           ([ProductCode]
           ,[ProductName]
           ,[ProductType]
           ,[UserDataSourceType]
           ,[UserDataSourceIdentifier]
           ,[ServiceDataSourceType]
           ,[ServiceDataSourceIdentifier]
           ,[DefaultLanguageCode])
     VALUES
           (@ProductCode
           ,@ProductName
           ,@ProductType
           ,@UserDataSourceType
           ,@UserDataSourceIdentifier
           ,@ServiceDataSourceType
           ,@ServiceDataSourceIdentifier
           ,@DefaultLanguageCode)


END
GO
 
COMMIT TRAN
GO