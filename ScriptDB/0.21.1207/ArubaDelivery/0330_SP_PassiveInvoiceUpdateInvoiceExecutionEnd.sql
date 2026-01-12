USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateInvoiceExecutionEnd')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceExecutionEnd]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateInvoiceExecutionEnd]
    @ExecutionId INT,
    @EndDate Datetime,
    @StatusId INT,
    @ExitCode INT,
    @ExitDescription VARCHAR(100)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
    
    UPDATE PassiveInvoiceReconciliationExecutions SET ExecutionStatusId = @StatusId,
        EndDate = @EndDate,
        ExitCode = @ExitCode, 
        ExitDescription =  @ExitDescription
    WHERE PassiveInvoiceReconciliationExecutionId = @ExecutionId

    DECLARE @PassiveInvoiceId INT;

    SET @PassiveInvoiceId = (SELECT PassiveInvoiceId FROM PassiveInvoiceReconciliationExecutions WHERE PassiveInvoiceReconciliationExecutionId = @ExecutionId);

    UPDATE [dbo].[PassiveInvoices] 
    SET
            ReconciliationStatusId = 4
    WHERE
		PassiveInvoiceId = @PassiveInvoiceId
        AND ReconciliationStatusId = 2;

    UPDATE [dbo].[PassiveInvoiceItems] 
    SET
            ReconciliationStatusId = 4
    WHERE
		PassiveInvoiceId = @PassiveInvoiceId
        AND ReconciliationStatusId = 2;

END

GO