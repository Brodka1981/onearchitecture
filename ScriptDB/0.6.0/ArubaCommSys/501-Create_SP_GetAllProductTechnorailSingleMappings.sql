USE [ArubaCommSys]
go

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductTechnorailSingleMappings')
    DROP PROCEDURE dbo.[GetAllProductTechnorailSingleMappings]
GO

CREATE PROCEDURE [dbo].[GetAllProductTechnorailSingleMappings]	
AS
BEGIN		
	
	SELECT * FROM [dbo].[COMM_ProductTechnorailSingleMappings]
	
END

go
commit

