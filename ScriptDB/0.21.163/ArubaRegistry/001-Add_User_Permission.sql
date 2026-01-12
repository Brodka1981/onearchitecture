SET XACT_ABORT ON
BEGIN TRANSACTION
GO
USE ArubaRegistry
GO


/* *** ADD PERMISSIONS *************************************************** */
DECLARE @PermissionCustomInstallation VARCHAR(64) = 'CertificateCustomInstallation'
DECLARE @PermissionCustomUninstallation VARCHAR(64) = 'CertificateCustomUninstallation'
DECLARE @PermissionGetInstallationsOnDomain VARCHAR(64) = 'CertificateGetInstallationsOnDomain'
DECLARE @RoleAdminName VARCHAR(64) = 'CertificateRole'
DECLARE @RoleAdminToAdd INT = (SELECT [RoleID] FROM [Roles] WHERE [Description] = @RoleAdminName)

IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionCustomInstallation)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionCustomInstallation)
END
DECLARE @PermissionInstallationId INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionCustomInstallation)

/* CertificateCustomInstallation */
IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleAdminToAdd AND [PermissionID] = @PermissionInstallationId)
BEGIN
	INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleAdminToAdd, @PermissionInstallationId)
END


IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionCustomUninstallation)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionCustomUninstallation)
END
DECLARE @PermissionUninstallationId INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionCustomUninstallation)

/* CertificateCustomUninstallation */
IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleAdminToAdd AND [PermissionID] = @PermissionUninstallationId)
BEGIN
	INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleAdminToAdd, @PermissionUninstallationId)
END


/* CertificateGetInstallationsOnDomain */
IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Description] = @PermissionGetInstallationsOnDomain)
BEGIN
	INSERT INTO [Permissions] ([Description]) VALUES (@PermissionGetInstallationsOnDomain)
END
DECLARE @PermissionInstallationsOnDomainId INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = @PermissionGetInstallationsOnDomain)


IF NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleID] = @RoleAdminToAdd AND [PermissionID] = @PermissionInstallationsOnDomainId)
BEGIN
	INSERT INTO [RolePermissions] ([RoleID], [PermissionID]) VALUES (@RoleAdminToAdd, @PermissionInstallationsOnDomainId)
END

COMMIT
