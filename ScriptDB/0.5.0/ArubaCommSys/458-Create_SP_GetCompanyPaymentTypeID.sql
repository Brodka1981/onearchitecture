SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyPaymentTypeID')
    DROP PROCEDURE dbo.[GetCompanyPaymentTypeID]
GO

CREATE PROCEDURE [dbo].[GetCompanyPaymentTypeID]
	@CompanyCode varchar(64),
	@PaymentTypeCode varchar(64),
	@PaymentTypeSubCode varchar(50),
	@IsEnabled bit 
AS
BEGIN

	Select company.CompanyPaymentTypeID 
	  from dbo.COMM_CompanyPaymentTypes as company
	       inner join dbo.COMM_PaymentTypes as pay On company.PaymentTypeID = pay.PaymentTypeID
	       inner join CUST_Subjects s on s.SubjectId=company.CompanyID and s.SubjectTypeId=2
	where company.IsEnabled = 1 AND s.SubjectCode = @CompanyCode 
	  AND (pay.PaymentTypeCode = @PaymentTypeCode)
	  AND (company.PaymentTypeSubCode = @PaymentTypeSubCode)
	   AND (company.IsEnabled = @IsEnabled)
	
END



GO
COMMIT
GO