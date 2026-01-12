SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetProductCodeByIdVarianteArticolo')
   DROP PROCEDURE [dbo].[USP_GetProductCodeByIdVarianteArticolo]
GO

CREATE PROCEDURE [dbo].[USP_GetProductCodeByIdVarianteArticolo]	
	@IdVarianteArticolo Int
AS
BEGIN

	SELECT p.ProductCode, TechnorailID 
	FROM [dbo].[COMM_ProductTechnorailSingleMappings] AS m
	JOIN [dbo].[COMM_Products] AS p ON m.ProductID = p.ProductID
	WHERE [MappingTypeID] = 1 AND m.IDVarianteArticolo_Technorail = @IdVarianteArticolo

END
GO

COMMIT
GO