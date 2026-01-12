SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBillingProductCode')
    DROP PROCEDURE dbo.[GetBillingProductCode]
GO

CREATE PROCEDURE [dbo].[GetBillingProductCode]
	@ProductCode varchar(50),
	@CompanyCode varchar(64),
	@PricingTypeID int
AS

BEGIN

	declare @ProductId int
	select @ProductId = ProductID from COMM_Products where ProductCode = @ProductCode
	declare @CompanyId int
	select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = @CompanyCode and subjectTypeId=2
	
	select ProductCode from COMM_ProductBillingMapping where ProductID = @ProductId and CompanyID = @CompanyId and PricingTypeID = @PricingTypeID

END



GO
COMMIT
GO
