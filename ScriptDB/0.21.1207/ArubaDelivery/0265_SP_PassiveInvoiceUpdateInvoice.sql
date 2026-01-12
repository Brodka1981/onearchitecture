USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateInvoice')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateInvoice]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateInvoice]
	@PassiveInvoiceId INT,
	@NumberParams VARCHAR(100),
	@DateParams DATE,
	@CurrencyId INT,
	@TotalNoVat DECIMAL(18,2),
	@VatPercentage DECIMAL(18,2),
	@VatValue DECIMAL(18,2),
	@TotalVat DECIMAL(18,2),
	@FileNamePdf VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;

   UPDATE [dbo].[PassiveInvoices] 
   SET
           [Number] = @NumberParams
           ,[Date] = @DateParams
           ,[CurrencyId] = @CurrencyId
           ,[TotalNoVat] = @TotalNoVat
           ,[VatPercentage] = @VatPercentage
           ,[VatValue] = @VatValue
           ,[TotalVat] = @TotalVat
           ,[FileNamePdf] = @FileNamePdf
	WHERE
		PassiveInvoiceId = @PassiveInvoiceId
END

GO
