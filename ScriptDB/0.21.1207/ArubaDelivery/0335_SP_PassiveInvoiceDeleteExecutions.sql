USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteExecutions')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteExecutions]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteExecutions]
	@PassiveInvoiceReconciliationExecutionId INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @InvoiceId INT = NULL;

	SELECT @InvoiceId = PassiveInvoiceId
		FROM [PassiveInvoiceReconciliationExecutions]
		WHERE PassiveInvoiceReconciliationExecutionId = @PassiveInvoiceReconciliationExecutionId

	IF (@InvoiceId IS NOT NULL)
	BEGIN
		UPDATE [PassiveInvoices]
			SET LastReconciliationExecutionId = NULL
			WHERE PassiveInvoiceId = @InvoiceId
	END

	DELETE FROM [PassiveInvoiceReconciliationExecutions]
    	WHERE PassiveInvoiceReconciliationExecutionId = @PassiveInvoiceReconciliationExecutionId
	
END

GO