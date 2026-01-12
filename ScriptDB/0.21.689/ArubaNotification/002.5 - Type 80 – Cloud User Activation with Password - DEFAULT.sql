use ArubaNotification

declare @NotificationTypeId int = 80
declare @LanguageIsoCode varchar(8) = 'default'
declare @ChannelId int = 1
declare @TemplateTitle nvarchar(1000) = 'Benvenuto su Aruba Cloud! Il tuo ordine è stato attivato'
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

																	<p>Gentile Cliente, <br>
																											grazie per aver scelto i servizi Aruba Cloud. 
	Il tuo primo ordine di ricarica del credito su Aruba Cloud <span style="padding: 0px;">(ordine nr. <strong>@ORDERID@</strong>)</span> è stato processato correttamente! </p><p> Di seguito ti forniamo i dati del tuo account Aruba Cloud personale. </p>
																		<h3>Dati account Cloud</h3>
																		<p>
																			<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																				<br>
																					<br>
																					</p>
																					<p>Ti ricordiamo che al primo accesso ti verrà chiesto di scegliere una nuova password.</p> 
																					<p>Con queste credenziali puoi accedere subito al <a href="@COMPANY_TECH_PANEL_URL@" style="color: #0397d6; border-bottom: 1px solid #eee;">
																							<strong>Pannello di Gestione</strong>
																						</a> e iniziare a creare e gestire in completa autonomia i tuoi servizi Cloud.</p>


																					<!-- -->

																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<p>Il Pannello di Gestione sarà la tua area personale attraverso la quale potrai: </p>

																							<ul style="font-style:italic;">
																								<li> 
	Attivare il servizio Cloud Computing in uno dei nostri data center e creare Virtual Machine o infrastrutture complesse.</li>
																								<li> Gestire e configurare tutte le risorse dei tuoi Cloud Server.</li>
																								<li> Attivare e gestire il servizio Cloud Object Storage per l''archiviazione dei tuoi dati.</li>
																								<li> Registrare o trasferire domini e abilitare la gestione del DNS.</li>
																							</ul>

																							<p style="text-align: center;">
																								<table width="100%" border="0" cellspacing="0" cellpadding="0">
																									<tr>
																										<td>
																											<table border="0" cellspacing="0" cellpadding="0" align="center">
																												<tr>
																													<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																														<a href="@COMPANY_TECH_PANEL_URL@" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">ACCEDI AL PANNELLO</a>
																													</td>
																												</tr>
																											</table>
																										</td>
																									</tr>
																								</table>
																							</p>
																							<p>Per informazioni utili sulla <a href="http://kb.cloud.it/computing/creare-e-configurare-un-cloud-server.aspx?lang=@USER_LANG@" style="color: #035791;">creazione e la gestione dei tuoi Cloud server</a>, <a href="http://kb.cloud.it/object-storage/account-storage.aspx?lang=@USER_LANG@" style="color: #035791;">l''attivazione del servizio Object Storage</a> e la <a href="http://kb.cloud.it/domain-center.aspx?lang=@USER_LANG@" style="color: #035791;">registrazione di domini</a> o per consulenze specializzate, ti consigliamo di consultare <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">le guide di Aruba Cloud</a>.
																							</p>
																						</div>
																						<div style="color:#000; font-size: 14px;">
																							<p>Per controllare lo stato dei tuoi ordini ed il credito residuo: <br>
																								</p><p style="text-align: center;">
																									<table width="100%" border="0" cellspacing="0" cellpadding="0">
																										<tr>
																											<td>
																												<table border="0" cellspacing="0" cellpadding="0" align="center">
																													<tr>
																														<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																															<a href="@CUSTOMER_AREA_LINK@" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">ACCEDI ALL''AREA CLIENTI</a>
																														</td>
																													</tr>
																												</table>
																											</td>
																										</tr>
																									</table>
																								</p>
																							</div>
																							<!-- -->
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