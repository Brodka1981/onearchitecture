SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetConfigurationDetails')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetConfigurationDetails]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetConfigurationDetails]
    @ProductCode NVARCHAR(50)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceExpiryNotificationConfiguration] WHERE [ProductCode] = @ProductCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CONFIGURATION|Configuration does not exist.', 16, 1);
        RETURN;
    END
 
    SELECT 
		 [ProductCode]
		,[ProductName]
		,[ProductType]
		,[UserDataSourceType]
		,[UserDataSourceIdentifier]
		,[ServiceDataSourceType]
		,[ServiceDataSourceIdentifier]
		,[DefaultLanguageCode]
	FROM [ServiceExpiryNotificationConfiguration]
     WHERE [ProductCode] = @ProductCode
END
GO
 
COMMIT TRAN
GO