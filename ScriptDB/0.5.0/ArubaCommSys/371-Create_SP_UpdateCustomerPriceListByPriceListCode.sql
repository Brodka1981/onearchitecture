SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateCustomerPriceListByPriceListCode')
    DROP PROCEDURE dbo.[UpdateCustomerPriceListByPriceListCode]
GO


CREATE PROCEDURE [dbo].[UpdateCustomerPriceListByPriceListCode]
	-- Add the parameters for the stored procedure here
	@CustomerCode varchar(64),
	@PriceListCode varchar(50),
	@modifiedBy varchar(64)
AS
BEGIN
	declare @PriceListId int
	
	SELECT @PriceListID = PriceListID
	FROM [dbo].[COMM_PriceLists]
	WHERE PriceListCode = @PriceListCode

	UPDATE [dbo].[CUST_Subjects]
	SET PriceListID = @PriceListID, ModifiedBy = @modifiedBy
	WHERE [SubjectCode] = @CustomerCode
END





GO
COMMIT
GO
