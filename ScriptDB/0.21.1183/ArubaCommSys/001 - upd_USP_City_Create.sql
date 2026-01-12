use [ArubaCommSys]

BEGIN TRANSACTION;
GO

/****** Object:  StoredProcedure [dbo].[[USP_City_Create]    Script Date: 31/05/2022 16:58:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS ( SELECT * 
            FROM   sysobjects 
            WHERE  id = object_id(N'[dbo].[USP_City_Create]') 
                   and OBJECTPROPERTY(id, N'IsProcedure') = 1 )
     DROP PROCEDURE [dbo].[USP_City_Create]
GO 
/****** Object:  StoredProcedure [dbo].[USP_City_Create]    Script Date: 31/05/2022 16:58:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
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
	AND [Suppressed]!=1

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

COMMIT TRANSACTION;

