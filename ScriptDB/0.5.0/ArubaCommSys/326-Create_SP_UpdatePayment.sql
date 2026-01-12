SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdatePayment')
    DROP PROCEDURE dbo.[UpdatePayment]
GO

CREATE PROCEDURE [dbo].[UpdatePayment]
	
	@PaymentId int,	
	@CompanyID int,
	@CompanyPaymentTypeID int,
	@PaymentStatusID int,
	@Description varchar(250),
	@CurrencyID int ,
	@Amount decimal(18,2),
	@CreditDate datetime,
	@InvoiceReference varchar(250),
	@ShopCode varchar(50),
	@AuthorizationCode varchar(50),
	@PayerName varchar(50),
	@PayerEmail varchar(50),
	@PaymentDate date,
	@BankTransactionCode varchar(35),
	@PaymentReason varchar(50),
	@VCC varchar(4),
	@PostOffice varchar(5),
	@PostalSlipRef varchar(16),
	@PostalSlipCheck varchar(2),
	@TransactionID varchar(255),
	@ExportedToBilling bit,	
	@ModifiedBy varchar(64),
	@Result_Update int OUTPUT

	
AS
BEGIN
	SET NOCOUNT ON

	set @Result_Update = 0

UPDATE [dbo].[COMM_Payments]
   SET CompanyID	  	= @CompanyID
	,CompanyPaymentTypeID 		= @CompanyPaymentTypeID
	,PaymentStatusID 	= @PaymentStatusID
	,[Description] 		= @Description
	,CurrencyID 		= @CurrencyID
	,Amount 			= @Amount
	,CreditDate 		= @CreditDate
	,InvoiceReference 	= @InvoiceReference
	,ShopCode 			= @ShopCode
	,AuthorizationCode 	= @AuthorizationCode
	,PayerName 			= @PayerName
	,PayerEmail 		= @PayerEmail
	,PaymentDate 		= @PaymentDate
	,BankTransactionCode = @BankTransactionCode
	,PaymentReason 		= @PaymentReason
	,VCC 				= @VCC
	,PostOffice 		= @PostOffice
	,PostalSlipRef 		= @PostalSlipRef
	,PostalSlipCheck 	= @PostalSlipCheck
	,TransactionID 		= @TransactionID
	,ExportedToBilling 	= @ExportedToBilling
	,ModifiedOnUct 		= getdate()
	,ModifiedBy 		= @ModifiedBy

 WHERE PaymentID = @PaymentID

 if @@ROWCOUNT > 0
   begin
	set @Result_Update = 1
 
   end
   
 END



GO
COMMIT
GO
