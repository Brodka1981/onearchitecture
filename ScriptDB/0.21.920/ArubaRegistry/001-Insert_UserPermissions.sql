SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

 
IF EXISTS (SELECT 1 FROM [Users] WHERE [Username]=N'onearchitecture-ntfuser@aruba.it')
BEGIN
	EXEC [AddUserRole] @UserName = N'onearchitecture-ntfuser@aruba.it', @RoleName = N'NotificationsReadOnly'
END
GO
 
IF EXISTS (SELECT 1 FROM [Users] WHERE [Username]=N'onearchitecture-ntfusernew2021@aruba.it')
BEGIN
	EXEC [AddUserRole] @UserName = N'onearchitecture-ntfusernew2021@aruba.it', @RoleName = N'NotificationsReadOnly'
END
GO


COMMIT
