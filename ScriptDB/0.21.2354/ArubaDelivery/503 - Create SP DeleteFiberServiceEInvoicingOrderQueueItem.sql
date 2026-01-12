USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'DeleteFiberServiceEInvoicingOrderQueueItem')
    DROP PROCEDURE [dbo].[DeleteFiberServiceEInvoicingOrderQueueItem]
GO

CREATE PROCEDURE [dbo].[DeleteFiberServiceEInvoicingOrderQueueItem]
(
    @QueueItemId INT
)
AS
BEGIN

    DELETE FROM FiberServiceEInvoicingOrderQueue WHERE QueueItemId = @QueueItemId

END
