USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

DECLARE @constraintName SYSNAME = (SELECT dc.[name] 
									FROM sys.default_constraints dc
									JOIN sys.columns c ON c.column_id = dc.parent_column_id
									WHERE dc.parent_object_id = OBJECT_ID('FiberServiceAdditionalServiceTypes') AND c.[name] = 'IsExtraUpload' AND c.[object_id] = OBJECT_ID('FiberServiceAdditionalServiceTypes'))
									
IF @constraintName IS NOT NULL
BEGIN
	EXEC('ALTER TABLE FiberServiceAdditionalServiceTypes DROP CONSTRAINT ' + @constraintName)
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServiceTypes') AND [name] = 'IsExtraUpload')
BEGIN
	ALTER TABLE FiberServiceAdditionalServiceTypes DROP COLUMN IsExtraUpload
END


-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.foreign_key_columns fkc
			INNER JOIN sys.objects obj ON obj.object_id = fkc.constraint_object_id
			INNER JOIN sys.tables tab ON tab.object_id = fkc.parent_object_id
			INNER JOIN sys.columns col ON col.column_id = parent_column_id AND col.object_id = tab.object_id
			WHERE obj.[name] = 'FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes' AND col.[name] = 'ExtraUploadAdditionalServiceTypeId')
BEGIN
    ALTER TABLE FiberServiceProfiles DROP CONSTRAINT FK_FiberServiceProfiles_FiberServiceAdditionalServiceTypes
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'ExtraUploadAdditionalServiceTypeId')
BEGIN
	ALTER TABLE FiberServiceProfiles DROP COLUMN ExtraUploadAdditionalServiceTypeId
END