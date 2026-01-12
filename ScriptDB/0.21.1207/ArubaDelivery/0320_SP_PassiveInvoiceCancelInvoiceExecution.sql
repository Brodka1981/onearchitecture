USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceCancelInvoiceExecution')
    DROP PROCEDURE [dbo].[PassiveInvoiceCancelInvoiceExecution]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceCancelInvoiceExecution]
    @ExecutionId INT,
    @CancelledByUser VARCHAR(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CancelledOnUtc Datetime = GETUTCDATE();
    
    UPDATE PassiveInvoiceReconciliationExecutions SET ExecutionStatusId = 2,
        CancelledOnUtc = @CancelledOnUtc,
        CancelledByUser = @CancelledByUser
    WHERE PassiveInvoiceReconciliationExecutionId = @ExecutionId

END

GO