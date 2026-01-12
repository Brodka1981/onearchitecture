SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServices')
	DROP PROCEDURE dbo.[GetServices]
GO

CREATE PROCEDURE [dbo].[GetServices]
	@ServiceIDs VARCHAR(MAX)
AS
BEGIN
	SET @ServiceIDs = ',' + @ServiceIDs + ','
	SELECT
		[ServiceID],
		[ProvisioningTypeID]
	FROM [dbo].[Services]
	WHERE CHARINDEX(',' + CAST([ServiceID] AS VARCHAR(10)) + ',', @ServiceIDs) > 0
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslStoreCredential')
	DROP PROCEDURE dbo.[GetSslStoreCredential]
GO

/*CREATE PROCEDURE [dbo].[GetSslStoreCredential]
	@Username nvarchar(100)
AS
BEGIN
	SELECT SRC.Password
	FROM [dbo].SslStoreCredentials SRC
	WHERE
		SRC.Username = @Username
		
END
GO*/

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrUpdateSslStoreCredential')
	DROP PROCEDURE dbo.[InsertOrUpdateSslStoreCredential]
GO

/*CREATE PROCEDURE [dbo].[InsertOrUpdateSslStoreCredential]
	@Username nvarchar(100),
	@Password nvarchar(100)
AS
BEGIN
if not exists(select * from dbo.SslStoreCredentials where Username = @Username) begin
	INSERT INTO [dbo].[SslStoreCredentials]
	(Username,
	 Password)
	VALUES (
	@Username, 
	@Password)
	end
	else begin
	update [dbo].[SslStoreCredentials] set
		Password = @Password
	where Username = @Username
	end
END
GO*/

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateServices')
	DROP PROCEDURE dbo.GetSslCertificateServices
GO

CREATE PROCEDURE [dbo].GetSslCertificateServices
	@DomainName VARCHAR(512),
	@ServiceID  int
AS
BEGIN
	SELECT t1.*,t2.Name as ServiceStatus,t3.CSR_ID,t3.CA_Certificate_ID,t3.DomainName,t3.SslCertificateServiceStatusID,t3.GeneratedOnUtc,t3.GeneratingOnUtc,t4.Name as SslCertificateServiceStatus
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  join [ArubaDelivery].[dbo].[SslCertificateServiceStatuses] t4 on t3.[SslCertificateServiceStatusID]=t4.[SslCertificateServiceStatusID]
	  where (@DomainName is null or t3.DomainName = @DomainName)
	  and (@ServiceID is null or t3.ServiceID = @ServiceID)
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateInstallServices')
	DROP PROCEDURE dbo.[GetSslCertificateInstallServices]
GO

CREATE PROCEDURE [dbo].[GetSslCertificateInstallServices]
	@DomainName varchar(512),
	@SslCertificateInstallServiceHostingTypeID int,
	@ServiceID int,
	@ParentServiceID int
AS
BEGIN
	SELECT t1.*, t2.Name as ServiceStatus,t3.ProvisionedOnUtc,t3.ProvisioningOnUtc,t3.SslCertificateInstallServiceHostingTypeID,t3.SslCertificateInstallServiceStatusID, t3.DomainName as DomainName, t4.Name as InstallServiceStatus,t5.Name as HostyngType
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t3 on t1.ServiceID = t3.ServiceID
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServiceStatuses] t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
	  join [ArubaDelivery].[dbo].[SslCertificateInstallServicesHostingType] t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
	  where  (@DomainName is null or t3.DomainName = @DomainName)
	  and (@SslCertificateInstallServiceHostingTypeID is null or SslCertificateInstallServiceHostingTypeID = @SslCertificateInstallServiceHostingTypeID)
	  and (@ServiceID is null or t3.ServiceID = @ServiceID)
	  and (@ParentServiceID is null or ParentServiceID = @ParentServiceID)
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateServicesWithItemSearch')
	DROP PROCEDURE dbo.[GetSslCertificateServicesWithItemSearch]
GO

CREATE PROCEDURE [dbo].[GetSslCertificateServicesWithItemSearch]
	@CompanyID Int,
	@DomainName VARCHAR(512),	
	@GeneratingUtcMin DateTime,
	@GeneratingUtcMax DateTime,
	@GeneratedUtcMin DateTime,
	@GeneratedUtcMax DateTime,
	@DisableUtcMin DateTime,
	@DisableUtcMax DateTime,
	@GeneratingBy varchar(128),
	@SslCertificateServiceStatusID int,
	@CurrentPage int,
	@PageSize int,
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT @TotRec=COUNT(distinct t1.ServiceID)
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  -- join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  -- join [ArubaDelivery].[dbo].[SslCertificateServiceStatuses] t4 on t3.[SslCertificateServiceStatusID]=t4.[SslCertificateServiceStatusID]
	  -- left outer join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t5 on t1.ServiceID = t5.ServiceID
	  where 
	  CompanyID = @CompanyID 
	  AND (@DomainName is null or t3.DomainName=@DomainName)
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  And (@GeneratedUtcMin is null or t3.GeneratedOnUtc>=@GeneratedUtcMin)
	  And (@GeneratedUtcMax is null or t3.GeneratedOnUtc<=@GeneratedUtcMax)
	  And (@DisableUtcMin is null or t1.DeactivatedOnUtc>=@DisableUtcMin)
	  And (@DisableUtcMax is null or t1.DeactivatedOnUtc<=@DisableUtcMax)
	  AND (@GeneratingBy is null or t3.GeneratingBy=@GeneratingBy)
	  AND (@SslCertificateServiceStatusID is null or t3.SslCertificateServiceStatusID=@SslCertificateServiceStatusID)
	  
	  SELECT A.*
		FROM (
	  SELECT t1.*,t3.CSR_ID,t3.DomainName,t3.SslCertificateServiceStatusID,t3.GeneratedOnUtc,t3.GeneratingOnUtc,t3.GeneratingBy,-- t4.Name as InstallServiceStatus, t5.ProvisionedOnUtc,t5.SslCertificateInstallServiceHostingTypeID,t5.SslCertificateInstallServiceStatusID ,
	  ROW_NUMBER() OVER ( ORDER BY t1.ServiceID DESC) AS RowNum
	  FROM [ArubaDelivery].[dbo].[Services] t1
	  -- join [ArubaDelivery].[dbo].[ServiceStatuses] t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
	  join [ArubaDelivery].[dbo].[SslCertificateServices] t3 on t1.ServiceID = t3.ServiceID
	  -- join [ArubaDelivery].[dbo].[SslCertificateServiceStatuses] t4 on t3.[SslCertificateServiceStatusID]=t4.[SslCertificateServiceStatusID]
	  -- left outer join [ArubaDelivery].[dbo].[SslCertificateInstallServices] t5 on t1.ServiceID = t5.ServiceID
	  where 
	  CompanyID = @CompanyID 
	  AND (@DomainName is null or t3.DomainName=@DomainName)
	  And (@GeneratingUtcMin is null or t3.GeneratingOnUtc>=@GeneratingUtcMin)
	  And (@GeneratingUtcMax is null or t3.GeneratingOnUtc<=@GeneratingUtcMax)
	  And (@GeneratedUtcMin is null or t3.GeneratedOnUtc>=@GeneratedUtcMin)
	  And (@GeneratedUtcMax is null or t3.GeneratedOnUtc<=@GeneratedUtcMax)
	  And (@DisableUtcMin is null or t1.DeactivatedOnUtc>=@DisableUtcMin)
	  And (@DisableUtcMax is null or t1.DeactivatedOnUtc<=@DisableUtcMax)
	  AND (@GeneratingBy is null or t3.GeneratingBy=@GeneratingBy)
	  AND (@SslCertificateServiceStatusID is null or t3.SslCertificateServiceStatusID=@SslCertificateServiceStatusID)
	  )A
	 WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))	
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslDisactivationsReport')
	DROP PROCEDURE dbo.GetSslDisactivationsReport
GO

CREATE PROCEDURE [dbo].[GetSslDisactivationsReport]
@CompanyID int,
@UtcMin Datetime,
@UtcMax Datetime
AS
BEGIN
	Select COUNT(RevokedOnUtc) as NumberOfDisactivations
	from (
		Select RevokedOnUtc   FROM [dbo].SslCertificateServices as scs1 inner join dbo.Services as se on scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
		Union
		Select  RevokedOnUtc  FROM [dbo].SslCertificateServicesHistory as scs2 inner join dbo.ServicesHistory as se2 on scs2.ServiceID = se2.ServiceID AND se2.CompanyID = @CompanyID ) as scs
	where scs.RevokedOnUtc is not null And scs.RevokedOnUtc >= @UtcMin AND scs.RevokedOnUtc <= @UtcMax
		
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslActivationsReport')
	DROP PROCEDURE dbo.[GetSslActivationsReport]
GO

CREATE PROCEDURE [dbo].[GetSslActivationsReport]
@CompanyID int,
@UtcMin Datetime,
@UtcMax Datetime
AS
BEGIN
	Select COUNT(scs.GeneratedOnUtc) as NumberOfActivations
	from (
		Select GeneratedOnUtc  FROM [dbo].SslCertificateServices as scs1 inner join dbo.Services as se on scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
		Union
		Select GeneratedOnUtc FROM [dbo].SslCertificateServicesHistory as scs2 inner join dbo.ServicesHistory as se2 on scs2.ServiceID = se2.ServiceID AND se2.CompanyID = @CompanyID ) as scs
	where scs.GeneratedOnUtc is not null And scs.GeneratedOnUtc >= @UtcMin AND scs.GeneratedOnUtc <= @UtcMax
		
END
GO



IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateGeneratedOnUtcLower')
	DROP PROCEDURE dbo.GetSslCertificateGeneratedOnUtcLower
GO

CREATE PROCEDURE [dbo].GetSslCertificateGeneratedOnUtcLower
@CompanyID int
AS
BEGIN

select MIN(scs.GeneratedOnUtc) from 
	(Select Min(GeneratedOnUtc)as  GeneratedOnUtc  FROM [dbo].SslCertificateServices as scs1 inner join dbo.Services as se on scs1.ServiceID = se.ServiceID AND se.CompanyID = @CompanyID
		Union
	Select Min(GeneratedOnUtc) FROM [dbo].SslCertificateServicesHistory as scs2 inner join dbo.ServicesHistory as se2 on scs2.ServiceID = se2.ServiceID AND se2.CompanyID = @CompanyID ) as scs
		
END
GO

COMMIT TRAN
GO