USE [ArubaCommSys]
GO

if not exists (select 1 from sys.columns c where c.object_id = object_id('CUST_Cities') and c.name = 'Suppressed') begin
	alter table CUST_Cities add Suppressed bit DEFAULT 0 NOT NULL
end

GO