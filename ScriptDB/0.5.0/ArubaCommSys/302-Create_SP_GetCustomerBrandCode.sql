SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerBrandCode')
    DROP PROCEDURE dbo.[GetCustomerBrandCode]
GO

CREATE procedure [dbo].[GetCustomerBrandCode]
	@CustomerCode varchar(60)
as
Begin

	select UPPER(COMM_Brands.BrandCode) AS BrandCode
	  from CUST_Subjects
	       inner join COMM_Brands on ParentSubjectBrandId=COMM_Brands.BrandId
	 where UPPER(SubjectCode) = UPPER(@CustomerCode)
	   and SubjectTypeId = 4

End




GO
COMMIT
GO
