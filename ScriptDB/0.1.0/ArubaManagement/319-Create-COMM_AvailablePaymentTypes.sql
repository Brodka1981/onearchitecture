SET XACT_ABORT ON
BEGIN TRAN
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_AvailablePaymentTypes]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[COMM_AvailablePaymentTypes](
	[CompanyID] [int] NOT NULL,
	[ProductFamilyID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[PaymentTypeID] [int] NOT NULL,
	[Description] [varchar](64) NOT NULL,
	[IsEnabled] [bit] NOT NULL,
	[RedirectUrl] [nvarchar](128) NULL,
	[CreatedOnUtc] [datetime] NULL,
	[CreatedBy] [varchar](64) NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
	[RelativeIndex] [int] NULL,
 CONSTRAINT [PK_COMM_AvailablePaymentTypes] PRIMARY KEY CLUSTERED 
(
	[CompanyID] ASC,
	[ProductFamilyID] ASC,
	[ProductID] ASC,
	[PaymentTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[COMM_AvailablePaymentTypes] ADD  DEFAULT ((0)) FOR [ProductID]


END

GO

if exists (select 1 from sys.procedures where name = 'GetPaymentTypes')
	drop proc [GetPaymentTypes]
go

CREATE procedure [dbo].[GetPaymentTypes]
	@CompanyID int,
	@ProductFamilyID int,
	@ProductID int = null
as
Begin

	if((@ProductID is not null) and  (@ProductID > 0)) 
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and ProductID = @ProductID
			   and IsEnabled = 1
		END
	else
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and IsEnabled = 1
		END
end

GO

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 63)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 63, 'Pagamento con credito', 0, null, null)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 87)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 87, 'Pagamento Unico', 0, null, null)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 89)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 89, 'PagamentoUnicoBonifico', 0, null, null)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 90)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 90, 'PagamentoUnicoBollettino', 0, null, null)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 99)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 99, 'Altra Modalita', 0, null, null)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 100)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 100, 'Bollettino Postale', 1, 'http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@',3)
end

if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 101)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 101, 'Carta di Credito', 1, 'http://serverdedicati.aruba.it/pay.asp?idordine=@ORDERID@',0)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 102)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 102, 'Bonifico Bancario', 1, 'http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@',2)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 103)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 103, 'RidBancario', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 104)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 104, 'Credito', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 105)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 105, 'Cassa Contanti', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 106)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 106, 'Omaggio', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 107)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 107, 'Contrassegno', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 108)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 108, 'GiroConto', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 109)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 109, 'Prepagato', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 110)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 110, 'Mandato di Pagamento', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 111)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 111, 'Autorizzazione al prelievo con carta di credito', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 113)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 113, 'Rimborso', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 116)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 116, 'Pagamento posticipato a 30 gg. fine mese', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 117)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 117, 'Pagamento posticipato a 60 gg. fine mese', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 118)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 118, 'Pagamento posticipato a 90 gg. fine mese', 0, null, null)
end
if not exists (select * from [COMM_AvailablePaymentTypes] where [CompanyID] = 1 and [ProductFamilyID] =4 and [ProductID] = 0 and [PaymentTypeID] = 119)
begin
INSERT [dbo].[COMM_AvailablePaymentTypes] ([CompanyID], [ProductFamilyID], [ProductID], [PaymentTypeID], [Description], [IsEnabled], [RedirectUrl],[RelativeIndex]) VALUES (1, 4, 0, 119, 'PayPal', 1, 'http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@ORDERID@',1)
end

COMMIT
GO