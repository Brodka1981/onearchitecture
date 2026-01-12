use ArubaConfig
go

update [ArubaConfig].[dbo].[SSODestinationServices] SET [DestinationUrl] = 'https://fatture.aruba.it/' WHERE ServiceName = 'invoices'



