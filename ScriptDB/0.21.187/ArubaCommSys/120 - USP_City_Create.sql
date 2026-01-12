USE [ArubaCommSys]
GO
/****** Object:  StoredProcedure [dbo].[USP_City_Update]    Script Date: 05/29/2017 10:15:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_City_Create')
 DROP PROCEDURE [dbo].[USP_City_Create]
GO

CREATE PROCEDURE [dbo].[USP_City_Create]
	-- Parametri in input
	@Name nvarchar(50),
	@ProvinceId int,
	@CountryId int,
	@CodiceCatastale nvarchar(4) = NULL,
	@IsSuppressed bit,
	
	-- Parametri in output
	@CityId INT = NULL OUTPUT,
    @DescErrore  VARCHAR(500) = '' OUTPUT

AS
BEGIN
	
	SELECT @CityId = [CityID]
	FROM [ArubaCommSys].[dbo].[CUST_Cities]
	WHERE [NameEnglish] = @Name

	IF @CityId IS NOT NULL
	BEGIN
		SET @DescErrore = 'Esiste un comune con lo stesso nome'
		SET @CityId = -1
		RETURN
	END

	INSERT INTO [dbo].[CUST_Cities]
           ([ProvinceID]
           ,[CountryID]
           ,[Code]
           ,[NameEnglish]
		   ,[Suppressed])
     VALUES
		(@ProvinceId,
		@CountryId,
		@CodiceCatastale,
		@Name,
		@IsSuppressed)

	-- Recupero l'id del record appena inserito
	SELECT @CityId = SCOPE_IDENTITY()
END

GO