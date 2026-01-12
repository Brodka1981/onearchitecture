/*SET XACT_ABORT ON

BEGIN TRANSACTION
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
		
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PaymentFileType] WHERE [PaymentFileTypeID] = 1)
BEGIN
		INSERT INTO [dbo].[COMM_PaymentFileType] ([PaymentFileTypeID],[Description],[Extension],[MaxSize],[ImportPaymentProviderType])
		VALUES (1,'PayPal','.txt',5242880,'Aruba.Interfaces.ImportPaymentProvider.PayPal.PayPalImportPaymentProvider')
END		
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PaymentFileType] WHERE [PaymentFileTypeID] = 2)
BEGIN		
		INSERT INTO [dbo].[COMM_PaymentFileType] ([PaymentFileTypeID],[Description],[Extension],[MaxSize],[ImportPaymentProviderType])
		VALUES (2,'BancaIntesaWireTransfers','.wir',10485760,NULL)
END
		
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PaymentFileType] WHERE [PaymentFileTypeID] = 3)
BEGIN
		INSERT INTO [dbo].[COMM_PaymentFileType] ([PaymentFileTypeID],[Description],[Extension],[MaxSize],[ImportPaymentProviderType])
		VALUES (3,'BancaSellaCreditCard','.txt',5242880,'Aruba.Interfaces.ImportPaymentProvider.BancaSella.BancaSellaImportPaymentProvider')
END

IF NOT EXISTS(SELECT * FROM [dbo].[COMM_PaymentFileType] WHERE [PaymentFileTypeID] = 4)
BEGIN
		INSERT INTO [dbo].[COMM_PaymentFileType] ([PaymentFileTypeID],[Description],[Extension],[MaxSize],[ImportPaymentProviderType])
		VALUES (4,'PostalSlip','.pos',10485760,NULL)
END		

COMMIT
GO
*/