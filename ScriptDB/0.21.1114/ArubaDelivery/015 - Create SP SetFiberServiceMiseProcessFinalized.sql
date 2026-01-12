USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMiseProcessFinalized')
    DROP PROCEDURE [dbo].[SetFiberServiceMiseProcessFinalized]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMiseProcessFinalized]
(
	@ServiceId INT,
	@IsFinalized BIT
)
AS
BEGIN

    UPDATE FiberServices
    SET IsMiseProcessFinalized = @IsFinalized
    WHERE ServiceId = @ServiceId

END