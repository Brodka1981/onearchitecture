USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberImport')
    DROP PROCEDURE [dbo].[FiberImport]
GO

CREATE PROCEDURE [dbo].[FiberImport]
(
	@CSVFilePath varchar(1000),
	@AreaId int
)
AS
BEGIN
	
	declare @suffix varchar(20) 
	declare @AreaIdString varchar(10) = CAST(@AreaId as varchar(10))

	select @suffix = @AreaIdString + '_' + convert(varchar, getdate(),112) + replace(convert(varchar, getdate(),108),':','')
	 --convert(varchar(10), GETDATE(), 112)

	IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'IMPORT_TABLE_FIBER')
	BEGIN
		DROP table IMPORT_TABLE_FIBER
	END

	--Create table for import (row data)
	create table IMPORT_TABLE_FIBER (	
		#ID_SCALA nvarchar(max), 
		REGIONE varchar(100), 
		PROVINCIA varchar(100), 
		COMUNE int, 
		FRAZIONE varchar(100), 
		PARTICELLA_TOP varchar(50), 
		INDIRIZZO varchar(200), 
		CIVICO varchar(50), 
		SCALA_PALAZZINA varchar(50), 
		CODICE_VIA bigint, 
		ID_BUILDING varchar(200), 
		COORDINATE_BUILDING varchar(200), 
		POP varchar(50), 
		TOTALE_UI varchar(50), 
		STATO_BUILDING varchar(50), 
		STATO_SCALA_PALAZZINA varchar(50), 
		DATA_RFC_INDICATIVA varchar(50), 
		DATA_RFC_EFFETTIVA varchar(50), 
		DATA_RFA_INDICATIVA varchar(50), 
		DATA_RFA_EFFETTIVA varchar(50), 
		DATA_ULTIMA_MODIFICA_RECORD varchar(50), 
		DATA_ULTIMA_VARIAZIONE_STATO_BUILDING varchar(50), 
		DATA_ULTIMA_VARIAZIONE_STATO_SCALA_PALAZZINA varchar(50), 
		ID_EGON_CIVICO varchar(50), 
		ID_EGON_STRADA varchar(50)
	)

	

	--Insert row data from file
	exec('BULK INSERT IMPORT_TABLE_FIBER FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, FIELDTERMINATOR = ''|'', ROWTERMINATOR = ''0x0a'' )')

	UPDATE IMPORT_TABLE_FIBER 
	   SET ID_EGON_CIVICO = replace(replace(ID_EGON_CIVICO,CHAR(10),''),CHAR(13),''),
	       ID_EGON_STRADA = replace(replace(ID_EGON_STRADA,CHAR(10),''),CHAR(13),'')

    -- SWALSD-686 TQ E7 importo tutto 
	DELETE IMPORT_TABLE_FIBER where (ISNUMERIC(ID_EGON_CIVICO) <> 1 AND ID_EGON_CIVICO IS NOT NULL) or ISNUMERIC(ID_EGON_STRADA) <> 1
    
    DECLARE @ExplicitlyExcludedFlagId INT = (SELECT FlagId FROM FlaggedAddressesFlags WHERE Code = 'ExplicitlyExcluded')
    DELETE FROM IMPORT_TABLE_FIBER WHERE ID_EGON_STRADA IN (SELECT EgonStreetId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonStreetId IS NOT NULL)
    DELETE FROM IMPORT_TABLE_FIBER WHERE ID_EGON_CIVICO IN (SELECT EgonAddressId FROM FlaggedAddresses WHERE FlagId = @ExplicitlyExcludedFlagId AND EgonAddressId IS NOT NULL)

	UPDATE IMPORT_TABLE_FIBER SET ID_EGON_CIVICO = NULL WHERE RTRIM(LTRIM(ID_EGON_CIVICO)) = '0'

	declare @nRecIns int = 0
	select @nRecIns = count(*) from IMPORT_TABLE_FIBER  

	if @nRecIns>0 
	begin

		--Create new table FiberCityAddresses
		exec ('create table FiberCityAddresses_' + @suffix + 
				'(  Id int IDENTITY(1,1),  
					IstatCityId int, 
					EGONAddressId bigint, 
					AddressPlaceName varchar(50), 
					AddressName varchar(200), 
					CONSTRAINT [PK_FiberCityAddresses_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				 ) ON [PRIMARY]')

		exec ('CREATE NONCLUSTERED INDEX [FiberCityAddresses_' + @suffix + '_IDX] ON [dbo].[FiberCityAddresses_' + @suffix + ']
				(
					[IstatCityId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				')

		--Populate table FiberCityAddresses
		exec ('insert into FiberCityAddresses_' + @suffix + '(IstatCityId, EGONAddressId, AddressPlaceName, AddressName) select COMUNE,ID_EGON_STRADA,max(PARTICELLA_TOP), max(INDIRIZZO) from IMPORT_TABLE_FIBER group by COMUNE,ID_EGON_STRADA')

		--Create new table FiberCityAddressNumbers
		exec ('create table FiberCityAddressNumbers_' + @suffix + 
				'( Id int IDENTITY(1,1), 
					EGONAddressId bigint, 
					EGONAddressNumberId bigint, 
					AddressNumber varchar(50), 
					BuildingId varchar(200), 
					BuildingStateId int NULL,
					POP varchar(50),
					AreaId int,
					CONSTRAINT [PK_FiberCityAddressNumbers_' + @suffix +'] PRIMARY KEY CLUSTERED 
					(
						[Id] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]')
		   

		exec ('CREATE NONCLUSTERED INDEX [FiberCityAddressNumbers_' + @suffix + '_IDX] ON [dbo].[FiberCityAddressNumbers_' + @suffix + ']
				(
					[EGONAddressId] ASC
				)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
				')

		--Populate table FiberCityAddressNumbers
		exec ('insert into FiberCityAddressNumbers_' + @suffix + '(EGONAddressId, EGONAddressNumberId, AddressNumber, BuildingId, POP, BuildingStateId, AreaId) select ID_EGON_STRADA, ID_EGON_CIVICO, CIVICO,ID_BUILDING, POP, STATO_BUILDING,'+@AreaIdString+' from IMPORT_TABLE_FIBER')

		-- Drop if exist synonym FiberCityAddresses
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FiberCityAddresses_'+ @AreaIdString)
			exec('DROP SYNONYM FiberCityAddresses_'+ @AreaIdString)

		-- Create a simple synonym FiberCityAddresses
		exec ('CREATE SYNONYM FiberCityAddresses_'+ @AreaIdString +' FOR FiberCityAddresses_' + @suffix) 

		-- Drop if exist synonym FiberCityAddresses
		IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FiberCityAddressNumbers_'+ @AreaIdString)
			exec('DROP SYNONYM FiberCityAddressNumbers_'+ @AreaIdString)

		-- Create a simple synonym FiberCityAddresses
		exec ('CREATE SYNONYM FiberCityAddressNumbers_'+ @AreaIdString +' FOR FiberCityAddressNumbers_' + @suffix) 

		--Drop table Import Data
		drop table IMPORT_TABLE_FIBER

		--Drop old tables FiberCityAddresses
		DECLARE @FiberCityAddressesCursor CURSOR;
		DECLARE @TableNameFiberCityAddresses varchar(500);
		BEGIN
			SET @FiberCityAddressesCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddresses[_]'+ @AreaIdString +'[_]%' and TABLE_NAME <> ('FiberCityAddresses_' + @suffix)

			OPEN @FiberCityAddressesCursor 
			FETCH NEXT FROM @FiberCityAddressesCursor 
			INTO @TableNameFiberCityAddresses

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFiberCityAddresses)

			  FETCH NEXT FROM @FiberCityAddressesCursor 
			  INTO @TableNameFiberCityAddresses 
			END; 

			CLOSE @FiberCityAddressesCursor ;
			DEALLOCATE @FiberCityAddressesCursor;
		END;

		--Drop old tables FiberCityAddressNumbers
		DECLARE @FiberCityAddressNumbersCursor CURSOR;
		DECLARE @TableNameFiberCityAddressNumbers varchar(500);
		BEGIN
			SET @FiberCityAddressNumbersCursor = CURSOR FOR
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddressNumbers[_]'+ @AreaIdString +'[_]%' and TABLE_NAME <> ('FiberCityAddressNumbers_' + @suffix)

			OPEN @FiberCityAddressNumbersCursor 
			FETCH NEXT FROM @FiberCityAddressNumbersCursor 
			INTO @TableNameFiberCityAddressNumbers

			WHILE @@FETCH_STATUS = 0
			BEGIN
		  
			  exec('Drop table ' + @TableNameFiberCityAddressNumbers)

			  FETCH NEXT FROM @FiberCityAddressNumbersCursor 
			  INTO @TableNameFiberCityAddressNumbers 
			END; 

			CLOSE @FiberCityAddressNumbersCursor ;
			DEALLOCATE @FiberCityAddressNumbersCursor;
		END;
	end
	else
	begin
		drop table IMPORT_TABLE_FIBER
	end

END