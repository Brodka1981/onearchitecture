USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Geography_GetOrAddProvinceByProvinceCode')
 DROP PROCEDURE [dbo].[USP_Geography_GetOrAddProvinceByProvinceCode]
GO

CREATE PROCEDURE [dbo].[USP_Geography_GetOrAddProvinceByProvinceCode]
	@ProvinceCode varchar(2),
	@ProvinceName varchar(100),
	@IdProvince int OUTPUT,
	@DescErrore varchar(500) = 'TESTNULL' OUTPUT
AS
BEGIN

	SELECT @IdProvince = [ProvinceId]
	FROM [ArubaCommSys].[dbo].[CUST_Provinces]
	WHERE Code = @ProvinceCode

	-- SE NON ESISTE LA PROVINCIA allora devo aggiungerla
	IF @IdProvince IS NULL 
	BEGIN
		INSERT INTO [ArubaCommSys].[dbo].[CUST_Provinces]
			([CountryID]
			,[Code]
			,[NameEnglish])
			VALUES
			('260'
			,@ProvinceCode
			,@ProvinceName)

		SELECT @IdProvince = @@IDENTITY

		IF @IdProvince IS NULL
		BEGIN
			SET @IdProvince = -1
			SET @DescErrore = 'Errore nella ricerca/inserimento della provincia'
		END
	END
END

GO
