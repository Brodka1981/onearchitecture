USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FW_FTTCVULA_Import')
    DROP PROCEDURE [dbo].[FW_FTTCVULA_Import]
GO

CREATE PROCEDURE [dbo].[FW_FTTCVULA_Import]
(
	@CSVFilePath VARCHAR(1000)
)
AS
BEGIN
	
	declare @suffix varchar(20) 

	select @suffix = convert(varchar, getdate(),112) + replace(convert(varchar, getdate(),108),':','')

	IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'IMPORT_TABLE_FASTWEB_FTTCVULA')
	BEGIN
		DROP table IMPORT_TABLE_FASTWEB_FTTCVULA
	END

	--Create table for import (row data)
	create table IMPORT_TABLE_FASTWEB_FTTCVULA (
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
	exec('BULK INSERT IMPORT_TABLE_FASTWEB_FTTCVULA FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'' )')

	UPDATE IMPORT_TABLE_FASTWEB_FTTCVULA 
	   SET ID_EGON_CIVICO = replace(replace(ID_EGON_CIVICO,CHAR(10),''),CHAR(13),''),
	       ID_EGON_VIA = replace(replace(ID_EGON_VIA,CHAR(10),''),CHAR(13),'')
    
	--add UploadBW, DownloadBW columns
	ALTER TABLE IMPORT_TABLE_FASTWEB_FTTCVULA
	 ADD DownloadBW nvarchar(50), UploadBW nvarchar(50)

	-- Delete where state sellability is not valid
	DELETE IMPORT_TABLE_FASTWEB_FTTCVULA where STATO_VENDIBILITA != 'VENDIBILE'
    
    DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTCVULA WHERE ID_EGON_VIA IN (SELECT EgonStreetId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonStreetId IS NOT NULL)
    DELETE FROM IMPORT_TABLE_FASTWEB_FTTCVULA WHERE ID_EGON_CIVICO IN (SELECT EgonAddressId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonAddressId IS NOT NULL)

	declare @nRecIns int = 0
	select @nRecIns = count(*) from IMPORT_TABLE_FASTWEB_FTTCVULA  

	if @nRecIns>0 
	begin

		--Create new table FW_FTTCVULA_CityAddressesNumbers
		exec ('create table FW_FTTCVULA_CityAddressesNumbers_' + @suffix + 
				'(  Id int IDENTITY(1,1),  
					EGONAddressId bigint,
					EGONAddressNumberId bigint, 
					AddressProvince nvarchar(10),
					AddressCityName nvarchar(60),
					AddressPlaceName nvarchar(60),
					AddressName nvarchar(80),
					AddressNumber nvarchar(50),
					Type varchar(50),
					UploadBW varchar(50),
					DownloadBW varchar(50)
					CONSTRAINT [PK_FW_FTTCVULA_CityAddressesNumbers_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]')
		   

		exec ('CREATE NONCLUSTERED INDEX [FW_FTTCVULA_CityAddressesNumbers_' + @suffix + '_IDX] ON [dbo].[FW_FTTCVULA_CityAddressesNumbers_' + @suffix + ']
				(
					[EGONAddressNumberId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				')

		--Populate table FW_FTTCVULA_CityAddressesNumbers_
		exec ('insert into FW_FTTCVULA_CityAddressesNumbers_' + @suffix + '(EGONAddressId, EGONAddressNumberId, AddressProvince, AddressCityName, AddressPlaceName, AddressName, AddressNumber, Type, UploadBW, DownloadBW) SELECT ID_EGON_VIA, ID_EGON_CIVICO, SIGLA_PROVINCIA, COMUNE, PARTICELLA_TOPONOMASTICA, NOME_VIA, CIVICO_TOPONOMASTICO, TIPO, VELOCITA_UP, VELOCITA_DOWN from IMPORT_TABLE_FASTWEB_FTTCVULA')

		-- Drop if exist synonym FW_FTTCVULA_CityAddressesNumbers
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FW_FTTCVULA_CityAddressesNumbers')
			exec('DROP SYNONYM FW_FTTCVULA_CityAddressesNumbers')

		-- Create a simple synonym FW_FTTCVULA_CityAddressesNumbers
		exec ('CREATE SYNONYM FW_FTTCVULA_CityAddressesNumbers FOR FW_FTTCVULA_CityAddressesNumbers_' + @suffix) 

		--Drop table Import Data
		drop table IMPORT_TABLE_FASTWEB_FTTCVULA

		--Drop old tables FW_FTTCVULA_CityAddressesNumbers
		DECLARE @FW_FTTCVULA_CityAddressesNumbersCursor CURSOR;
		DECLARE @TableNameFW_FTTCVULA_CityAddressesNumbers varchar(500);
		BEGIN
			SET @FW_FTTCVULA_CityAddressesNumbersCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FW_FTTCVULA_CityAddressesNumbers[_]%' and TABLE_NAME <> ('FW_FTTCVULA_CityAddressesNumbers_' + @suffix)

			OPEN @FW_FTTCVULA_CityAddressesNumbersCursor 
			FETCH NEXT FROM @FW_FTTCVULA_CityAddressesNumbersCursor 
			INTO @TableNameFW_FTTCVULA_CityAddressesNumbers

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFW_FTTCVULA_CityAddressesNumbers)

			  FETCH NEXT FROM @FW_FTTCVULA_CityAddressesNumbersCursor 
			  INTO @TableNameFW_FTTCVULA_CityAddressesNumbers 
			END; 

			CLOSE @FW_FTTCVULA_CityAddressesNumbersCursor ;
			DEALLOCATE @FW_FTTCVULA_CityAddressesNumbersCursor;
		END;
	end
	else
	begin
		drop table IMPORT_TABLE_FASTWEB_FTTCVULA
	end

END