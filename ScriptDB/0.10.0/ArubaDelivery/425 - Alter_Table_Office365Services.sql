USE [ArubaDelivery]
GO

if not exists(select 1 from sys.columns where object_id = object_id('Office365Services') and name='Note')
	ALTER TABLE Office365Services ADD Note varchar(500) NULL   
GO	


