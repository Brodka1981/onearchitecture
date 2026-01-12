USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceCreateInvoiceExecution')
    DROP PROCEDURE [dbo].[PassiveInvoiceCreateInvoiceExecution]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceCreateInvoiceExecution]
    @PassiveInvoiceId INT,
    @CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceReconciliationExecutionId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc Datetime = GETUTCDATE();
    
    -- Insert statements for procedure here
    INSERT INTO PassiveInvoiceReconciliationExecutions ([PassiveInvoiceId],[CreatedOnUtc],[CreatedByUser])
        VALUES (@PassiveInvoiceId, @CreatedOnUtc, @CreatedByUser)
        
    SET @PassiveInvoiceReconciliationExecutionId = SCOPE_IDENTITY();

    UPDATE PassiveInvoices SET LastReconciliationExecutionId = @PassiveInvoiceReconciliationExecutionId
        WHERE PassiveInvoiceId = @PassiveInvoiceId

	SELECT @PassiveInvoiceReconciliationExecutionId AS PassiveInvoiceReconciliationExecutionId
END

GO