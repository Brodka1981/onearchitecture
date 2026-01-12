use ArubaNotification

declare @NotificationTypeId int = 86
declare @LanguageIsoCode varchar(8) = 'default'
declare @ChannelId int = 1
declare @TemplateTitle nvarchar(1000) = 'Conferma Attivazione Partner'
declare @TemplateContent nvarchar(max) = '<!DOCTYPE html>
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
																<td style="padding:15px 0"/>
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
																<td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
																	<!-- -->

																	<p>Gentile @BUSINESSNAME@,<br>
																							 Le confermiamo la registrazione in qualità di Partner sulla Login @LOGIN@ e le inviamo di seguito i dati riepilogativi per l''accesso al Pannello Partner e per la gestione del credito.</p> 
																	<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">ACCESSO PANNELLO PARTNER:</h3>
																	<p>
																		<span style="padding: 2px;">Indirizzo: <strong>http://admin.partner.cloud.it</strong>
																		</span>
																		<br>
																			<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																			</p>
																			<!-- -->
																			<p>Ti ricordiamo che al primo accesso ti verrà chiesto di scegliere una nuova password.</p> 																			
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">RICARICA CREDITO:</h3>
																					<p>Sarà possibile effettuare le ricariche alla pagina <a href="@COMPANY_CART_LINK@/?utm_campaign=attiv-res&utm_source=comser-893&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> ed impostare il valore di soglia minima per essere avvisato quando il credito starà per terminare. <br>
																							<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.</p>
																					</div>
																					<!-- -->
																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il Customer Care Cloud al tuo servizio</h3>
																							<p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.
																							</p>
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
																						
																							<br>
																								<span>Copyright ©2019 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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
												</body>
											</html>'

declare @NotificationId int
declare @LanguageId int

SELECT @NotificationId = max(NotificationID) from Notification where NotificationTypeID = @NotificationTypeId   
SELECT @LanguageId = max(LanguageId) from Languages where IsoCode = @LanguageIsoCode   

update NotificationTemplate
   set TemplateTitle = @TemplateTitle,
       TemplateContent = @TemplateContent
 where NotificationID = @NotificationId
   and LanguageID = @LanguageId
   and ChannelID = @ChannelId