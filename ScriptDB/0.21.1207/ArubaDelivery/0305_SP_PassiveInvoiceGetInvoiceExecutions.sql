USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceExecutions')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceExecutions]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceExecutions]
	@InvoiceId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
       EX.PassiveInvoiceReconciliationExecutionId, EX.PassiveInvoiceId, EX.ExecutionStatusId, EX.StartDate, EX.EndDate,
       EX.ExitCode, EX.ExitDescription, EX.CreatedOnUtc, EX.CreatedByUser, EX.CancelledOnUtc, EX.CancelledByUser

    FROM PassiveInvoiceReconciliationExecutions EX

    WHERE EX.PassiveInvoiceId = @InvoiceId

    ORDER BY EX.PassiveInvoiceReconciliationExecutionId DESC

END

GO