USE [ArubaNotification]
GO

DECLARE @notificationDescription NVARCHAR(50) = N'Commercial Contract FirstPurchase Orders Saved'
DECLARE @notificationId INT = (SELECT [NotificationId] FROM [dbo].[Notification] WHERE [Description] = @notificationDescription)

DECLARE @languageIsoCode VARCHAR(8) = 'it'
DECLARE @languageId INT = (SELECT [LanguageID] FROM [dbo].[Languages] WHERE IsoCode = @languageIsoCode)

DECLARE @deliveryChannelName VARCHAR(8) = 'Mail'
DECLARE @channelId int = (SELECT [ID] FROM [dbo].[DeliveryChannels] WHERE [Name] = @deliveryChannelName)

DECLARE @parameterTypeDescription NVARCHAR(8) = N'string'
DECLARE @parameterTypeId INT = (SELECT [ParameterTypeID] FROM [dbo].[ParameterTypes] WHERE Description = @parameterTypeDescription)

DECLARE @modifiedBy NVARCHAR(50) = N'system'
DECLARE @parameterName NVARCHAR(50) = N'LOGIN'

DECLARE @templateContent NVARCHAR(MAX) = '
<!DOCTYPE html>

<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="utf-8" />
    <title></title>

    <style>
        .cGrid {
                font-size: 14px;
                border-collapse: collapse;
                border: 1px solid gray;
                min-width: 500px;
            }

            .cGrid caption {
                font-size: 17px;
                font-weight: bold;
                padding: 10px;
                background-color: white;
                color: black;
            }

            .cGrid th, .cGrid td {
                max-width: 350px;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }

            .cGrid thead th {
                background-color: #f1f1f1;
                color: black;
                font-weight: bold;
                text-transform: capitalize;

                border: 1px solid gray;
                border-bottom: 2px solid black;
                padding: 5px;
            }

            .cGrid tbody td {
                border: 1px dotted #666;
                padding: 5px;
            }

            .cGrid tbody td:nth-child(3), .cGrid tbody td:nth-child(4) {
                text-align: right;
            }
            

            .cGrid tfoot th {
                border: 1px dotted #666;
                padding: 5px;

                background-color: #f1f1f1;
                text-align: right;
            }

    </style>
</head>
<body>
	Gentile Cliente,<br/>
la presente per ringraziarla e per notificare la registrazione del contratto con codice @CONTRACTCODE@ associato alla login @LOGIN@ espressamente creata per la gestione del contratto in oggetto. Si raccomanda di evitare l''utilizzo di tale login per l''acquisto di servizi da carrello.
<br/><br/>
A SEGUIRE IL RIEPILOGO SERVIZI
<br/><br/>
Mesi di competenza:  @MONTHS@
<br/><br/>
@ORDERDETAILS@
<br/><br/>
IMPORTO TOTALE<br/>
Importo: @TOTALWITHVAT@ Euro
<br/><br/>
ATTIVAZIONE<br/>
La conferma di attivazione dei servizi sarà inviata all''indirizzo e-mail di riferimento.<br/>
<br/><br/><br/><br/>
Cordiali Saluti
<br/><br/>
_______________________ <br/>
Aruba S.p.A.<br/>
Servizio Clienti - Aruba.it <br/>
<a href=''http://www.aruba.it''>http://www.aruba.it</a><br/>
<a href=''http://assistenza.aruba.it''>http://assistenza.aruba.it</a> <br/>
Call center: +39.0575.0505 <br/>
Fax: +39.0575.862000 <br/>
_______________________ <br/>
</body>
</html>
'

IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Parameters] WHERE [NotificationID] = @notificationId AND [ParameterName] = @parameterName)
BEGIN
	INSERT INTO [dbo].[Parameters]
	VALUES (@notificationId, @parameterName, @parameterTypeId, 1, GETDATE(), @modifiedBy, null, null)
END

UPDATE [dbo].[NotificationTemplate]
SET [TemplateContent] = @templateContent
WHERE [NotificationID] = @notificationId 
    AND [LanguageID] = @languageId
    AND [ChannelID] =  @channelId