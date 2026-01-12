SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertSignalledPayment')
    DROP PROCEDURE dbo.[InsertSignalledPayment]
GO
CREATE PROCEDURE [dbo].[InsertSignalledPayment]
	@SignalledPaymentID int output,
	@CompanyCode varchar(64),
	@PaymentTypeCode varchar(50),
	@PaymentTypeSubCode varchar(50),
	@SignalledPaymentStatusID int,
	@OrderCode varchar(100),
	@Description varchar(50),
	@CurrencyCode varchar(50),
	@Amount decimal(18, 2),
	@ShopCode varchar(50),
	@AuthorizationCode varchar(50),
	@PayerName varchar(50),
	@PayerEmail varchar(50),
	@PaymentDate date,
	@CreatedBy varchar(64)
AS
BEGIN
	SET NOCOUNT ON

	declare @CurrencyID int
	
	select @CurrencyID = currencyID 
	from [dbo].[COMM_Currencies]
	where [CurrencyCode] = @CurrencyCode
	
	declare @OrderID int
	
	select @OrderID = OrderID 
	from [dbo].[COMM_Orders]
	where [OrderCode] = @OrderCode
	
	declare @CompanyId int
	select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = @CompanyCode and subjectTypeId=2
	declare @PaymentTypeID int
	select @PaymentTypeID = paymentTypeID from COMM_PaymentTypes where PaymentTypeCode = @PaymentTypeCode
	declare @CompanyPaymentTypeId int
	select @CompanyPaymentTypeId = CompanyPaymentTypeID from COMM_CompanyPaymentTypes where CompanyID = @CompanyId AND PaymentTypeID = @PaymentTypeID AND PaymentTypeSubCode = @PaymentTypeSubCode


INSERT INTO [dbo].[COMM_SignalledPayments]
           ([CompanyID],
			[CompanyPaymentTypeID],
			[SignalledPaymentStatusID],
			[OrderID],
			[Description],
			[CurrencyID],
			[Amount],
			[ShopCode],
			[AuthorizationCode],
			[PayerName],
			[PayerEmail],
			[PaymentDate],
			[CreatedBy])
     VALUES
           (@CompanyID,
			@CompanyPaymentTypeID,
			@SignalledPaymentStatusID,
			@OrderID,
			@Description,
			@CurrencyID,
			@Amount,
			@ShopCode,
			@AuthorizationCode,
			@PayerName,
			@PayerEmail,
			@PaymentDate,
			@CreatedBy)         

SELECT @SignalledPaymentID = SCOPE_IDENTITY()

END


GO
COMMIT
GO
