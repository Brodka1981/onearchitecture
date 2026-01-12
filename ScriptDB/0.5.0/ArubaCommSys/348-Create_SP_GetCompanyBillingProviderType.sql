SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyBillingProviderType')
    DROP PROCEDURE dbo.[GetCompanyBillingProviderType]
GO


Create PROCEDURE [dbo].[GetCompanyBillingProviderType]
	@CompanyCode varchar(64)
AS
BEGIN
	
	SELECT opt.BillingProviderType
	FROM CUST_Subjects as sub inner join CUST_SubjectsCompanyOptions as opt on sub.SubjectId = opt.SubjectCompanyId
	where sub.SubjectCode = @CompanyCode


END





GO
COMMIT
GO
