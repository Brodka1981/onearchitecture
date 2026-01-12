USE [ArubaCommSys]
go

SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'FN' AND name = 'GetQuantityFromProductName')
    DROP FUNCTION dbo.[GetQuantityFromProductName]
GO

CREATE FUNCTION [dbo].[GetQuantityFromProductName]
(
	@ProductName VARCHAR(64)
)
RETURNS INT
AS
BEGIN
	SET @ProductName = LTRIM(RTRIM(@ProductName))
	DECLARE @Result INT = 1
	DECLARE @StartIndex INT
	DECLARE @EndIndex INT
	SELECT @StartIndex = PATINDEX('%[0-9]x %', @ProductName)
	SELECT @EndIndex = PATINDEX('%x %', @ProductName) - 1

	IF @StartIndex > 0 AND @EndIndex > 0
		SET @Result = SUBSTRING(@ProductName, @StartIndex, @EndIndex)

	RETURN @Result
END

go
commit
