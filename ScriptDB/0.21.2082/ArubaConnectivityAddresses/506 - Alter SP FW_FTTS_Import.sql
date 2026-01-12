USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FW_FTTS_Import')
    DROP PROCEDURE [dbo].[FW_FTTS_Import]
GO

CREATE PROCEDURE [dbo].[FW_FTTS_Import]
(
	@CSVFilePath VARCHAR(1000)
)
AS
BEGIN
	
	declare @suffix varchar(20) 

	select @suffix = convert(varchar, getdate(),112) + replace(convert(varchar, getdate(),108),':','')

	IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'IMPORT_TABLE_FASTWEB_FTTS')
	BEGIN
		DROP table IMPORT_TABLE_FASTWEB_FTTS
	END

	--Create table for import (row data)
	create table IMPORT_TABLE_FASTWEB_FTTS (
	    ID_RECORD nvarchar(60),
		ID_EGON_CIVICO nvarchar(30),
		PARTICELLA_TOPONOMASTICA nvarchar(60),
		NOME_VIA nvarchar(80),
		CIVICO_TOPONOMASTICO nvarchar(60),
		ID_EGON_VIA nvarchar(30),
		CAP_COMUNE	nvarchar(5),
		COMUNE	nvarchar(60),
		PROVINCIA	nvarchar(60),
		SIGLA_PROVINCIA	nvarchar(10),
		REGIONE	nvarchar(60),
		STATO_VENDIBILITA	nvarchar(20),
		STATO_TECNICO	nvarchar(20),
		PREVISIONE_AMPLIAMENTO	nvarchar(10),
		TIPO	nvarchar(20),
		DISTANZA_CABINET	nvarchar(20),
		VELOCITA_DOWN	nvarchar(20),
		VELOCITA_UP	nvarchar(20)
    )
	

	--Insert row data from file
	exec('BULK INSERT IMPORT_TABLE_FASTWEB_FTTS FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'' )')

	UPDATE IMPORT_TABLE_FASTWEB_FTTS 
	   SET ID_EGON_CIVICO = replace(replace(ID_EGON_CIVICO,CHAR(10),''),CHAR(13),''),
	       ID_EGON_VIA = replace(replace(ID_EGON_VIA,CHAR(10),''),CHAR(13),'')
    
	--add UploadBW, DownloadBW columns
	ALTER TABLE IMPORT_TABLE_FASTWEB_FTTS
	 ADD DownloadBW nvarchar(50), UploadBW nvarchar(50)

	-- Delete where state sellability is not valid
	DELETE IMPORT_TABLE_FASTWEB_FTTS where STATO_VENDIBILITA != 'VENDIBILE'
    
    DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTS WHERE ID_EGON_VIA IN (SELECT EgonStreetId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonStreetId IS NOT NULL)
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTS WHERE ID_EGON_CIVICO IN (SELECT EgonAddressId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonAddressId IS NOT NULL)

	declare @nRecIns int = 0
	select @nRecIns = count(*) from IMPORT_TABLE_FASTWEB_FTTS  

	if @nRecIns>0 
	begin

		--Create new table FW_FTTS_CityAddresses
		exec ('create table FW_FTTS_CityAddresses_' + @suffix + 
				'(  Id int IDENTITY(1,1),  
					EGONAddressId bigint,
					AddressProvince nvarchar(10),
					AddressCityName nvarchar(60),
					AddressPlaceName nvarchar(60),
					AddressName nvarchar(80),
					CONSTRAINT [PK_FW_FTTS_CityAddresses_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				 ) ON [PRIMARY]')

		--Populate table FW_FTTS_CityAddresses
		exec ('insert into FW_FTTS_CityAddresses_' + @suffix + '(EGONAddressId, AddressProvince, AddressCityName, AddressPlaceName, AddressName) SELECT ID_EGON_VIA, max(SIGLA_PROVINCIA), max(COMUNE), max(PARTICELLA_TOPONOMASTICA), max(NOME_VIA) from IMPORT_TABLE_FASTWEB_FTTS group by ID_EGON_VIA')

		--Create new table FW_FTTS_CityAddressesNumbers
		exec ('create table FW_FTTS_CityAddressesNumbers_' + @suffix + 
				'( Id int IDENTITY(1,1), 
					EGONAddressId bigint, 
					EGONAddressNumberId bigint,
					AddressNumber varchar(60),
					Type varchar(50),
					UploadBW varchar(50),
					DownloadBW varchar(50)
					CONSTRAINT [PK_FW_FTTS_CityAddressesNumbers_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]')
		   

		exec ('CREATE NONCLUSTERED INDEX [FW_FTTS_CityAddressesNumbers_' + @suffix + '_IDX] ON [dbo].[FW_FTTS_CityAddressesNumbers_' + @suffix + ']
				(
					[EGONAddressId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				')

		--Populate table FW_FTTS_CityAddressesNumbers_
		exec ('insert into FW_FTTS_CityAddressesNumbers_' + @suffix + '(EGONAddressId, EGONAddressNumberId, AddressNumber, Type, UploadBW, DownloadBW) SELECT ID_EGON_VIA, ID_EGON_CIVICO, CIVICO_TOPONOMASTICO, TIPO, VELOCITA_UP, VELOCITA_DOWN from IMPORT_TABLE_FASTWEB_FTTS')


		-- Drop if exist synonym FW_FTTS_CityAddresses
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FW_FTTS_CityAddresses')
			exec('DROP SYNONYM FW_FTTS_CityAddresses')

		-- Create a simple synonym FW_FTTS_CityAddresses
		exec ('CREATE SYNONYM FW_FTTS_CityAddresses FOR FW_FTTS_CityAddresses_' + @suffix) 

		-- Drop if exist synonym FW_FTTS_CityAddressesNumbers
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FW_FTTS_CityAddressesNumbers')
			exec('DROP SYNONYM FW_FTTS_CityAddressesNumbers')

		-- Create a simple synonym FW_FTTS_CityAddressesNumbers
		exec ('CREATE SYNONYM FW_FTTS_CityAddressesNumbers FOR FW_FTTS_CityAddressesNumbers_' + @suffix) 

		--Drop table Import Data
		drop table IMPORT_TABLE_FASTWEB_FTTS

		--Drop old tables FW_FTTS_CityAddresses
		DECLARE @FW_FTTS_CityAddressesCursor CURSOR;
		DECLARE @TableNameFW_FTTS_CityAddresses varchar(500);
		BEGIN
			SET @FW_FTTS_CityAddressesCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FW_FTTS_CityAddresses[_]%' and TABLE_NAME <> ('FW_FTTS_CityAddresses_' + @suffix)

			OPEN @FW_FTTS_CityAddressesCursor 
			FETCH NEXT FROM @FW_FTTS_CityAddressesCursor 
			INTO @TableNameFW_FTTS_CityAddresses

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFW_FTTS_CityAddresses)

			  FETCH NEXT FROM @FW_FTTS_CityAddressesCursor
			  INTO @TableNameFW_FTTS_CityAddresses 
			END; 

			CLOSE @FW_FTTS_CityAddressesCursor;
			DEALLOCATE @FW_FTTS_CityAddressesCursor;
		END;

		--Drop old tables FW_FTTS_CityAddressesNumbers
		DECLARE @FW_FTTS_CityAddressesNumbersCursor CURSOR;
		DECLARE @TableNameFW_FTTS_CityAddressesNumbers varchar(500);
		BEGIN
			SET @FW_FTTS_CityAddressesNumbersCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FW_FTTS_CityAddressesNumbers[_]%' and TABLE_NAME <> ('FW_FTTS_CityAddressesNumbers_' + @suffix)

			OPEN @FW_FTTS_CityAddressesNumbersCursor 
			FETCH NEXT FROM @FW_FTTS_CityAddressesNumbersCursor 
			INTO @TableNameFW_FTTS_CityAddressesNumbers

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFW_FTTS_CityAddressesNumbers)

			  FETCH NEXT FROM @FW_FTTS_CityAddressesNumbersCursor 
			  INTO @TableNameFW_FTTS_CityAddressesNumbers 
			END; 

			CLOSE @FW_FTTS_CityAddressesNumbersCursor ;
			DEALLOCATE @FW_FTTS_CityAddressesNumbersCursor;
		END;
	end
	else
	begin
		drop table IMPORT_TABLE_FASTWEB_FTTS
	end

END