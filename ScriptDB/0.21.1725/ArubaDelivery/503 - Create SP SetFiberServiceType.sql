USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceType')
    DROP PROCEDURE [dbo].[SetFiberServiceType]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceType]
(
    @ServiceId INT,
    @ServiceTypeId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET FiberServiceType = @ServiceTypeId
    WHERE ServiceId = @ServiceId

END