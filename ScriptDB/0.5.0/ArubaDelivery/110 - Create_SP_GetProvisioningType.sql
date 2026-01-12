SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvisioningType')
	DROP PROCEDURE dbo.[GetProvisioningType]
GO

CREATE PROCEDURE [dbo].[GetProvisioningType]
	@ProvisioningTypeID INT
AS
BEGIN
	SELECT ProvisioningTypeID, Description
	FROM dbo.ProvisioningTypes
	WHERE ProvisioningTypeID = @ProvisioningTypeID
END
GO
COMMIT