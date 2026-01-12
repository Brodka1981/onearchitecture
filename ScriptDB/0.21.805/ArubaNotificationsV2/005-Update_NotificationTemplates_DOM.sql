SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaNotificationV2]

GO

DECLARE @DOM_NotificationID INT

SELECT @DOM_NotificationID = n.NotificationID
FROM   ArubaNotificationV2.dbo.Notifications n
       INNER JOIN ArubaNotificationV2.dbo.NotificationTypes nt
               ON n.NotificationTypeID = nt.NotificationTypeID
WHERE  nt.NotificationTypeCode = 'ExpiringServices_DOM'

UPDATE ArubaNotificationV2.dbo.NotificationTemplates
SET    TemplateContent = '{IF ISSINGLESERVICE = 1}
Il dominio @NOMEDOMINIO@ è scaduto. Per non perdere il servizio vai su https://managehosting.aruba.it
{ELSE}
Alcuni dei tuoi domini sono scaduti. Per non perdere i servizi vai su https://managehosting.aruba.it
{/ENDIF}
Per assistenza https://assistenza.aruba.it/'
WHERE  NotificationID = @DOM_NotificationID 

COMMIT TRAN

GO