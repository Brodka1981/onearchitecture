use ArubaNotification

declare @NotificationTypeId int = 79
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
				<body style="padding: 0px; margin: 0px;">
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
																<td>

																	<!-- -->

																	<p> Gentile Cliente, <br>
																											ti confermiamo che il tuo primo ordine <span style="padding: 0px;">(ordine nr. <strong>@ORDERID@</strong>)</span> su Aruba Cloud è stato processato correttamente!<br>
																				<br>

																											Di seguito indichiamo le credenziali che ti permettono di accedere al <a href="@COMPANY_TECH_PANEL_URL@" style="color: #035791;">
																						<strong>Pannello di Gestione</strong>
																					</a> del tuo account Aruba Cloud</p>

																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il tuo account Aruba Cloud</h3>
																				<p>
																					<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																					</span>
																				</p> 
																				<p>La password ti è stata inviata tramite SMS al numero di cellulare indicato al momento della registrazione*</p> 
																				<p>Ti ricordiamo che al primo accesso ti verrà chiesto di scegliere una nuova password.</p> 
																				
																				<p style="font-size:13px;">
																					<em>*Potrai recuperare e/o modificare la password, controllare lo stato dei tuoi ordini ed il credito residuo accedendo all’ <a href="@CUSTOMER_AREA_LINK@" style="color: #035791;">Area Clienti</a>
																					</em>
																					<br>
																						<br>
																						</p> 
																						<!-- -->
																						<p style="text-align: center;">
																							<a href="@COMPANY_TECH_PANEL_URL@" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">ACCEDI AL PANNELLO</a>
																						</p>
																						<!-- -->
																						<p>&nbsp;</p>
																						<hr>
																							<div style="color:#000; font-size: 14px;">
																								<p>Per informazioni utili sulla creazione e la gestione dei tuoi Cloud server, l’attivazione del servizio Object Storage e la registrazione di domini o per consulenze specializzate, ti consigliamo di consultare <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">le guide di Aruba Cloud</a>
																								</p>



																								<p>
																									<em>Ti informiamo che, nell’ottica di garantire la massima sicurezza e le migliori prestazioni ai nostri clienti nonché contrastare qualsiasi utilizzo fraudolento dei servizi Cloud, è stato introdotto <strong>un limite di 30 Cloud Server attivabili per ciascun utente</strong>.
	Potrai in qualsiasi momento richiedere l’attivazione di ulteriori Cloud Server scrivendo a <a href="mailto:@CUSTOMER_CARE_EMAIL@" style="color: #035791;">Customer Care</a>
																									</em>.</p>
																							</div>
																							<p>
	Ti ringraziamo per aver scelto i servizi Cloud di Aruba.
																							</p>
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
																						<td style="padding:15.0px 0; text-align:center; font-size:12px;">
																							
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