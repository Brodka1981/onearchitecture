SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* COMM_AvailablePaymentTypes *************
*/
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 63)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 63, 'Pagamento con credito', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 87)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 87, 'Pagamento Unico', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 89)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 89, 'PagamentoUnicoBonifico', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 90)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 90, 'PagamentoUnicoBollettino', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 99)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 99, 'Altra Modalita', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 100)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 100, 'Bollettino Postale', 1, 'http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@',3)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 101)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 101, 'Carta di Credito', 1, 'http://serverdedicati.aruba.it/pay.asp?idordine=@ORDERID@',0)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 102)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 102, 'Bonifico Bancario', 1, 'http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@',2)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 103)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 103, 'RidBancario', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 104)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 104, 'Credito', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 105)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 105, 'Cassa Contanti', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 106)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 106, 'Omaggio', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 107)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 107, 'Contrassegno', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 108)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 108, 'GiroConto', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 109)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 109, 'Prepagato', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 110)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 110, 'Mandato di Pagamento', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 111)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 111, 'Autorizzazione al prelievo con carta di credito', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 113)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 113, 'Rimborso', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 116)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 116, 'Pagamento posticipato a 30 gg. fine mese', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 117)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 117, 'Pagamento posticipato a 60 gg. fine mese', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 118)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 118, 'Pagamento posticipato a 90 gg. fine mese', 0, null, null)
END
IF NOT EXISTS (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 119)
BEGIN
	INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 119, 'PayPal', 1, 'http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@ORDERID@',1)
END

COMMIT
GO