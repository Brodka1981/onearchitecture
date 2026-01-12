use ArubaDelivery
GO

If not exists(Select Name from [ServiceStatuses] where Name = 'Renewing')
	insert into [ServiceStatuses] (ServiceStatusID,Name) Values (13,'Renewing') 

If not exists(Select Name from [ServiceStatuses] where Name = 'RenewingError')
	insert into [ServiceStatuses] (ServiceStatusID,Name) Values (14,'RenewingError') 

If not exists(Select Name from [ServiceStatuses] where Name = 'Renewed')
	insert into [ServiceStatuses] (ServiceStatusID,Name) Values (15,'Renewed') 