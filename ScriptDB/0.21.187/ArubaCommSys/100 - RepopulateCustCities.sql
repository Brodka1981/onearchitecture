USE [ArubaCommSys]

DECLARE @COUNTER int = 0;


DECLARE @SiglaProvincia nvarchar(2)
DECLARE @IDProvinceComm int
DECLARE @CityName nvarchar(512)
DECLARE @CityCode nvarchar(64)
DECLARE @CitySuppressed bit

BEGIN TRANSACTION

DELETE
FROM [dbo].[CUST_Cities]

DECLARE city_cursor CURSOR FOR
SELECT t2.Sigla, t1.CodiceCatastale, t1.Nome, t1.Soppresso
FROM [SQLDBARUBA1].[technorail].[dbo].[Comuni_ITA] t1
INNER JOIN [SQLDBARUBA1].[technorail].[dbo].[Province_ITA] t2 ON (t2.IDProvince = t1.IDProvince)

OPEN city_cursor
FETCH NEXT FROM city_cursor INTO @SiglaProvincia, @CityCode, @CityName, @CitySuppressed

WHILE @@FETCH_STATUS = 0
BEGIN

	-- With the code I now search for the id of the province in commsys
	SELECT
		@IDProvinceComm = p.ProvinceID
	FROM
		[dbo].[CUST_Provinces] p
	WHERE
		[Code] = @SiglaProvincia

	INSERT INTO [dbo].[CUST_Cities]
			([ProvinceID]
           ,[CountryID]
           ,[Code]
           ,[NameEnglish]
           ,[AlternateCode]
           ,[Suppressed])
		   VALUES(
			@IDProvinceComm,
			260,
			@CityCode,
			@CityName,
			NULL,
			@CitySuppressed)

	FETCH NEXT FROM city_cursor INTO @SiglaProvincia, @CityCode, @CityName, @CitySuppressed
END

CLOSE city_cursor
DEALLOCATE city_cursor

COMMIT
GO