USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CUST_Cities') AND name = N'PhonePrefix')
	ALTER TABLE CUST_Cities DROP COLUMN PhonePrefix;
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CUST_Cities') AND name = N'IstatCode')
	ALTER TABLE CUST_Cities DROP COLUMN IstatCode;
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoicePhonePrefixByIstatCode')
    DROP PROCEDURE [dbo].GetFiberServiceVoicePhonePrefixByIstatCode
GO
