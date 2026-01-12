SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyPaymentConditions')
	DROP PROCEDURE [dbo].[GetCompanyPaymentConditions]
GO




CREATE PROCEDURE [dbo].[GetCompanyPaymentConditions]
	@CompanyCode varchar(64),
	@CompanyPaymentConditionCode varchar(64) = NULL,
	@IsDefault bit = NULL
AS
	BEGIN
		SELECT conditions.*,
			   s.SubjectCode CompanyCode	 
		FROM dbo.COMM_CompanyPaymentConditions as conditions
			INNER JOIN CUST_Subjects s ON s.SubjectId = conditions.CompanyID AND s.SubjectTypeId = 2
		WHERE s.SubjectCode = @CompanyCode 
		  AND (@CompanyPaymentConditionCode IS NULL OR conditions.CompanyPaymentConditionCode = @CompanyPaymentConditionCode)
		  AND (@IsDefault IS NULL OR conditions.IsDefault = @IsDefault)
		
		ORDER BY ISNUMERIC(RelativeIndex) DESC, [RelativeIndex]
	END

GO

COMMIT
GO