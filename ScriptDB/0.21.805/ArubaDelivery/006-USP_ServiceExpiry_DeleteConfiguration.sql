USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_DeleteConfiguration]    Script Date: 17/03/2021 10:04:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_DeleteConfiguration')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_DeleteConfiguration]
GO
 


CREATE PROCEDURE [dbo].[USP_ServiceExpiry_DeleteConfiguration]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceExpiryNotificationConfiguration] WHERE [ProductCode] = @ProductCode)
	BEGIN
		RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CONFIGURATION|Configuration does not exist.', 16, 1);
		RETURN;
	END

	DELETE [ServiceExpiryNotificationConfiguration] WHERE [ProductCode] = @ProductCode

END
GO


