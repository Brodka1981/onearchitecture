USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')

	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1

	----------------------------------------------------------
	----------Customer created-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 88
	
	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Send Friend Voucher TellAFriend'
 
	-- (ARUBA)
	DECLARE @companyId INT
	SET @companyId = 1
 
	-- (ARUBA)
	DECLARE @brandId INT
	SET @brandId = 2
 
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@NotificationTypeDesc, @companyId, @brandId, @notificationTypeId, NULL, NULL, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID IS NULL AND ProductFamilyID IS NULL AND ServiceTypeID IS NULL)
	END
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = N'AVVISO IMPORTANTE Il tuo credito Aruba Cloud è esaurito.'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = N'<!DOCTYPE html>
<html>
<head>
	<meta http-equiv="content-type" content="text/html; charset=UTF-8">
	<meta charset="utf-8">
	<title>CLOUD ARUBA</title>
</head>
<body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
<!-- Newsletter -->
	<div style="width: 100%; border:0; background-color:#f2f2f1;">
			<!-- -->
			<div style="color: #222; font-size:16px; text-align: center; border:0; font-family:Segoe, Segoe UI, Verdana, sans-serif;">
					<table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
							<tbody>
									<tr>
											<td>
													<!-- Header -->
													<div align="center">
															<table class="MsoNormalTable" style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
																	<tbody>
							
																			<tr>
																					<td style="padding: 0px 0px; text-align: center;">
																							<a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Cloud Aruba">
                                                    </a>
																					</td>
																					<td style="padding:15px 0"></td>
																			</tr>
																	</tbody>
															</table>
													</div>
													<!-- # Header -->
													<!-- Content page -->
													<div align="center">
															<table style="background-color:#fff; width: 600px; margin: 0 auto;	text-align: left; border:0; padding: 20px; border: 1px solid #dfdfdf;">
																	<tbody>
																			<tr>
																					<td>
																							<!-- -->

																							<p>Gentile Cliente,<br>
																								{AUTORECHARGE_ENABLED=false}
                                                                                                il credito associato all’account @USERNAME@ è esaurito il @ISSUE_DATE@ alle @ISSUE_TIME@ e i servizi associati a tale account sono stati disattivati.</p> 
                                                                                            <br />
																							<p>Ricarica subito il credito e potrai riattivare i tuoi servizi! Puoi farlo direttamente online scegliendo la modalità di pagamento che preferisci. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RICARICA ORA</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>&nbsp;</p>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Non hai ancora attivato il servizio di autoricarica? </h3>
                                                                                                    <p><strong>Con il servizio di autoricarica hai la possibilità di ricaricare automaticamente il tuo credito</strong> 
                                                                                                        attraverso la modalità di pagamento che preferisci. Impostarla è semplice: stabilisci la soglia minima di credito raggiunta la quale avverrà l’autoricarica, scegli il metodo di pagamento e l’importo della ricarica.
                                                                                                        <strong>In questo modo non dovrai più preoccuparti di restare senza credito</strong>, ma riceverai comunque una conferma dell’avvenuta ricarica. Puoi attivare e disattivare l’autoricarica in qualsiasi momento dalla tua area clienti. 
                                                                                                        </p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Riattivazione dei servizi e monitoraggio degli ordini</h3>
																									<p>Appena il credito Cloud sarà ricaricato, potrai riattivare i tuoi servizi accedendo al Pannello di Gestione Cloud con il tuo account ARU e relativa password.</p>
																							</div>
																							<!-- -->									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Importante </h3>
																									<p>Ti ricordiamo che trascorsi sette giorni dalla fine del credito senza che sia stato effettuato alcun ordine di ricarica, i Cloud Server saranno automaticamente archiviati e tutte le risorse di rete disconnesse. 
                                                                                                            Dopo dieci giorni dall’archiviazione, se ancora non è stata effettuata alcuna ricarica, tutti i Cloud Server e le risorse acquistate verranno definitivamente cancellate.
                                                                                                    </p>
																							</div>
																							{/AUTORECHARGE_ENABLED}
																							{AUTORECHARGE_ENABLED=true}
																							a causa del tuo ultimo addebito, il credito associato all’account @USERNAME@ è esaurito il @ISSUE_DATE@ alle @ISSUE_TIME@.</p> 
																							
																							<!-- -->
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La procedura di autoricarica è già stata attivata</h3>
																									<p>Riceverai una mail di conferma non appena la tua ricarica sarà stata effettuata.</p>
																									<p>Ti ricordiamo che all''interno della tua Area Clienti potrai gestire tutte le impostazioni della ricarica automatica.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Nel caso cui l’operazione di autoricarica non dovesse andare a buon fine (perché, ad esempio, la tua carta di credito è scaduta o il tuo credito PayPal è insufficiente), riceverai un’apposita comunicazione. Il tal caso, dovrai provvedere a ricaricare il tuo credito manualmente per evitare che, ad esaurimento del credito, i tuoi servizi Cloud vengano disattivati fino a quando non effettuerai una nuova ricarica.</p>
																							</div>
																							<!-- -->
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<div style="color:#000; font-size: 14px;">
																									<p>In ogni momento, attraverso la tua Area Clienti personale, puoi impostare e modificare il valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare. Imposta subito il valore soglia nella tua Area Clienti.  <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.</p>
																							</div>

																							</div>
																							{/AUTORECHARGE_ENABLED}
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il Customer Care Cloud al tuo servizio</h3>
																									<p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.</p>
																							</div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Non vuoi rinnovare il servizio? Ti va di dirci perché?</h3>
																									<p>Ci dispiace molto che tu voglia rinunciare ai tuoi servizi Aruba Cloud, per questo ci sarebbe di grande aiuto capire come mai non hai intenzione di ricaricare il tuo credito. Se vuoi, puoi rispondere a una semplice domanda cliccando <a href="https://it.research.net/r/clouditdeact">qui</a>, te ne saremmo molto grati.</p>
																									<p style="text-align: center;"><a href="https://it.research.net/r/clouditdeact" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">Facci sapere cosa pensi</a></p>
																							</div>

																							<!-- signature -->
																							<div style="color: #666;font-size:13px;font-style:italic;">
																									@COMPANY_SIGNATURE@
																							</div>
																							<!-- # signature -->
																					</td>
																			</tr>
																			<tr>
								
																			</tr>
																	</tbody>
															</table>
													</div>
													<!-- # Content -->
													<!-- Footer -->
													<div align="center">
															<table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
																	<tbody>
																			<tr>
																					<td style="padding:0; height:22.5px">
																							<p>&nbsp;</p>
																					</td>
																			</tr>
																			<tr>
																					<td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©2018 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
                                                </td>
																			</tr>
																			<tr>
																					<td style="padding:0; height:22.5px">
																							<p>&nbsp;</p>
																					</td>
																			</tr>
																	</tbody>
															</table>
													</div>
													<!-- # Footer -->
											</td>
									</tr>
							</tbody>
					</table>
			</div>
	</div>
<!-- # Newsletter -->
</body></html>'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
GO	
COMMIT
GO