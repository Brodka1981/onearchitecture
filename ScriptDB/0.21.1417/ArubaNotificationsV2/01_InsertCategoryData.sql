USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM [Categories])
	BEGIN PRINT 'Inserting values in [Categories]'
	INSERT INTO [dbo].[Categories]
           ([CategoryCode]
           ,[Description]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           ('AccountDati','Account e dati',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
           ('AssistenzaServizi','Assistenza servizi',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
           ('AvvisiSegnalazioni','Avvisi e segnalazioni',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('CancDisattSosp','Cancellazioni, disattivazioni, sospensioni',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('PagamentiFatture','Pagamenti e fatture',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('OrdiniAttivazioni','Ordini e attivazioni',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('ScadenzaServizi','Scadenza servizi',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('NotificheServizio','Notifiche di servizio',GETDATE(),'fall.abdoullaj@aruba.it',null,null),
		   ('NotificheTecniche','Notifiche tecniche',GETDATE(),'fall.abdoullaj@aruba.it',null,null)

END
