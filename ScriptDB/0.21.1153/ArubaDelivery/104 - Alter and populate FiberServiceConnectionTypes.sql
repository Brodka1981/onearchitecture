USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceConnectionTypes') AND [name] = 'FiberServiceTechnologyId')
BEGIN
	ALTER TABLE FiberServiceConnectionTypes ADD FiberServiceTechnologyId INT NULL
END
GO



UPDATE FiberServiceConnectionTypes
SET FiberServiceTechnologyId = (SELECT FiberServiceTechnologyId FROM FiberServiceTechnologies WHERE Code = 'FTTH')
WHERE Code IN ('OF_FTTH', 'FW_FTTH_GPON', 'FW_FTTH_VULA_TI')

UPDATE FiberServiceConnectionTypes
SET FiberServiceTechnologyId = (SELECT FiberServiceTechnologyId FROM FiberServiceTechnologies WHERE Code = 'FTTC')
WHERE Code IN ('FW_VDSL', 'FW_VDSL_VULA_TI')



IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceConnectionTypes') AND [name] = 'FiberServiceTechnologyId' AND is_nullable = 1)
BEGIN
	ALTER TABLE FiberServiceConnectionTypes ALTER COLUMN FiberServiceTechnologyId INT NOT NULL
END



IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceConnectionTypes') AND [name] = 'FK_FiberServiceConnectionTypes_FiberServiceTechnologies')
BEGIN
	ALTER TABLE FiberServiceConnectionTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceConnectionTypes_FiberServiceTechnologies FOREIGN KEY(FiberServiceTechnologyId)
	REFERENCES FiberServiceTechnologies(FiberServiceTechnologyId)

	ALTER TABLE FiberServiceConnectionTypes CHECK CONSTRAINT FK_FiberServiceConnectionTypes_FiberServiceTechnologies
END
