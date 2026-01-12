USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalDeliveryResults')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalDeliveryResults]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalDeliveryResults]
(
    @ServiceId INT,
	@RouterDeliveryResultId INT,
	@SupportDeliveryResultId INT,
	@CustomInstallationDeliveryResultId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET RouterDeliveryResultId = @RouterDeliveryResultId,
		SupportDeliveryResultId = @SupportDeliveryResultId,
		CustomInstallationDeliveryResultId = @CustomInstallationDeliveryResultId
	WHERE ServiceId = @ServiceId

END