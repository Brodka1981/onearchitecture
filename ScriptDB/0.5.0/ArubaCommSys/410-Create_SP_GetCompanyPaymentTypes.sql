SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyPaymentTypes')
    DROP PROCEDURE dbo.[GetCompanyPaymentTypes]
GO



CREATE PROCEDURE [dbo].[GetCompanyPaymentTypes]
	@CompanyCode varchar(64),
	@PaymentTypeCode varchar(64) = NULL,
	@PaymentTypeSubCode varchar(64) = NULL,
	@IsEnabled bit = NULL,
	@IsPublic bit = NULL
AS
BEGIN

	Select company.*,
	       pay.PaymentTypeCode,	
		   pay.Description,pay.RequiresRedirect,pay.IsSynchronous,
	       s.SubjectCode CompanyCode	 
	  from dbo.COMM_CompanyPaymentTypes as company
	       inner join dbo.COMM_PaymentTypes as pay On company.PaymentTypeID = pay.PaymentTypeID
	       inner join CUST_Subjects s on s.SubjectId=company.CompanyID and s.SubjectTypeId=2
	where company.IsEnabled = 1 AND s.SubjectCode = @CompanyCode 
	  AND (@PaymentTypeCode  is null or pay.PaymentTypeCode = @PaymentTypeCode)
	  and (@PaymentTypeSubCode is null or company.PaymentTypeSubCode = @PaymentTypeSubCode)
	   AND (@IsEnabled  is null or company.IsEnabled = @IsEnabled)
		AND (@IsPublic  is null or company.IsPublic = @IsPublic)
		
	ORDER BY ISNUMERIC(company.RelativeIndex) DESC, company.RelativeIndex
END

GO

COMMIT
GO
