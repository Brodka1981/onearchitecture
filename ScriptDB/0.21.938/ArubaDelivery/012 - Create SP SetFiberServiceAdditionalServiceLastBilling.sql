USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceLastBilling')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceLastBilling]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceLastBilling]
(
    @AdditionalServiceId INT,
	@LastBilledOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
	SET LastBilledOnUtc = @LastBilledOnUtc
	WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END
