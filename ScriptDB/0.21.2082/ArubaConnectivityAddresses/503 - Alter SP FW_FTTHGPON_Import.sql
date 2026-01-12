USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FW_FTTHGPON_Import')
    DROP PROCEDURE [dbo].[FW_FTTHGPON_Import]
GO

CREATE PROCEDURE [dbo].[FW_FTTHGPON_Import]
(
	@CSVFilePath VARCHAR(1000)
)
AS
BEGIN
	
	declare @suffix varchar(20) 

	select @suffix = convert(varchar, getdate(),112) + replace(convert(varchar, getdate(),108),':','')

	IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'IMPORT_TABLE_FASTWEB_FTTHGPON')
	BEGIN
		DROP table IMPORT_TABLE_FASTWEB_FTTHGPON
	END

	--Create table for import (row data)
	create table IMPORT_TABLE_FASTWEB_FTTHGPON (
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
		STATO_VENDIBILITA NVARCHAR(60),
		STATO_TECNICO NVARCHAR(20),
		PREVISIONE_AMPLIAMENTO NVARCHAR(10),
		DELIBERA NVARCHAR(12)
    )
	

	--Insert row data from file
	exec('BULK INSERT IMPORT_TABLE_FASTWEB_FTTHGPON FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'' )')

	UPDATE IMPORT_TABLE_FASTWEB_FTTHGPON 
	   SET Id_egon_civico = replace(replace(Id_egon_civico,CHAR(10),''),CHAR(13),''),
	       Id_egon_via = replace(replace(ID_EGON_VIA,CHAR(10),''),CHAR(13),'')

	-- Delete where state sellability is not valid
	DELETE IMPORT_TABLE_FASTWEB_FTTHGPON where STATO_VENDIBILITA != 'VENDIBILE'
    
    DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTHGPON WHERE ID_EGON_VIA IN (SELECT EgonStreetId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonStreetId IS NOT NULL)
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTHGPON WHERE ID_EGON_CIVICO IN (SELECT EgonAddressId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonAddressId IS NOT NULL)

	declare @nRecIns int = 0
	select @nRecIns = count(*) from IMPORT_TABLE_FASTWEB_FTTHGPON  

	if @nRecIns>0 
	begin

		--Create new table FW_FTTHGPON_CityAddresses
		exec ('create table FW_FTTHGPON_CityAddresses_' + @suffix + 
				'(  Id int IDENTITY(1,1),  
					EGONAddressId bigint,
					AddressProvince nvarchar(2),
					AddressCityName nvarchar(50),
					AddressPlaceName nvarchar(50), 
					AddressName nvarchar(200), 
					CONSTRAINT [PK_FW_FTTHGPON_CityAddresses_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				 ) ON [PRIMARY]')

		--Populate table FW_FTTHGPON_CityAddresses
		exec ('insert into FW_FTTHGPON_CityAddresses_' + @suffix + '(EGONAddressId, AddressProvince, AddressCityName, AddressPlaceName, AddressName) SELECT ID_EGON_VIA, max(SIGLA_PROVINCIA), max(COMUNE), max(PARTICELLA_TOPONOMASTICA), max(NOME_VIA) from IMPORT_TABLE_FASTWEB_FTTHGPON group by ID_EGON_VIA')

		--Create new table FW_FTTHGPON_CityAddressesNumbers
		exec ('create table FW_FTTHGPON_CityAddressesNumbers_' + @suffix + 
				'( Id int IDENTITY(1,1), 
					EGONAddressId bigint, 
					EGONAddressNumberId bigint, 
					AddressNumber varchar(50)
					CONSTRAINT [PK_FW_FTTHGPON_CityAddressesNumbers_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]')
		   

		exec ('CREATE NONCLUSTERED INDEX [FW_FTTHGPON_CityAddressesNumbers_' + @suffix + '_IDX] ON [dbo].[FW_FTTHGPON_CityAddressesNumbers_' + @suffix + ']
				(
					[EGONAddressId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				')

		--Populate table FW_FTTHGPON_CityAddressesNumbers_
		exec ('insert into FW_FTTHGPON_CityAddressesNumbers_' + @suffix + '(EGONAddressId, EGONAddressNumberId, AddressNumber) SELECT ID_EGON_VIA, ID_EGON_CIVICO, CIVICO_TOPONOMASTICO from IMPORT_TABLE_FASTWEB_FTTHGPON')

		-- Drop if exist synonym FW_FTTHGPON_CityAddresses
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FW_FTTHGPON_CityAddresses')
			exec('DROP SYNONYM FW_FTTHGPON_CityAddresses')

		-- Create a simple synonym FW_FTTHGPON_CityAddresses
		exec ('CREATE SYNONYM FW_FTTHGPON_CityAddresses FOR FW_FTTHGPON_CityAddresses_' + @suffix) 

		-- Drop if exist synonym FW_FTTHGPON_CityAddressesNumbers
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FW_FTTHGPON_CityAddressesNumbers')
			exec('DROP SYNONYM FW_FTTHGPON_CityAddressesNumbers')

		-- Create a simple synonym FW_FTTHGPON_CityAddressesNumbers
		exec ('CREATE SYNONYM FW_FTTHGPON_CityAddressesNumbers FOR FW_FTTHGPON_CityAddressesNumbers_' + @suffix) 

		--Drop table Import Data
		drop table IMPORT_TABLE_FASTWEB_FTTHGPON

		--Drop old tables FW_FTTHGPON_CityAddresses
		DECLARE @FW_FTTHGPON_CityAddressesCursor CURSOR;
		DECLARE @TableNameFW_FTTHGPON_CityAddresses varchar(500);
		BEGIN
			SET @FW_FTTHGPON_CityAddressesCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FW_FTTHGPON_CityAddresses[_]%' and TABLE_NAME <> ('FW_FTTHGPON_CityAddresses_' + @suffix)

			OPEN @FW_FTTHGPON_CityAddressesCursor 
			FETCH NEXT FROM @FW_FTTHGPON_CityAddressesCursor 
			INTO @TableNameFW_FTTHGPON_CityAddresses

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFW_FTTHGPON_CityAddresses)

			  FETCH NEXT FROM @FW_FTTHGPON_CityAddressesCursor
			  INTO @TableNameFW_FTTHGPON_CityAddresses 
			END; 

			CLOSE @FW_FTTHGPON_CityAddressesCursor;
			DEALLOCATE @FW_FTTHGPON_CityAddressesCursor;
		END;

		--Drop old tables FW_FTTHGPON_CityAddressesNumbers
		DECLARE @FW_FTTHGPON_CityAddressesNumbersCursor CURSOR;
		DECLARE @TableNameFW_FTTHGPON_CityAddressesNumbers varchar(500);
		BEGIN
			SET @FW_FTTHGPON_CityAddressesNumbersCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FW_FTTHGPON_CityAddressesNumbers[_]%' and TABLE_NAME <> ('FW_FTTHGPON_CityAddressesNumbers_' + @suffix)

			OPEN @FW_FTTHGPON_CityAddressesNumbersCursor 
			FETCH NEXT FROM @FW_FTTHGPON_CityAddressesNumbersCursor 
			INTO @TableNameFW_FTTHGPON_CityAddressesNumbers

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFW_FTTHGPON_CityAddressesNumbers)

			  FETCH NEXT FROM @FW_FTTHGPON_CityAddressesNumbersCursor 
			  INTO @TableNameFW_FTTHGPON_CityAddressesNumbers 
			END; 

			CLOSE @FW_FTTHGPON_CityAddressesNumbersCursor ;
			DEALLOCATE @FW_FTTHGPON_CityAddressesNumbersCursor;
		END;
	end
	else
	begin
		drop table IMPORT_TABLE_FASTWEB_FTTHGPON
	end

END