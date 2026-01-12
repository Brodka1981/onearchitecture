USE [ArubaCommSys]
GO
/****** Object:  UserDefinedFunction [dbo].[GetQuantityFromProductNameEx]    Script Date: 21/04/2022 10:39:26 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE Name = 'GetQuantityFromProductNameEx' AND Type IN ( N'FN', N'IF', N'TF', N'FS', N'FT' ))
BEGIN
    DROP FUNCTION [dbo].[GetQuantityFromProductNameEx]
END
GO

CREATE FUNCTION [dbo].[GetQuantityFromProductNameEx]
(
	@ProductName VARCHAR(64),
	@CurrentDigit INT = 1,
	@MaxQuantityDigits INT = 10
)
RETURNS INT
AS
BEGIN
	SET @ProductName = LTRIM(RTRIM(@ProductName))
	DECLARE @Result INT = -1
	DECLARE @ReturnedResult INT = -1
	DECLARE @StartIndex INT
	DECLARE @Length INT
	SELECT @StartIndex = PATINDEX('%[0-9]x %', @ProductName) - (@CurrentDigit -1)
	SELECT @Length = PATINDEX('%x %', @ProductName) - @StartIndex

	IF @StartIndex > 0 AND @Length > 0 
	BEGIN 
		DECLARE @Res VARCHAR(100) = SUBSTRING(@ProductName, @StartIndex, @Length)
		IF ISNUMERIC(@Res) = 1
			SET @Result = @Res
	END
	
	IF @Result <> -1 and @CurrentDigit < @MaxQuantityDigits
	BEGIN
		SET @ReturnedResult = [dbo].[GetQuantityFromProductNameEx](@ProductName, @CurrentDigit + 1, @MaxQuantityDigits);
		IF @ReturnedResult <> -1
			SET @Result = @ReturnedResult
	END

	IF @CurrentDigit = 1
		RETURN ABS(@Result)

	RETURN @Result
END
GO