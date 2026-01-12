
SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

UPDATE ClassOfServiceMappings SET ExternalProductCode = 'bd938f12-058f-4927-bba3-ae36b1d2501c' WHERE ProductCode = 'MSO365-ESS'
UPDATE ClassOfServiceMappings SET ExternalProductCode = '5c9fd4cc-edce-44a8-8e91-07df09744609' WHERE ProductCode = 'MSO365-BUS'
UPDATE ClassOfServiceMappings SET ExternalProductCode = '031c9e47-4802-4248-838e-778fb1d2cc05' WHERE ProductCode = 'MSO365-PRE'

COMMIT
GO