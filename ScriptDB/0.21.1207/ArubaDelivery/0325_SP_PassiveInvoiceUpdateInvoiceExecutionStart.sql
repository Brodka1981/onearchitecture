USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateInvoiceExecutionStart')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceExecutionStart]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceExecutionStart]
    @ExecutionId INT,
    @StartDate Datetime
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
    
    UPDATE PassiveInvoiceReconciliationExecutions SET ExecutionStatusId = 3,
        StartDate = @StartDate
    WHERE PassiveInvoiceReconciliationExecutionId = @ExecutionId

    DECLARE @PassiveInvoiceId INT;

    SET @PassiveInvoiceId = (SELECT PassiveInvoiceId FROM PassiveInvoiceReconciliationExecutions WHERE PassiveInvoiceReconciliationExecutionId = @ExecutionId);

    UPDATE [dbo].[PassiveInvoices] 
    SET
            ReconciliationStatusId = 2
    WHERE
		PassiveInvoiceId = @PassiveInvoiceId;

    UPDATE [dbo].[PassiveInvoiceItems] 
    SET
            ReconciliationStatusId = 2
    WHERE
		PassiveInvoiceId = @PassiveInvoiceId;

END

GO