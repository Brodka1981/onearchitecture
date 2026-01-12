USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServicePostDeliveryCheck')
    DROP PROCEDURE [dbo].[SetFiberServicePostDeliveryCheck]
GO

CREATE PROCEDURE [dbo].[SetFiberServicePostDeliveryCheck]
(
    @ServiceId INT,
	@IsPerformed BIT,
	@CheckOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberServices
	SET IsPostDeliveryCheckPerformed = @IsPerformed,
		PostDeliveryCheckOnUtc = @CheckOnUtc
	WHERE ServiceId = @ServiceId

END