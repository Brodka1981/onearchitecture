USE [ArubaRegistry]
GO
DECLARE @Permission_CommContracts_CallCenter int;
SELECT @Permission_CommContracts_CallCenter = [PermissionID] FROM [Permissions] WHERE Description = 'Perm_CommContracts_CallCenter'
exec AddOperation 'FE', 'CommContracts_WriteNotes', @Permission_CommContracts_CallCenter
GO