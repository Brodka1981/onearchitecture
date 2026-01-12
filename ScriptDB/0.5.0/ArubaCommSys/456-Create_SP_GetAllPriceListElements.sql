SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllPriceListElements')
    DROP PROCEDURE dbo.[GetAllPriceListElements]
GO

CREATE PROCEDURE [dbo].[GetAllPriceListElements]
	@BrandCode varchar(64),
	@CustomerCode varchar(60) = NULL,
	@CustomerPriceListID INT OUTPUT
AS
BEGIN
	IF @CustomerCode IS NOT NULL
		SELECT @CustomerPriceListID = PriceListID FROM dbo.CUST_Subjects WHERE UPPER(SubjectCode) = UPPER(@CustomerCode)
	
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where UPPER(BrandCode)=UPPER(@BrandCode)
	 
	declare @BrandPriceListID int
	SELECT @BrandPriceListID = PriceListID FROM COMM_Brands WHERE BrandID = @BrandID
			 
	SELECT
		E.PriceListElementID,
		E.Price,
		E.MaxDurationPeriods,
		E.DurationPeriods,
		E.PeriodTypeID,
		E.PricingTypeID,
		E.ProductID,
		E.StatusID,
		S.Description AS StatusDescription,
		E.PriceListID,
		E.CreatedOnUtc,
		E.CreatedBy,
		E.ModifyOnUtc,
		E.ModifiedBy,
		E.ModifierCallback,
		P.PriceListCode
	FROM
		dbo.COMM_PriceListElements AS E
		INNER JOIN dbo.COMM_PriceListElementStatus AS S ON E.StatusID = S.StatusID
		INNER JOIN dbo.COMM_PriceLists AS P ON E.PriceListID = P.PriceListID
		
	WHERE
		P.BrandID = @BrandID
	and	(P.PriceListID = @BrandPriceListID or (P.PriceListID = isnull(@CustomerPriceListID, @BrandPriceListID)))
END




GO
COMMIT
GO
