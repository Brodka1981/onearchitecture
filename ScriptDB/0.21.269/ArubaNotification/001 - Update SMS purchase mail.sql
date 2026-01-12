USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	IF EXISTS(SELECT *
			FROM [ArubaNotification].[dbo].[NotificationTemplate]
			where TemplateContent like '%Il costo e le quantità di SMS indicati sono calcolati per invii in modalità standard%')
	BEGIN
	DECLARE @templateContent NVARCHAR(MAX) = N'
<br/>Gentile Cliente,
<br/>ti confermiamo la ricezione dell''ordine per l''attivazione del tuo profilo SMS Aruba
<br/> 
<br/><b>RIEPILOGO ORDINE</b>
<br/>Nr° Ordine: @ORDERID@
<br/>Data Ordine: @DATAORDINE@
<br/>Pacchetto SMS: @SMSQUANTITY@ SMS
<br/>Importo totale: @PRICE@ Euro iva inclusa
<br/> 
<br/> 
<br/><b>PAGAMENTO</b>
<br/>Tutte le informazioni sul sistema di pagamento e fatturazione Aruba sono disponibili all’interno delle apposite <a href=''http://guide.hosting.aruba.it/pagamenti-e-fatturazione.aspx''>guide</a>.
<br/>
<br/><b>ATTIVAZIONE SERVIZI</b>
<br/>La conferma di attivazione ed i parametri per l''utilizzo dei servizi saranno inviati tramite email a seguito della registrazione del pagamento da parte di Aruba, che si riserva la facoltà di verificare la veridicità dei dati e richiedere documenti comprovanti gli stessi prima di procedere all''attivazione del servizio.
<br/>
<br/><b>STATO SERVIZIO</b>
<br/>All''interno della tua <a href=''https://hosting.aruba.it/servizio-sms.aspx''>Area Clienti</a>, accessibile con login e password, potrai trovare maggiori informazioni relative allo stato dei servizi ordinati.
<br/>
<br/><b>Cordiali Saluti</b>
<br/>____________________________
<br/><b>Customer Care Aruba S.p.A.</b>
<br/><a href=''www.aruba.it''>www.aruba.it</a>
<br/><a href=''assistenza.aruba.it''>assistenza.aruba.it</a>
<br/>____________________________
<br/>
 
'
		UPDATE [ArubaNotification].[dbo].[NotificationTemplate]
		SET TemplateContent = @templateContent
		WHERE TemplateContent LIKE '%Il costo e le quantità di SMS indicati sono calcolati per invii in modalità standard%'
	END

GO  
COMMIT
GO