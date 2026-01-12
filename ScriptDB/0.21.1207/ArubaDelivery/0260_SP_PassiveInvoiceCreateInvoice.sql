USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceCreateInvoice')
    DROP PROCEDURE [dbo].[PassiveInvoiceCreateInvoice]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceCreateInvoice]
	@TemplateId INT,
	@NumberParams VARCHAR(100),
	@DateParams DATE,
	@CurrencyId INT,
	@TotalNoVat DECIMAL(18,2),
	@VatPercentage DECIMAL(18,2),
	@VatValue DECIMAL(18,2),
	@TotalVat DECIMAL(18,2),
	@FileNamePdf VARCHAR(100),
	@FileName VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @PassiveInvoiceId INT;

   	INSERT INTO [dbo].[PassiveInvoices]
           ([PassiveInvoiceTemplateId]
           ,[LastReconciliationExecutionId]
           ,[ReconciliationStatusId]
           ,[ReconciliationErrorCode]
           ,[ReconciliationErrorDescription]
           ,[Number]
           ,[Date]
           ,[CurrencyId]
           ,[TotalNoVat]
           ,[VatPercentage]
           ,[VatValue]
           ,[TotalVat]
           ,[FileNamePdf]
           ,[FileName]
           ,[IsDeleted])
     VALUES
			(@TemplateId
		   ,NULL
		   ,1
		   ,NULL
		   ,NULL
		   ,@NumberParams
		   ,@DateParams
		   ,@CurrencyId
		   ,@TotalNoVat
		   ,@VatPercentage
		   ,@VatValue
		   ,@TotalVat
		   ,@FileNamePdf
		   ,@FileName
		   , 0)

	SET @PassiveInvoiceId = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceId AS PassiveInvoiceId
END

GO
