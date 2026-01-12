SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]

GO


IF NOT EXISTS (select * from sys.columns where  Name = N'Duration' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
	alter table Office365Services add Duration int null
END
GO 

if not exists(select 1 from sys.columns where object_id = object_id('Office365Services') and name='Note')
	ALTER TABLE Office365Services ADD Note varchar(MAX) NULL   
GO	


COMMIT
GO