USE ArubaConfig
GO

SET QUOTED_IDENTIFIER ON
SET ANSI_NULLS ON

-- SSODestinationServices & SSODestinationParameters modifications
IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE name = N'CloudCompanyID' AND Object_ID = Object_ID(N'SSODestinationParameters'))
BEGIN
	BEGIN TRANSACTION
	ALTER TABLE dbo.SSODestinationParameters ADD
		CloudCompanyID int NULL
	ALTER TABLE dbo.SSODestinationParameters ADD CONSTRAINT
		DF_SSODestinationParameters_CloudCompanyID DEFAULT NULL FOR CloudCompanyID
	COMMIT
END

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE name = N'CloudCompanyID' AND Object_ID = Object_ID(N'SSODestinationServices'))
BEGIN
	BEGIN TRANSACTION
	ALTER TABLE dbo.SSODestinationServices ADD
		CloudCompanyID int NULL
	ALTER TABLE dbo.SSODestinationServices ADD CONSTRAINT
		DF_SSODestinationServices_CloudCompanyID DEFAULT NULL FOR CloudCompanyID
	COMMIT
END

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_SSODestinationServices' AND object_id = OBJECT_ID('SSODestinationServices'))
BEGIN
	DROP INDEX IX_SSODestinationServices ON [dbo].[SSODestinationServices]
END
GO

CREATE UNIQUE INDEX IX_SSODestinationServices ON [dbo].[SSODestinationServices] (ServiceName ASC, CompanyID ASC, BrandID ASC, CloudCompanyID DESC);  

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddOrUpdate_SSODestinationServices')
    DROP PROCEDURE [dbo].[AddOrUpdate_SSODestinationServices]
GO

-- AddOrUpdate_SSODestinationServices alter
CREATE PROCEDURE [dbo].[AddOrUpdate_SSODestinationServices] (
	@ServiceName varchar(255),
	@CompanyID int,
	@CompanyCode varchar(50),
	@BrandID varchar(50),
	@BrandCode varchar(50),
	@DestinationHttpMethod varchar(255),
	@DestinationUrl varchar(255),
	@RequiredBrandCodes varchar(255),
	@RequiredSubjectTypes varchar(255),
	@RequiredRoles varchar(255),
	@CloudCompanyID int = null ) as
BEGIN
	if not exists(select 1 from SSODestinationServices
			where ServiceName = @ServiceName
			and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
			and isnull(BrandID, -1) = isnull(@BrandID, -1)
			and isnull(CloudCompanyID, -1) = isnull(@CloudCompanyID, -1) ) begin
		
		insert into SSODestinationServices (ServiceName, CompanyID, CompanyCode, BrandID, BrandCode, DestinationHttpMethod, DestinationUrl, RequiredBrandCodes, RequiredSubjectTypes, RequiredRoles, CloudCompanyID)
		values (@ServiceName, @CompanyID, @CompanyCode, @BrandID, @BrandCode, @DestinationHttpMethod, @DestinationUrl, @RequiredBrandCodes, @RequiredSubjectTypes, @RequiredRoles, @CloudCompanyID)
		
	end
	else begin
		update SSODestinationServices set
			CompanyCode = @CompanyCode,
			BrandCode = @BrandCode,
			DestinationHttpMethod = @DestinationHttpMethod,
			DestinationUrl = @DestinationUrl,
			RequiredBrandCodes = @RequiredBrandCodes,
			RequiredSubjectTypes = @RequiredSubjectTypes,
			RequiredRoles = @RequiredRoles,
			CloudCompanyID = @CloudCompanyID
		where ServiceName = @ServiceName
		and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
		and isnull(BrandID, -1) = isnull(@BrandID, -1)
		and isnull(CloudCompanyID, -1) = isnull(@CloudCompanyID, -1)
	end
END
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddOrUpdate_SSODestinationParameters')
    DROP PROCEDURE [dbo].[AddOrUpdate_SSODestinationParameters]
GO

-- AddOrUpdate_SSODestinationParameters alter
CREATE PROCEDURE [dbo].[AddOrUpdate_SSODestinationParameters] (
	@ServiceName varchar(255),
	@CompanyID int,
	@CompanyCode varchar(50),
	@BrandID varchar(50),
	@BrandCode varchar(50),
	@ParameterName varchar(255),
	@ParameterValue varchar(255),
	@CloudCompanyID int = null) as
BEGIN
	if not exists(select 1 from SSODestinationParameters
			where ServiceName = @ServiceName
			and ParameterName = @ParameterName 
			and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
			and isnull(BrandID, -1) = isnull(@BrandID, -1)
			and isnull(CloudCompanyID, -1) = isnull(@CloudCompanyID, -1) ) begin
		
		insert into SSODestinationParameters (ServiceName, CompanyID, CompanyCode, BrandID, BrandCode, ParameterName, ParameterValue, CloudCompanyID)
		values (@ServiceName, @CompanyID, @CompanyCode, @BrandID, @BrandCode, @ParameterName, @ParameterValue, @CloudCompanyID)
		
	end
	else begin
		update SSODestinationParameters set
			CompanyCode = @CompanyCode,
			BrandCode = @BrandCode,
			ParameterName = @ParameterName,
			ParameterValue = @ParameterValue,
			CloudCompanyID = @CloudCompanyID
		where ServiceName = @ServiceName
		and ParameterName = @ParameterName
		and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
		and isnull(BrandID, -1) = isnull(@BrandID, -1)
		and isnull(CloudCompanyID, -1) = isnull(@CloudCompanyID, -1)
	end
END
go


-- SSODestinationServices rows
DECLARE @ServiceName varchar(255);
DECLARE @CompanyID int;
DECLARE @CompanyCode varchar(50);
DECLARE @BrandID int;
DECLARE @BrandCode varchar(50);
DECLARE @DestinationHttpMethod varchar(255);
DECLARE @DestinationUrl varchar(255);
DECLARE @RequiredBrandCodes varchar(255);
DECLARE @RequiredSubjectTypes varchar(255);
DECLARE @RequiredRoles varchar(255);
DECLARE @CloudCompanyID int;

SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @DestinationHttpMethod = 'POST';
SET @DestinationUrl = 'https://cart.cloud.it';
SET @RequiredBrandCodes = NULL;
SET @RequiredSubjectTypes = NULL;
SET @RequiredRoles = NULL;
SET @CloudCompanyID = 1;

EXECUTE [dbo].[AddOrUpdate_SSODestinationServices] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@DestinationHttpMethod
  ,@DestinationUrl
  ,@RequiredBrandCodes
  ,@RequiredSubjectTypes
  ,@RequiredRoles
  ,@CloudCompanyID

SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @DestinationHttpMethod = 'POST';
SET @DestinationUrl = 'https://cart.arubacloud.com/fr';
SET @CloudCompanyID = 131;

EXECUTE [dbo].[AddOrUpdate_SSODestinationServices] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@DestinationHttpMethod
  ,@DestinationUrl
  ,@RequiredBrandCodes
  ,@RequiredSubjectTypes
  ,@RequiredRoles
  ,@CloudCompanyID

SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @DestinationHttpMethod = 'POST';
SET @DestinationUrl = 'https://cart.arubacloud.com';
SET @CloudCompanyID = 172;

EXECUTE [dbo].[AddOrUpdate_SSODestinationServices] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@DestinationHttpMethod
  ,@DestinationUrl
  ,@RequiredBrandCodes
  ,@RequiredSubjectTypes
  ,@RequiredRoles
  ,@CloudCompanyID

declare @servername sql_variant = SERVERPROPERTY('MachineName');
declare @selectedID int;

IF(@servername = '220-DEV-DB2') -- DEV
BEGIN
    SET @selectedID = 388;
END
ELSE IF(@servername = '199-TEST-DB2') -- TEST 
BEGIN
    SET @selectedID = 369;
END
ELSE IF(@servername = '214-DEVASS-DB2') -- DEVAssistenza1
BEGIN
    SET @selectedID = 388;
END
ELSE IF(@servername = '059-DEVASS2-DB1') -- DEVAssistenza2
BEGIN
    SET @selectedID = 388;
END
ELSE -- PROD
BEGIN 
    SET @selectedID = 431;
END

SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @DestinationHttpMethod = 'POST';
SET @DestinationUrl = 'https://cart.arubacloud.com/es';
SET @CloudCompanyID = @selectedID;

EXECUTE [dbo].[AddOrUpdate_SSODestinationServices] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@DestinationHttpMethod
  ,@DestinationUrl
  ,@RequiredBrandCodes
  ,@RequiredSubjectTypes
  ,@RequiredRoles
  ,@CloudCompanyID
  
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @DestinationHttpMethod = 'POST';
SET @DestinationUrl = 'https://cart.cloud.it';
SET @RequiredBrandCodes = NULL;
SET @RequiredSubjectTypes = NULL;
SET @RequiredRoles = NULL;
SET @CloudCompanyID = NULL;

EXECUTE [dbo].[AddOrUpdate_SSODestinationServices] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@DestinationHttpMethod
  ,@DestinationUrl
  ,@RequiredBrandCodes
  ,@RequiredSubjectTypes
  ,@RequiredRoles
  ,@CloudCompanyID
  
-- SSODestinationParameters rows
DECLARE @ParameterName varchar(255);
DECLARE @ParameterValue varchar(255);
  
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @ParameterName = 'AuthenticationInfo';
SET @ParameterValue = '%authenticationInfo%';
SET @CloudCompanyID = 1;

EXECUTE [dbo].[AddOrUpdate_SSODestinationParameters] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@ParameterName
  ,@ParameterValue
  ,@CloudCompanyID
    
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @ParameterName = 'AuthenticationInfo';
SET @ParameterValue = '%authenticationInfo%';
SET @CloudCompanyID = 131;


EXECUTE [dbo].[AddOrUpdate_SSODestinationParameters] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@ParameterName
  ,@ParameterValue
  ,@CloudCompanyID
    
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @ParameterName = 'AuthenticationInfo';
SET @ParameterValue = '%authenticationInfo%';
SET @CloudCompanyID = 172;

EXECUTE [dbo].[AddOrUpdate_SSODestinationParameters] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@ParameterName
  ,@ParameterValue
  ,@CloudCompanyID 
    
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @ParameterName = 'AuthenticationInfo';
SET @ParameterValue = '%authenticationInfo%';
SET @CloudCompanyID = @selectedID;

EXECUTE [dbo].[AddOrUpdate_SSODestinationParameters] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@ParameterName
  ,@ParameterValue
  ,@CloudCompanyID
  
SET @ServiceName = 'cloudRecharge';
SET @CompanyID = 1;
SET @CompanyCode = 'ARUBA';
SET @BrandID = 2;
SET @BrandCode = 'Aruba';
SET @ParameterName = 'AuthenticationInfo';
SET @ParameterValue = '%authenticationInfo%';
SET @CloudCompanyID = NULL;

EXECUTE [dbo].[AddOrUpdate_SSODestinationParameters] 
   @ServiceName
  ,@CompanyID
  ,@CompanyCode
  ,@BrandID
  ,@BrandCode
  ,@ParameterName
  ,@ParameterValue
  ,@CloudCompanyID
  
