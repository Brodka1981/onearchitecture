USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


UPDATE FiberServiceKitsProvisioning
SET Kit = 'ARU_BG_002'
WHERE ProvinceCode = 'MC' AND Kit = 'ARU_RM_001'

UPDATE FiberServiceKitsProvisioning
SET Kit = 'ARU_BG_002'
WHERE ProvinceCode = 'PU' AND Kit = 'ARU_RM_001'