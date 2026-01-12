SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPayments')
    DROP PROCEDURE dbo.[GetPayments]
GO

CREATE procedure [dbo].[GetPayments]       

      
		@CustomerCode varchar(64) = null,
		@OrderCode varchar(64) = null,
		@TransactionID varchar(255) = null,
		--@PaymentStatusID int = null,	
		@PaymentStatusIDs varchar(max) = null,	
		@PaymentTypeCode varchar(50) = null,
		@PaymentTypeSubCode varchar(50) = null,	
		@PaymentStatusUtcBegin datetime = null,
		@PaymentStatusUtcEnd datetime = null,	
		
		@PaymentID int = null,
		@CompanyCode varchar(64) = null,
		@CurrencyCode varchar(50) = null,
		@Amount decimal(18,2) = null,
		@AmountFrom decimal(18,2) = null,
		@AmountTo decimal (18,2) = null,
			
		@CurrentPage int,
		@PageSize int,	
		@TotRec INT = NULL OUTPUT
AS
	
BEGIN
	
	declare @CurrencyID int

	if (@CurrencyCode is not null) begin
			SELECT @CurrencyID = currencyID 
			FROM [dbo].[COMM_Currencies]
			WHERE [CurrencyCode] =@CurrencyCode 
		end
   else
		begin
			set @CurrencyID = null
		end


	SELECT @TotRec=count(distinct(p.paymentID))
	FROM [dbo].[COMM_Payments] as P	
    inner JOIN [dbo].[COMM_PaymentOrders]  po ON po.[PaymentID] = p.[PaymentID]  
	inner join [dbo].[COMM_Orders] O on o.[OrderID] = PO.[OrderID]
	inner join dbo.CUST_Subjects purcS on  purcS.SubjectID = O.[PurchaserSubjectID] and purcS.SubjectTypeId=4
	inner join dbo.CUST_Subjects comp on  comp.SubjectID = P.CompanyID and comp.SubjectTypeId=2
	inner join dbo.COMM_CompanyPaymentTypes CPT on P.CompanyPaymentTypeID = CPT.CompanyPaymentTypeID
	inner join dbo.COMM_PaymentTypes PT on CPT.PaymentTypeID = pt.PaymentTypeID

	WHERE
  
	  (@CustomerCode is null or purcS.SubjectCode= @Customercode)
	  AND (@OrderCode is null or o.[OrderCode]= @OrderCode)
	  AND (@PaymentStatusIDs is null or P.[PaymentStatusID]in(Select * from CSVToTable(@PaymentStatusIDs)))  
	  AND (@PaymentStatusUtcBegin is null or @PaymentStatusUtcBegin <= P.[PaymentDate])
	  AND (@PaymentStatusUtcEnd is null or @PaymentStatusUtcEnd >= P.[PaymentDate])
	  AND (@PaymentTypeCode is null or PT.PaymentTypeCode = @PaymentTypeCode)
	  AND (@PaymentTypeSubCode is null or CPT.PaymentTypeSubCode = @PaymentTypeSubCode)

	   AND (@PaymentID is null or P.PaymentID =@PaymentID)
	  AND (@CompanyCode is null or comp.SubjectCode = @CompanyCode)

	  AND (@CurrencyID is null or P.CurrencyID = @CurrencyID)
	  AND (@Amount is null or P.Amount =@Amount)
	  AND (@AmountFrom is null or P.Amount >=@AmountFrom)
	  AND (@AmountTo is null or P.Amount <=@AmountTo)
	  AND (@TransactionID is null or P.TransactionID = @TransactionID)


	  SELECT distinct A.[PaymentID]
	  ,A.CustomerCode 
	  ,A.PaymentStatusID
	  ,A.CompanyCode
	  ,A.InvoiceReference
	  ,A.AuthorizationCode
	  ,A.BankTransactionCode
	  ,A.VCC
	  ,A.PostOffice
	  ,A.PostalSlipRef
	  ,A.PostalSlipCheck
	  ,A.TransactionID
	  ,A.Amount
	  ,A.CreditDate
	  ,A.PaymentDate
	  ,A.CurrencyCode	
	  ,A.PaymentTypeCode 
	  ,A.PaymentTypeSubCode
	FROM
	(
		SELECT distinct P.[PaymentID]
		  ,purcS.SubjectCode CustomerCode
		  ,p.PaymentStatusID
		  ,comp.subjectCode as CompanyCode
		  ,P.InvoiceReference
		  ,P.AuthorizationCode
		  ,P.BankTransactionCode
		  ,P.VCC
		  ,P.PostOffice
		  ,P.PostalSlipRef
		  ,P.PostalSlipCheck
		  ,P.TransactionID
		  ,P.Amount
		  ,P.CreditDate
		  ,P.PaymentDate
		  ,(select CurrencyCode from [dbo].[COMM_Currencies] where [CurrencyID]=P.CurrencyID) as CurrencyCode
		  ,PT.PaymentTypeCode
		  ,CPT.PaymentTypeSubCode
		  ,ROW_NUMBER() OVER(ORDER BY P.[PaymentID] ASC) AS RowNum      
	  FROM [dbo].[COMM_Payments] as P	
			INNER JOIN [dbo].[COMM_PaymentOrders]  po ON po.[PaymentID] = p.[PaymentID]  
			INNER JOIN [dbo].[COMM_Orders] O on o.[OrderID] = PO.[OrderID]
			inner join dbo.CUST_Subjects purcS on  purcS.SubjectID = O.[PurchaserSubjectID] and purcS.SubjectTypeId=4
			inner join dbo.CUST_Subjects comp on  comp.SubjectID = P.CompanyID and comp.SubjectTypeId=2
			inner join dbo.COMM_CompanyPaymentTypes CPT on P.CompanyPaymentTypeID = CPT.CompanyPaymentTypeID
			inner join dbo.COMM_PaymentTypes PT on CPT.PaymentTypeID = pt.PaymentTypeID

	  WHERE	
	  (@CustomerCode is null or purcS.SubjectCode= @Customercode)
	  AND (@OrderCode is null or o.[OrderCode]= @OrderCode)
	  AND (@PaymentStatusIDs is null or P.[PaymentStatusID]in(Select * from CSVToTable( @PaymentStatusIDs)))  
	  AND (@PaymentStatusUtcBegin is null or @PaymentStatusUtcBegin <= P.[PaymentDate])
	  AND (@PaymentStatusUtcEnd is null or @PaymentStatusUtcEnd >= P.[PaymentDate])
	  AND (@PaymentTypeCode is null or PT.PaymentTypeCode = @PaymentTypeCode)
	  AND (@PaymentTypeSubCode is null or CPT.PaymentTypeSubCode = @PaymentTypeSubCode)

	  AND (@PaymentID is null or P.PaymentID =@PaymentID)
	  AND (@CompanyCode is null or comp.SubjectCode = @CompanyCode)
	  AND (@CurrencyID is null or P.CurrencyID = @CurrencyID)
	  AND (@Amount is null or P.Amount =@Amount)
	  AND (@AmountFrom is null or P.Amount >=@AmountFrom)
	  AND (@AmountTo is null or P.Amount <=@AmountTo)
	  AND (@TransactionID is null or P.TransactionID = @TransactionID)

	) as A
	WHERE
		(@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))	
END

GO
COMMIT
GO
