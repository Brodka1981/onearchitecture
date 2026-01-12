USE [ArubaNotification]
GO

DECLARE @notificationID int = NULL

SELECT @notificationID = NotificationID
  FROM [ArubaNotification].[dbo].[Notification]
  WHERE NotificationTypeID = 152

IF @notificationID IS NOT NULL BEGIN
	
	UPDATE NotificationTemplate
	SET TemplateTitle = 'AVVISO IMPORTANTE: il rinnovo automatico del servizio @SERVICENAME@ non è andato a buon fine.'
		,TemplateContent = '<html>
  <head>
    <meta http-equiv="content-type" content="text/html; charset=UTF-8">
    <meta charset="utf-8">
    <title>AVVISO IMPORTANTE: il rinnovo automatico del server dedicato @SERVICENAME@ non è andato a buon fine.</title>
  </head>
  <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    <!-- Newsletter -->
    <div style="width: 100%; border:0; background-color:#f2f2f1;">
      <!-- -->
      <div style="color: #222; font-size:16px; text-align: center; border:0; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;">
        <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
          <tbody>
            <tr>
              <td>
                <!-- Header -->
                <div align="center">
                  <table style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                    <tbody>
                      <tr>
                        <td style="padding: 0px 0px; text-align: center;">
                          <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                            <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba.it">
                          </a>
                        </td>
                        <td style="padding:15px 0;"></td>
                      </tr>
                    </tbody>
                  </table>
                </div>
                <!-- # Header -->
                <!-- Content page -->
                <div align="center">
                  <table style="background-color:#fff; width: 600px; margin: 0 auto; text-align: left; border:0; padding: 20px; border: 1px solid #dfdfdf;">
                    <tbody>
                      <tr>
                        <td style="font-family:''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                          <!-- Inizio testo -->
                          <p>Gentile cliente, <br /> ti informiamo che non è stato possibile eseguire il rinnovo automatico del servizio @SERVICENAME@. <br />
                            <br /> Ti informiamo che non verranno eseguiti ulteriori tentativi di pagamento e che dovrai procedere manualmente al rinnovo, per evitare che il tuo servizio venga disconnesso. <br />
                            <br />
                          </p>
                          <p style="text-align: center;"></p>
                          <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tbody>
                              <tr>
                                <td>
                                  <table border="0" cellspacing="0" cellpadding="0" align="center">
                                    <tbody>
                                      <tr>
                                        <td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
                                          <a href="https://customerarea.aruba.it" target="_blank" title="" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">RINNOVA SUBITO</a>
                                        </td>
                                      </tr>
                                    </tbody>
                                  </table>
                                </td>
                              </tr>
                            </tbody>
                          </table>
                          <p></p>
                          <br>
                          <p>Ti consigliamo inoltre di controllare la configurazione del rinnovo automatico attraverso la tua <a href="https://customerarea.aruba.it">Area Clienti</a> o di verificare il metodo di pagamento associato al rinnovo automatico. </p>
                          <br />
                          <span style="font-size: 20px; color: #f86313; font-weight: bold;">Il Customer Care al tuo servizio</span>
                          <hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #ebebeb;">
                          <p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste direttamente al reparto di competenza.</p>
                          <!-- Fine Testo -->
                          <!-- signature -->
                          <div style="color: #666;font-size:13px;font-style:italic;">
                            <p>&nbsp;</p> _____________________________________________ <br>
                            <strong>Aruba S.p.A.</strong>
                            <br />
                            <strong>Servizio Server Dedicati ed Housing</strong>
                            <br />
                            <br />
                            <a href=''http://www.aruba.it''>http://www.aruba.it</a>
                            <br />
                            <a href=''http://serverdedicati.aruba.it/''>http://serverdedicati.aruba.it/</a>
                            <br />
                            <a href=''http://assistenza.aruba.it/''>http://assistenza.aruba.it/</a>
                            <br />
                            <a href=''http://guide.serverdedicati.aruba.it/''>http://guide.serverdedicati.aruba.it/</a>
                            <br /> _____________________________________________ </p>
                          </div>
                          <!-- # signature -->
                        </td>
                      </tr>
                    </tbody>
                  </table>
                </div>
                <!-- # Content -->
                <!-- Footer -->
                <div align="center">
                  <table border="0" cellpadding="0" cellspacing="0" style="width:450.0pt" width="600">
                    <tbody>
                      <tr>
                        <td style="padding:0; height:22.5px">
                          <p>&nbsp;</p>
                        </td>
                        <td style="padding:15px 0; text-align:center; font-size:12px; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                          <span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A. - P.I. 01573850516 - All rights reserved - </span>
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
	WHERE NotificationID =  @notificationID
		AND LanguageID = 1
		AND ChannelID = 1

END ELSE BEGIN
	PRINT '==> ERR: NotificationID for NotificationType 152 not found...'
END