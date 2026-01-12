USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_City_Update')
 DROP PROCEDURE [dbo].[USP_City_Update]
GO

CREATE PROCEDURE [dbo].[USP_City_Update]
	-- Parametri in input
	@IDProvince int = NULL,
	@CountryID int = NULL,
	@CodiceCatastaleNew nvarchar(4) = NULL,
	@CodiceCatastaleOld nvarchar(4) = NULL,
	@IsSuppressed bit = 0,

	-- Parametri in output
	@Return INT = NULL OUTPUT,
    @DescErrore  VARCHAR(500) = '' OUTPUT

AS
BEGIN

	IF (@IDProvince is null OR @IDProvince=0)
	BEGIN
		SET @Return = -1
		SET @DescErrore = '@IDProvince non valorizzato'
		RETURN
	END

	UPDATE [dbo].[CUST_Cities]
	SET [ProvinceID] = @IDProvince
		,[Code] = @CodiceCatastaleNew
		,[Suppressed] = @IsSuppressed
	WHERE [Code] = @CodiceCatastaleOld

	SET @Return = 1
	SET @DescErrore = ''
END

GO