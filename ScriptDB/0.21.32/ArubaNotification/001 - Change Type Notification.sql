use ArubaNotification

SET XACT_ABORT ON
BEGIN TRAN

declare @templateTitleColumnType as varchar(1000)
 
 SELECT @templateTitleColumnType = DATA_TYPE 
   FROM INFORMATION_SCHEMA.COLUMNS
  WHERE TABLE_NAME = 'NotificationTemplate' 
    AND COLUMN_NAME = 'TemplateTitle'

if @templateTitleColumnType='varchar'
begin
	ALTER TABLE NotificationTemplate
	ALTER COLUMN TemplateTitle nvarchar(1000) not null
end
GO
COMMIT
GO
