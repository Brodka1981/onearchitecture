USE [ArubaCommSys]
GO
/****** Object:  StoredProcedure [dbo].[Get_TechnorailID_Articoli] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
IF EXISTS (SELECT type_desc, type FROM sys.procedures WITH(NOLOCK) WHERE NAME = 'Get_TechnorailID_Articoli' AND type = 'P')
BEGIN
	  DROP PROCEDURE dbo.Get_TechnorailID_Articoli
END
GO
CREATE PROCEDURE [dbo].[Get_TechnorailID_Articoli] 
	@PriceListElementID varchar(100)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT cptsm.TechnorailID FROM COMM_PriceListElements cple
         INNER JOIN COMM_ProductTechnorailSingleMappings cptsm ON cple.ProductID = cptsm.ProductID
			WHERE cple.PriceListElementID = @PriceListElementID 
END
GO
