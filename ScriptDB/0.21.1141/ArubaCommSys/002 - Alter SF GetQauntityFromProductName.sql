USE [ArubaCommSys]
GO
/****** Object:  UserDefinedFunction [dbo].[GetQuantityFromProductName]    Script Date: 21/04/2022 10:39:26 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER FUNCTION [dbo].[GetQuantityFromProductName]
(
	@ProductName VARCHAR(64)
)
RETURNS INT
AS
BEGIN
	RETURN [dbo].[GetQuantityFromProductNameEx](@ProductName, 1, 10);
END
GO