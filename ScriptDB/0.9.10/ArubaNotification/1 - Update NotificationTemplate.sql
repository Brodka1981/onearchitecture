USE ArubaNotification
GO

SET XACT_ABORT ON

----Sostituisce 
----http://serverdedicati.aruba.it/pay.asp?idordine=
----con
----http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=

BEGIN TRAN

update [NotificationTemplate] set 
TemplateContent = REPLACE(TemplateContent,'http://serverdedicati.aruba.it/pay.asp?idordine=','http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=')
where [NotificationID] in(SELECT  [NotificationID]  FROM [Notification]  where [NotificationTypeID] in  (18,19,20))
    
COMMIT
GO
