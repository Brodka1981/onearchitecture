USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @TableName varchar(255)
SELECT @TableName = TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddressNumbers%'
PRINT @TableName

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'BuildingStateId'
          AND Object_ID = Object_ID(@TableName))
BEGIN  
  exec('ALTER TABLE '+@TableName+' ADD BuildingStateId int null')
END
