USE [ArubaRegistry]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

declare @FullControl int=1, @CertificateGetInstallationsOnDomain int, @permName varchar(64) = 'CertificateGetInstallationsOnDomain'
select @CertificateGetInstallationsOnDomain = PermissionID from [Permissions] where Description = @permName
if @CertificateGetInstallationsOnDomain is null
begin
	insert into [Permissions] (Description, UserDefined)
	select @permName, 0
	select @CertificateGetInstallationsOnDomain = IDENT_CURRENT('[Permissions]')  
end

exec AddOperation 'SslCertificate', 'GetFixSslInstallationsErrors', @FullControl, @CertificateGetInstallationsOnDomain

COMMIT
GO
