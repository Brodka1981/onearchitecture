USE [ArubaDelivery]
GO
ALTER PROCEDURE [dbo].[USP_Office365RefreshTokens_Get_Valid]
AS
BEGIN
	
	SELECT TOP 1 ID, Value, CreatedOnUtc
	FROM Office365RefreshTokens
	WHERE Invalid = 0
	order by CreatedOnUtc DESC
END
GO 
UPDATE Office365RefreshTokens
SET Invalid = 1
WHERE ID = 18;
GO