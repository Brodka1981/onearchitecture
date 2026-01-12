USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAutoDeactivation')
    DROP PROCEDURE [dbo].[SetFiberServiceAutoDeactivation]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAutoDeactivation]
(
    @ServiceId INT,
    @IsAutoDeactivationEnabled BIT
)
AS
BEGIN

    UPDATE FiberServices
    SET IsAutoDeactivationEnabled = @IsAutoDeactivationEnabled
    WHERE ServiceId = @ServiceId
 
END