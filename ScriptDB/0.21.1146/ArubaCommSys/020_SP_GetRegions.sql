USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.GetRegions') AND type = N'P')
	DROP PROCEDURE [dbo].[GetRegions];
GO

CREATE PROCEDURE [dbo].[GetRegions]
    @IsoCodes nvarchar(2000)
AS
BEGIN

	DECLARE @selectAll INT
	SET @selectAll = 0

	IF @IsoCodes IS NULL OR @IsoCodes = ''
	BEGIN
		SET @selectAll = 1
	END

	SELECT * 
	FROM [dbo].[CUST_Regions]
	WHERE CountryID IN (
		SELECT CountryID
		FROM [dbo].[CUST_Countries]
		WHERE CHARINDEX(IsoCode, @IsoCodes) > 0 OR (1=@selectAll)
	)
	--AND SUPPRESSED = 0
	
END
