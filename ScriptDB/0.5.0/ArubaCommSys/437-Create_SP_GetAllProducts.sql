SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProducts')
    DROP PROCEDURE dbo.[GetAllProducts]
GO

CREATE PROCEDURE [dbo].[GetAllProducts]
AS
BEGIN
	SELECT
		P.ProductID,
		P.ProductCode,
		P.Name AS ProductName,
		s.SubjectCode AS CompanyCode,
		V.VatRateID,
		V.Rate,
		P.ProductCategoryID,
		P.DisplayName
	FROM
		dbo.COMM_Products AS P
		INNER JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID
		INNER JOIN dbo.CUST_Subjects s on s.SubjectId=P.SellerSubjectID and s.SubjectTypeId=2
END




GO
COMMIT
GO
