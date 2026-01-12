SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ImportOffersGetCategoriesForMappings')
    DROP PROCEDURE dbo.[ImportOffersGetCategoriesForMappings]
GO

CREATE PROCEDURE ImportOffersGetCategoriesForMappings AS
BEGIN

SELECT ProductCategoryCode, ProductCategoryID FROM dbo.COMM_ProductCategories WHERE ProductCategoryCode IN('TSSD','TSM','TSWM','BF','BC')

END
go

commit
go
