SET XACT_ABORT ON

BEGIN TRAN

USE [ArubaNotificationV2]

GO

DECLARE @DOM_NotificationID INT

SELECT @DOM_NotificationID = NotificationID
FROM   Notifications n
       INNER JOIN NotificationTypes nt
               ON n.NotificationTypeID = nt.NotificationTypeID
       INNER JOIN ServiceTypes st
               ON n.ServiceTypeID = st.ServiceTypeID
WHERE  nt.NotificationTypeCode = 'ExpiringServices_DOM'
       AND st.ServiceTypeCode = 'ExpiringServices'

IF ( @DOM_NotificationID IS NOT NULL )
   AND NOT EXISTS (SELECT 1
                   FROM   NotificationTemplates
                   WHERE  NotificationID = @DOM_NotificationID
                          AND LanguageID = 1
                          AND ChannelID = 2
                          AND FormatID = 1)
  BEGIN
      INSERT INTO NotificationTemplates
                  (NotificationID,LanguageID,ChannelID,FormatID,TemplateTitle,TemplateContent,CreatedOnUtc,CreatedBy,ModifiedOnUtc,ModifiedBy,StatusID,Note,MasterTemplateID)
      VALUES      (@DOM_NotificationID,1,2,1,'Servizio/Servizi in scadenza',
'{IF ISSINGLESERVICE = 1} Il dominio @NOMEDOMINIO@ è scaduto. Per non perdere il servizio vai su https://managehosting.aruba.it {ELSE} Alcuni dei tuoi domini sono scaduti. Per non perdere i servizi vai su https://managehosting.aruba.it {/ENDIF} Per assistenza https://assistenza.aruba.it/'
             ,Getutcdate(),'admin-infrastructure@aruba.it',NULL,NULL,1,NULL,NULL)

    INSERT INTO [dbo].[Parameters]
                ([NotificationID],[ParameterName],[ParameterTypeID],[IsMandatory],[ToObfuscate],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[Note])
    VALUES      (@DOM_NotificationID,'ISSINGLESERVICE',2,1,0,Getutcdate(),'admin-infrastructure@aruba.it',NULL,NULL,NULL)

    INSERT INTO [dbo].[Parameters]
                ([NotificationID],[ParameterName],[ParameterTypeID],[IsMandatory],[ToObfuscate],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[Note])
    VALUES      (@DOM_NotificationID,'NOMEDOMINIO',1,1,0,Getutcdate(),'admin-infrastructure@aruba.it',NULL,NULL,NULL)
  END

COMMIT TRAN

GO
