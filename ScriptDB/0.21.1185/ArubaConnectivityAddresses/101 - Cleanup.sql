USE [ArubaConnectivityAddresses]
GO

IF EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = 'FW_FTTHVULATI_CityAddresses')
BEGIN
    DROP SYNONYM FW_FTTHVULATI_CityAddresses
END

-- DROP tables FW_FTTHVULATI_CityAddresses[_]%

DECLARE @cityAddressesTableName VARCHAR(100)

DECLARE cityAddressesTableNamesCursor CURSOR FOR
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE N'FW_FTTHVULATI_CityAddresses[_]%'

OPEN cityAddressesTableNamesCursor
FETCH NEXT FROM cityAddressesTableNamesCursor INTO @cityAddressesTableName

WHILE @@FETCH_STATUS = 0
BEGIN

    EXEC('DROP TABLE ' + @cityAddressesTableName)

    FETCH NEXT FROM cityAddressesTableNamesCursor INTO @cityAddressesTableName 

END

CLOSE cityAddressesTableNamesCursor
DEALLOCATE cityAddressesTableNamesCursor


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHSEAMLESS_ImportResult') -- this means that new import was not performed yet = we can clear all the tables
BEGIN

    IF EXISTS (SELECT 1 FROM sys.synonyms WHERE [name] = 'FW_FTTHVULATI_CityAddressesNumbers')
    BEGIN
        DROP SYNONYM FW_FTTHVULATI_CityAddressesNumbers
    END

    -- DROP tables FW_FTTHVULATI_CityAddressesNumbers[_]%
    DECLARE @cityAddressNumbersTableName VARCHAR(100)

    DECLARE cityAddressNumbersTableNamesCursor CURSOR FOR
    SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE N'FW_FTTHVULATI_CityAddressesNumbers[_]%'

    OPEN cityAddressNumbersTableNamesCursor
    FETCH NEXT FROM cityAddressNumbersTableNamesCursor INTO @cityAddressNumbersTableName

    WHILE @@FETCH_STATUS = 0
    BEGIN

        EXEC('DROP TABLE ' + @cityAddressNumbersTableName)

        FETCH NEXT FROM cityAddressNumbersTableNamesCursor INTO @cityAddressNumbersTableName

    END

    CLOSE cityAddressNumbersTableNamesCursor
    DEALLOCATE cityAddressNumbersTableNamesCursor


    CREATE TABLE FW_FTTHVULATI_CityAddressesNumbers_INITIAL(
        Id INT IDENTITY(1,1) NOT NULL,
        EgonNumberId BIGINT NOT NULL,
        EgonStreetId BIGINT NULL,
        ProvinceCode NVARCHAR(2) NOT NULL,
        CityName NVARCHAR(50) NULL,
        PlaceName NVARCHAR(50) NULL,
        StreetName NVARCHAR(200) NULL,
        HouseNumber NVARCHAR(50) NULL
    CONSTRAINT [PK_FW_FTTHVULATI_CityAddressesNumbers_INITIAL] PRIMARY KEY CLUSTERED (Id ASC))

    CREATE SYNONYM FW_FTTHVULATI_CityAddressesNumbers FOR FW_FTTHVULATI_CityAddressesNumbers_INITIAL

END


IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHSEAMLESS_ImportResult') AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FW_FTTHSEAMLESS_ImportResult') AND [name] = 'delibera_NORM')
BEGIN
    -- if there was some problem with BULK INSERT then the _NORM columns could be not added which can result in an error being raised when trying to insert the import procedure, so we need to create a fake table

    DROP TABLE FW_FTTHSEAMLESS_ImportResult

	CREATE TABLE FW_FTTHSEAMLESS_ImportResult (
	    id_record VARCHAR(50),
		id_egon_civico VARCHAR(50),
		particella_top_egon NVARCHAR(50),
		nome_via_egon NVARCHAR(200),
		civico_top_egon NVARCHAR(50),
		id_egon_via VARCHAR(50),
		cap_comune VARCHAR(50),
		comune_egon NVARCHAR(50),
		provincia_egon NVARCHAR(50),
		sigla_provincia_egon VARCHAR(50),
		regione NVARCHAR(50),
		stato_vendibilita_gpon NVARCHAR(50),
		stato_tecnico_gpon NVARCHAR(50),
		previsione_ampliamento_gpon NVARCHAR(50),
		delibera VARCHAR(10),

		id_egon_civico_NORM VARCHAR(50),
		civico_top_egon_NORM NVARCHAR(50),
		id_egon_via_NORM VARCHAR(50),
		sigla_provincia_egon_NORM VARCHAR(50),
		stato_vendibilita_gpon_NORM NVARCHAR(50),
		delibera_NORM VARCHAR(10)
	)
END
