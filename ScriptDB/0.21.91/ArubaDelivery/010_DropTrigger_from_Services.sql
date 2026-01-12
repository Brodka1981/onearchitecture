USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE [type] = 'TR' AND [name] = 'tU_Services')
    DROP TRIGGER tU_Services;
GO