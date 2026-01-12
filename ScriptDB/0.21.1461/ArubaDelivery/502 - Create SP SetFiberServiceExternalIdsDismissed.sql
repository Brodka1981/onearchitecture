USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceExternalIdsDismissed')
    DROP PROCEDURE [dbo].[SetFiberServiceExternalIdsDismissed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceExternalIdsDismissed]
(
    @ServiceId INT,
    @AreExternalIdsDismissed BIT
)
AS
BEGIN

    UPDATE FiberServices
    SET AreExternalIdsDismissed = @AreExternalIdsDismissed
    WHERE ServiceId = @ServiceId

END