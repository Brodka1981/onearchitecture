SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPaymentOrderReminds')
    DROP PROCEDURE dbo.[GetPaymentOrderReminds]
GO


CREATE PROCEDURE [dbo].[GetPaymentOrderReminds]
	 @BrandCode varchar(50),
	 @DayPeriod int 

AS
BEGIN
	
	SELECT	orders.OrderID, orders.CreatedOnUtc, categories.ProductCategoryCode, 
			orders.Description, orders.TotalPriceWithVat, custIdentities.Email, sub.SubjectCode CustomerCode
	FROM	COMM_Orders as orders
		JOIN	COMM_ProductCategories as categories
			ON		categories.ProductCategoryID = orders.MainCategoryID	
		JOIN	CUST_SubjectIdentities as custIdentities
			ON		custIdentities.SubjectId = orders.PurchaserSubjectID and custIdentities.SubjectIdentityTypeId = 1
		inner join CUST_Subjects sub on sub.SubjectId = orders.PurchaserSubjectID
		inner join COMM_Brands b on b.BrandId=orders.SellerBrandID
	WHERE 	orders.StatusID = 1 AND
		orders.BillingStatusID = 1 AND
		b.BrandCode = @BrandCode AND 
		datediff(day, orders.CreatedOnUtc, getdate()) = @DayPeriod

END





GO
COMMIT
GO
