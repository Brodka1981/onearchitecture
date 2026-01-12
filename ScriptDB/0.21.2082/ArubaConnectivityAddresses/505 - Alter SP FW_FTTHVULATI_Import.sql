USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FW_FTTHVULATI_Import')
    DROP PROCEDURE [dbo].[FW_FTTHVULATI_Import]
GO

CREATE PROCEDURE [dbo].[FW_FTTHVULATI_Import]
(
	@CSVFilePath VARCHAR(1000),
	@ImportLogId INT 
)
AS
BEGIN

	DECLARE @baseCoverageTableName VARCHAR(100) = 'FW_FTTHVULATI_CityAddressesNumbers'
	DECLARE @newCoverageTableName VARCHAR(100) = @baseCoverageTableName + '_' + CONVERT(VARCHAR, GETDATE(), 112) + REPLACE(CONVERT(VARCHAR, GETDATE(), 108), ':', '')


	-- table representing the coverage file in-DB
	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHSEAMLESS_ImportResult')
	BEGIN
		DROP TABLE FW_FTTHSEAMLESS_ImportResult
	END

	CREATE TABLE FW_FTTHSEAMLESS_ImportResult (
	    ID_RECORD BIGINT,
		ID_EGON_CIVICO BIGINT,
		PARTICELLA_TOPONOMASTICA NVARCHAR(30),
		NOME_VIA NVARCHAR(90),
		CIVICO_TOPONOMASTICO NVARCHAR(60),
		ID_EGON_VIA BIGINT,
		CAP_COMUNE VARCHAR(5),
		COMUNE NVARCHAR(60),
		PROVINCIA NVARCHAR(60),
		SIGLA_PROVINCIA VARCHAR(2),
		REGIONE NVARCHAR(60),
		STATO_VENDIBILITA NVARCHAR(20),
		STATO_TECNICO NVARCHAR(20),
		PREVISIONE_AMPLIAMENTO NVARCHAR(10),
		DELIBERA BIGINT
	)

	-- loading data in 1:1 form into the DB
	EXEC ('BULK INSERT FW_FTTHSEAMLESS_ImportResult FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'' )')


	-- computed columns for normalized data (only the portion of data that is important for us)
	ALTER TABLE FW_FTTHSEAMLESS_ImportResult
	ADD id_egon_civico_NORM AS TRY_CAST(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(id_egon_civico,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))) AS BIGINT),
		civico_top_egon_NORM AS CASE UPPER(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(CIVICO_TOPONOMASTICO,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))))
			WHEN 'NULL' THEN NULL
			ELSE LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(CIVICO_TOPONOMASTICO,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' ')))
		END,
		id_egon_via_NORM AS TRY_CAST(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(id_egon_via,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))) AS BIGINT),
		sigla_provincia_egon_NORM AS CASE UPPER(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(SIGLA_PROVINCIA,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))))
			WHEN 'NULL' THEN NULL
			ELSE LEFT(UPPER(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(SIGLA_PROVINCIA,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' ')))), 2)
		END,
		stato_vendibilita_gpon_NORM AS CASE UPPER(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(STATO_VENDIBILITA,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))))
			WHEN 'VENDIBILE' THEN 1
			WHEN 'NONVENDIBILE' THEN 0
			WHEN 'NON_VENDIBILE' THEN 0
			ELSE NULL
		END,
		delibera_NORM AS CASE TRY_CAST(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(delibera,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))) AS INT)
			WHEN 1 THEN 'VULA'
			WHEN 2 THEN 'GPON'
			ELSE NULL
		END


	IF NOT EXISTS (SELECT 1 FROM FW_FTTHSEAMLESS_ImportResult)
	BEGIN
		RAISERROR('No records loaded from the input file.', 16, 1)
		RETURN
	END


	DECLARE @importRemarks NVARCHAR(MAX) = ''

	-- check for all records that does not make sense for us in the general context
	IF EXISTS (SELECT 1 FROM FW_FTTHSEAMLESS_ImportResult WHERE delibera_NORM IS NULL OR stato_vendibilita_gpon_NORM IS NULL)
		SET @importRemarks = @importRemarks + 'Some SEAMLESS records contain invalid data and were ignored. '

	-- check for all records that does not make sense for us in the VULA context
	IF EXISTS (SELECT 1 FROM FW_FTTHSEAMLESS_ImportResult WHERE delibera_NORM = 'VULA' AND stato_vendibilita_gpon_NORM = 1 AND (id_egon_civico_NORM IS NULL OR sigla_provincia_egon_NORM IS NULL))
		SET @importRemarks = @importRemarks + 'Some VULA records contain invalid data and were ignored. '

	IF (LEN(@importRemarks) > 0)
		UPDATE ImportLogs SET Remarks = @importRemarks WHERE ImportLogId = @ImportLogId


	-- alias to ease operating on the new coverage table (only to be used in this SP!)
	IF EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = 'FW_FTTHVULATI_NewCoverageData')
		DROP SYNONYM FW_FTTHVULATI_NewCoverageData

	EXEC ('CREATE SYNONYM FW_FTTHVULATI_NewCoverageData FOR ' + @newCoverageTableName)

	-- new coverage table
	EXEC ('
		CREATE TABLE ' + @newCoverageTableName + ' (
			Id INT IDENTITY(1,1) NOT NULL,
			EgonNumberId BIGINT NOT NULL,
			EgonStreetId BIGINT NULL,
			ProvinceCode NVARCHAR(2) NOT NULL,
			CityName NVARCHAR(50) NULL,
			PlaceName NVARCHAR(50) NULL,
			StreetName NVARCHAR(200) NULL,
			HouseNumber NVARCHAR(50) NULL
			CONSTRAINT [PK_' + @newCoverageTableName +'] PRIMARY KEY CLUSTERED (
				[Id] ASC
			)
		)
	')
	EXEC ('
		CREATE NONCLUSTERED INDEX [IX_' + @newCoverageTableName + '_EgonStreetId] ON [' + @newCoverageTableName + '] (
			[EgonStreetId] ASC,
			[HouseNumber] ASC
		)
	')
	EXEC ('
		CREATE NONCLUSTERED INDEX [IX_' + @newCoverageTableName + '_EgonNumberId] ON [' + @newCoverageTableName + '] (
			[EgonNumberId] ASC
		)
	')

    DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')

	-- loading relevant data into the new coverage table
	INSERT INTO FW_FTTHVULATI_NewCoverageData (EgonNumberId, EgonStreetId, ProvinceCode, CityName, PlaceName, StreetName, HouseNumber)
	SELECT id_egon_civico_NORM, id_egon_via_NORM, sigla_provincia_egon_NORM, COMUNE, PARTICELLA_TOPONOMASTICA, NOME_VIA, CIVICO_TOPONOMASTICO
	FROM FW_FTTHSEAMLESS_ImportResult
    LEFT JOIN FlaggedAddresses FA_Street ON FA_Street.FlagId = @ExplicitlyExcludedFlagId AND FA_Street.EgonStreetId = id_egon_via_NORM
    LEFT JOIN FlaggedAddresses FA_Address ON FA_Address.FlagId = @ExplicitlyExcludedFlagId AND FA_Address.EgonAddressId = id_egon_civico_NORM
	WHERE delibera_NORM = 'VULA' AND stato_vendibilita_gpon_NORM = 1 AND id_egon_civico_NORM IS NOT NULL AND sigla_provincia_egon_NORM IS NOT NULL
        AND FA_Street.FlaggedAddressId IS NULL AND FA_Address.FlaggedAddressId IS NULL

	IF NOT EXISTS (SELECT 1 FROM FW_FTTHVULATI_NewCoverageData)
	BEGIN
		RAISERROR('No valid VULA coverage records to import.', 16, 1)
		RETURN
	END


	-- swap current coverage table
	IF EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = @baseCoverageTableName)
		EXEC ('DROP SYNONYM ' + @baseCoverageTableName)

	EXEC ('CREATE SYNONYM ' + @baseCoverageTableName + ' FOR ' + @newCoverageTableName)


	-- clean old coverage tables
	DECLARE oldCoverageTablesCursor CURSOR FOR
	SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME LIKE (@baseCoverageTableName + '[_]%') AND TABLE_NAME <> @newCoverageTableName

	DECLARE @oldCoverageTableName VARCHAR(100)

	OPEN oldCoverageTablesCursor 
	FETCH NEXT FROM oldCoverageTablesCursor INTO @oldCoverageTableName

	WHILE @@FETCH_STATUS = 0
	BEGIN
		EXEC ('DROP TABLE ' + @oldCoverageTableName)

		FETCH NEXT FROM oldCoverageTablesCursor INTO @oldCoverageTableName
	END

	CLOSE oldCoverageTablesCursor 
	DEALLOCATE oldCoverageTablesCursor

END
