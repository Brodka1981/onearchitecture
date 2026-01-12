SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPayment')
    DROP PROCEDURE dbo.[InsertPayment]
GO


CREATE PROCEDURE [dbo].[InsertPayment]
	@CompanyCode varchar(64),
	@PaymentTypeCode varchar(50),
	@PaymentTypeSubCode varchar(50),
	@PaymentStatusID int,	
	@CurrencyCode varchar(50) ,
	@Amount decimal(18,2),
	@CreditDate datetime,	
	@AuthorizationCode varchar(50)='',	
	@PaymentDate date,
	@BankTransactionCode varchar(35)='',	
	@VCC varchar(4)='',
	@PostOffice varchar(5)='',	
	@TransactionID varchar(255)='',
	@PostalSlipRef	varchar(16),
	@PostalSlipCheck	varchar(2),
	@CreatedOnUtc	datetime,
	@CreatedBy	varchar(64),	
	@PaymentId int output
	
AS
BEGIN
	SET NOCOUNT ON

	declare @CompanyId int
select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = @CompanyCode and subjectTypeId=2
declare @PaymentTypeID int
select @PaymentTypeID = paymentTypeID from COMM_PaymentTypes where PaymentTypeCode = @PaymentTypeCode
declare @CompanyPaymentTypeId int
select @CompanyPaymentTypeId = CompanyPaymentTypeID from COMM_CompanyPaymentTypes where CompanyID = @CompanyId AND PaymentTypeID = @PaymentTypeID AND PaymentTypeSubCode = @PaymentTypeSubCode

	declare @currencyID int
	
	select @currencyID = currencyID 
	from [dbo].[COMM_Currencies]
	where [CurrencyCode] = @currencycode

INSERT INTO [dbo].[COMM_Payments]
           ([CompanyID]
           ,[CompanyPaymentTypeID]
           ,[PaymentStatusID]          
           ,[CurrencyID]
           ,[Amount]
           ,[CreditDate]               
           ,[AuthorizationCode]          
           ,[PaymentDate]
           ,[BankTransactionCode]           
           ,[VCC]
           ,[PostOffice]           
           ,[TransactionID]  
		   ,[PostalSlipRef]
		   ,[PostalSlipCheck]	
		   ,[CreatedOnUtc]
		   ,[CreatedBy]		  
		   )
     VALUES
           (@CompanyID
           ,@CompanyPaymentTypeID
           ,@PaymentStatusID          
           ,@CurrencyID
           ,@Amount
           ,@CreditDate                    
           ,@AuthorizationCode           
           ,@PaymentDate
           ,@BankTransactionCode          
           ,@VCC
           ,@PostOffice          
           ,@TransactionID          
           ,@PostalSlipRef
           ,@PostalSlipCheck
           ,@CreatedOnUtc
           ,@CreatedBy
           )         

SELECT @PaymentId = SCOPE_IDENTITY()

		   
END


GO
COMMIT
GO
