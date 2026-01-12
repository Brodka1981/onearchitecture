USE ArubaDelivery
GO
If object_id('[dbo].[GetSslCertificateInstallServices]') is not null drop procedure [dbo].[GetSslCertificateInstallServices]
GO
CREATE PROCEDURE [dbo].[GetSslCertificateInstallServices] (
	@DomainName varchar(512),
	@SslCertificateInstallServiceHostingTypeID int,
	@ServiceID int,
	@ParentServiceID int
) AS

declare @query nvarchar(max) = '', @where nvarchar(max) = ''

if @DomainName is not null 
	select @where = @where + case when @where = '' then '' else ' and ' end + 't3.DomainName = @DomainName'

if @SslCertificateInstallServiceHostingTypeID is not null
	select @where = @where + case when @where = '' then '' else ' and ' end + 't3.SslCertificateInstallServiceHostingTypeID = @SslCertificateInstallServiceHostingTypeID'

if @ServiceID is not null
	select @where = @where + case when @where = '' then '' else ' and ' end + 't3.ServiceID = @ServiceID'

if @ParentServiceID is not null
	select @where = @where + case when @where = '' then '' else ' and ' end + 't1.ParentServiceID = @ParentServiceID'

declare @from nvarchar(max) 
set @from = 'SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
SELECT t1.ServiceID,
	t1.ParentServiceID,
	t1.CompanyID,
	t1.CustomerID,
	t1.ProvisioningTypeID,
	t1.ActivatedOnUtc,
	t1.DeactivatedOnUtc, 
	t1.ExpiresOnUtc,
	t1.ClassOfServiceID,
	t1.Quantity,
	t1.ServiceStatusID, 
	t1.OrderID,
	--t1.ServiceDeliveryMessage,
	ServiceDeliveryMessage = case when t2.Name like ''%Error'' and t1.ServiceDeliveryMessage is null
		then (select top 1 ServiceDeliveryMessage from ServicesHistory where ServiceID = t3.ServiceID order by HistoryOnUtc desc) -- get last error message
		else t1.ServiceDeliveryMessage end,
	t1.ServiceDeliveryStatusID,
	t1.ServiceDeliveryOnUtc, 
	t2.Name as ServiceStatus, 
	t3.ProvisionedOnUtc,
	t3.ProvisioningOnUtc,
	t3.UnprovisionedOnUtc,
	t3.UnprovisioningOnUtc, 
	t3.SslCertificateInstallServiceHostingTypeID,
	t3.SslCertificateInstallServiceStatusID,
	t3.DomainName as DomainName,
	t4.Name as InstallServiceStatus,
	t5.Name as HostyngType,
	t3.IdDominio,
	t3.IdDominioTerzoLivello,
	t3.IdArticolo,
	t6.DomainName as ParentDomainName
FROM Services t1
join ServiceStatuses t2 on t1.[ServiceStatusID]=t2.[ServiceStatusID] 
join SslCertificateInstallServices t3 on t1.ServiceID = t3.ServiceID
join SslCertificateInstallServiceStatuses t4 on t3.SslCertificateInstallServiceStatusID =t4.SslCertificateInstallServiceStatusID 
join SslCertificateInstallServicesHostingType t5 on t3.SslCertificateInstallServiceHostingTypeID = t5.SslCertificateInstallServicesHostingTypeID
join SslCertificateServices t6 on t6.ServiceID = t1.ParentServiceID
'

SET @query = @from + case when @where <> '' then 'WHERE ' + @where else '' end
		  
EXECUTE  sp_executesql @query, 
	N'@DomainName varchar(512), @SslCertificateInstallServiceHostingTypeID int, @ServiceID int, @ParentServiceID int'
	, @DomainName, @SslCertificateInstallServiceHostingTypeID, @ServiceID, @ParentServiceID
GO
