SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

DECLARE @OrderIDType SYSNAME;

SELECT @OrderIDType = TYPE_NAME(system_type_id) 
  FROM sys.columns 
 WHERE [name] = 'OrderID'
   AND [object_id] = OBJECT_ID('[dbo].[NotificationEvents]')

IF (@OrderIDType = 'int')
BEGIN
	ALTER TABLE NotificationEvents ALTER COLUMN OrderID VARCHAR(50) NULL;
END

COMMIT TRAN
GO
