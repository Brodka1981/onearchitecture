USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAutoSuspension')
    DROP PROCEDURE [dbo].[SetFiberServiceAutoSuspension]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAutoSuspension]
(
    @ServiceId INT,
    @IsAutoSuspensionEnabled BIT
)
AS
BEGIN

    UPDATE FiberServices
    SET IsAutoSuspensionEnabled = @IsAutoSuspensionEnabled
    WHERE ServiceId = @ServiceId
 
END