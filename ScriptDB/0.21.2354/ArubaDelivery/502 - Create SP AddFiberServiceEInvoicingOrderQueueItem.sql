USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceEInvoicingOrderQueueItem')
    DROP PROCEDURE [dbo].[AddFiberServiceEInvoicingOrderQueueItem]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceEInvoicingOrderQueueItem]
(
    @OrderId INT,
    @FiberServiceId INT,
    @IsRenew BIT = 0,
    @InvoicePec NVARCHAR(255) = NULL,
    @SdiCode NVARCHAR(255) = NULL,
    @InvoiceCustomerType INT = NULL,
    @ProcessingId INT = NULL,
    @QueueItemId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceEInvoicingOrderQueue (
        OrderId,
        FiberServiceId,
        IsRenew,
        InvoicePec,
        SdiCode,
        InvoiceCustomerType,
        InsertedOnUtc,
        ProcessingId
    )
    VALUES (
        @OrderId,
        @FiberServiceId,
        @IsRenew,
        @InvoicePec,
        @SdiCode,
        @InvoiceCustomerType,
        GETUTCDATE(),
        @ProcessingId
    )

    SET @QueueItemId = SCOPE_IDENTITY();

END
