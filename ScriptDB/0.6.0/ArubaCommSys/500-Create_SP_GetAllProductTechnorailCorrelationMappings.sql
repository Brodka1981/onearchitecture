USE [ArubaCommSys]
go

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductTechnorailCorrelationMappings')
    DROP PROCEDURE dbo.[GetAllProductTechnorailCorrelationMappings]
GO

CREATE PROCEDURE [dbo].[GetAllProductTechnorailCorrelationMappings]	
AS
BEGIN		
	
	SELECT * FROM [dbo].[COMM_ProductTechnorailCorrelationMappings]
	    	
END

go
commit

