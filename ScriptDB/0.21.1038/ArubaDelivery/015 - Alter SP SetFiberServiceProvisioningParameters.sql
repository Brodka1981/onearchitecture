USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceProvisioningParameters')
    DROP PROCEDURE [dbo].[SetFiberServiceProvisioningParameters]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceProvisioningParameters]
(
	@ServiceId INT,
	@ProfileId INT,
	@Pop VARCHAR(100),
	@Kit VARCHAR(100),
	@Uvlan INT,
	@Svlan INT,
	@Cvlan INT
)
AS
BEGIN

	BEGIN TRANSACTION
		
		UPDATE FiberServices
		SET ProfileId = @ProfileId,
			Pop = @Pop,
			Kit = @Kit,
			Uvlan = @Uvlan,
			Svlan = @Svlan,
			Cvlan = @Cvlan
		WHERE ServiceId = @ServiceId
	
	COMMIT

END