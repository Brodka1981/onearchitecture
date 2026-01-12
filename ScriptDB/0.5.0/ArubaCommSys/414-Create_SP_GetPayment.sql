SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPayment')
    DROP PROCEDURE dbo.[GetPayment]
GO

CREATE procedure [dbo].[GetPayment] 
 @PaymentID int

AS
BEGIN
	SELECT P.[PaymentID]		  
		  ,ps.[Description] as [PaymentStatus]		 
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
		  ,PT.PaymentTypeCode
		  ,CPT.PaymentTypeSubCode
		  ,(select CurrencyCode from [dbo].[COMM_Currencies] where [CurrencyID]=P.CurrencyID) as CurrencyCode
		  ,PT.[Description]	as PaymentTypeDescription
		  ,PS.PaymentStatusID
		  ,P.CompanyID
		  ,comp.SubjectCode CompanyCode
	  FROM [dbo].[COMM_Payments] as P	
			inner join [dbo].[COMM_PaymentStatus] PS on ps.PaymentStatusID = P.PaymentStatusID
			inner join dbo.COMM_CompanyPaymentTypes CPT on cpt.CompanyPaymentTypeID = p.CompanyPaymentTypeID
			inner join [dbo].[COMM_PaymentTypes] PT on PT.[PaymentTypeID] = CPT.PaymentTypeID
			inner join dbo.CUST_Subjects comp on comp.SubjectID = P.CompanyID
      WHERE P.PaymentID = @PaymentID
END		
GO
COMMIT
GO
