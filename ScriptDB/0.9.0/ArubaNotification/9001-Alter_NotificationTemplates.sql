SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]

	GO
	
	DECLARE @languageID_IT INT = (SELECT [LanguageID] FROM [dbo].[Languages] WHERE LOWER([IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID INT = (SELECT [ID] FROM [dbo].[DeliveryChannels] WHERE Name = N'Mail')
	
	DECLARE @existingCloudAccountNotificationId INT = (SELECT NotificationID 
														  FROM [dbo].[Notification]
														  WHERE NotificationTypeID = (SELECT NotificationTypeID 
																					  FROM [dbo].[NotificationTypes]
														  							  WHERE NotificationTypeDescription = N'Promotional Cloud Email Existing CloudAccount') AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	DECLARE @notExistingCloudAccountNotificationId INT = (SELECT NotificationID 
													   FROM [dbo].[Notification]
													   WHERE NotificationTypeID = (SELECT NotificationTypeID 
																				   FROM [dbo].[NotificationTypes]
																				   WHERE NotificationTypeDescription = N'Promotional Cloud Email Not Existing CloudAccount') AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)

	UPDATE [dbo].[NotificationTemplate]
	SET [TemplateContent] = '<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
<title>Backup e Monitoring per il tuo server dedicato</title>
</head>
	  
<body marginwidth="0" marginheight="0" leftmargin="0" topmargin="0" style= "background: #F2F2F1; font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 10px; color: #000000; text-align: center; width: 100% !important;">
	
<!-- start backgroud table-->
<table width="100%" border="0"  style="border-collapse: collapse;" cellspacing="0" cellpadding="0" bgcolor="#F2F2F1">
<tbody>
<tr>
<td>

<!-- start main table -->
<table width="580" border="0" align="center" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
<tbody>


<!--start inner part-->

<!--start header Aruba-->
<tr>
	<td>
	<table width="580" cellspacing="0" cellpadding="0" align="center">
	<tbody>
	<tr>
		<td width="295" align="left" bgcolor="#FFFFFF" height="70" valign="middle">
		<a href="http://www.aruba.it/home.aspx" target="_blank" title="Aruba.it"><img border="0" src="http://www.aruba.it/images/dem_aruba_newlogo.gif" width="150" height="70" alt="Aruba.it" style="display:block; color: #EC6533; font-size: 24px; font-family: calibri, arial, verdana, sans-serif;" /></a>
		</td>
          
		<td width="285" height="70" align="right" valign="middle"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="285" height="70" alt="" /></td>
    </tr>
    </tbody>
    </table>
    </td>
</tr>
<!--end header Aruba-->


<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px--> 
    
   
<!--start main block text-->
	<tr>
	<td align="left" bgcolor="#FFFFFF" width="580"  style="font-family: calibri, arial, verdana, sans-serif; font-size: 18px; color: #333333; line-height: 20px; padding-left: 15px; padding-right: 15px; text-align: justify;">
	<br />

Gentile Cliente,<br />
hai bisogno di un servizio di <strong>backup</strong> o <strong>monitoraggio</strong> per il tuo server dedicato?<br /><br />
Grazie al tuo account Aruba Cloud, potrai attivare i servizi di Backup e Monitoring anche sul tuo server dedicato direttamente dal tuo pannello di controllo Cloud.<br /><br />
Con il servizio di Cloud Backup potrai <strong>schedulare backup periodici</strong>, mentre con il servizio di Monitoring potrai controllare e monitorare tutti i servizi e le risorse del tuo server attraverso <strong>notifiche email o SMS</strong>.<br /><br />
Attivare i due servizi &egrave; semplice, ti baster&agrave; accedere al tuo <a href="https://admin.services.cloud.it" target="_blank" style="font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 18px; color: #505050; text-decoration: underline;">Pannello di Controllo Cloud</a>.<br /><br />
La sicurezza ed il monitoraggio del tuo server sono importanti per il tuo business. Attiva subito il Backup e Monitoring del tuo server dedicato.<br /><br />
	</td>
</tr>
<!--end main block text-->


<!--start regular CTA Button (Aruba)--> 
<tr>
	<td align="center" bgcolor="#FFFFFF">
	<table cellspacing="0" cellpadding="0" align="center">
		<tbody>
		<tr> 
          <td align="center" width="260" height="40" bgcolor="#EC6533" style="-webkit-border-radius: 5px; -moz-border-radius: 5px; border-radius: 5px; color: #FFFFFF; display: block; text-align: center;"><a href="https://admin.services.cloud.it" target="_blank" style="color: #FFFFFF; font-size:18px; font-weight: bold; font-family: calibri, arial, verdana, sans-serif; text-decoration: none; line-height:40px; width:100%; display:inline-block;">ATTIVA SUBITO</a></td>
   		</tr>
		</tbody>
	</table>
	</td> 
</tr>
<!--start regular CTA Button (Aruba)-->

<!--start space 15-->
    <tr>
    <td  height="15"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/>&nbsp;</td>
	</tr>
<!--end space-->   

<!--start main block text-->
	<tr>
	<td align="left" bgcolor="#FFFFFF" width="580"  style="font-family: calibri, arial, verdana, sans-serif; font-size: 14px; color: #333333; line-height: 20px; padding-left: 15px; padding-right: 15px; text-align: justify;">
	<br />
Se hai bisogno di maggiori dettagli sui servizi di Backup e Monitoring, puoi trovare molte utili informazioni all''interno delle nostre <a href="http://kb.cloud.it/home.aspx" target="_blank" style="font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 14px; color: #505050; text-decoration: underline;">Guide</a>.<br /><br />
	</td>
</tr>
<!--end main block text-->

<!--start space 45-->
    <tr>
    <td  height="45"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="45" alt=""/>&nbsp;</td>
	</tr>
<!--end space-->   



<!-- end inner part-->


<!--start footer aruba-->   

<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px-->  

	<tr>
    <td>
    <!--start white footer-->
    	<table width="580" cellpadding="0" cellspacing="0" border="0" align="center" bgcolor="#FFFFFF">
    	<tbody>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
        
        <tr><!--start color separate -->
    		<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
    
    		<td bgcolor="#EC6533" width="550" height="1" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="550" height="1" alt=""/></td>
    
			<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
		</tr><!--end color separate -->
            
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>   
        
       	<tr>
			<td bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
        	<td>
            <!--start icons group-->
            
            <table cellpadding="0" cellspacing="0" border="0">
    		<tbody>
    		<tr>
            	
                <td width="10" height="17"><a href="https://www.facebook.com/aruba.it" target="_blank" title="Aruba.it su Facebook"><img border="0" src="http://www.aruba.it/images/ico_fb_new.gif" width="10" height="17" alt="" style="display:block;" /></a></td>
                
				<td width="10" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                 
				<td width="17" height="17"><a href="http://twitter.com/#!/arubait" target="_blank" title="Aruba.it su Twitter"><img border="0" src="http://www.aruba.it/images/ico_tw_new.gif" width="17" height="17" alt="" style="display:block;" /></a></td>

			    <td width="10" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                
				<td width="24" height="17"><a href="http://www.youtube.com/user/ArubaWebTV" target="_blank" title="Aruba.it su YouTube"><img border="0" src="http://www.aruba.it/images/ico_yt_new.gif" width="24" height="17" alt="" style="display:block;" /></a></td>

				<td width="452" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="445" height="1" alt=""/></td>
                               
    		</tr>
    		</tbody>
    		</table>
            
            <!--end icons group-->
            </td> 
        	<td bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td> 
		</tr>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
                
        </tbody>
    	</table>
    <!--end white footer-->
    </td>
    </tr>

	
<!--start separate 15px-->
	<tr>
    <td width="580" height="15" bgcolor="#f2f2f1" style="font-size: 15px; line-height: 15px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt="" /></td>
    </tr>
<!--end separate 15px-->   


<!--start footer notes-->
    <tr>
        <td bgcolor="#F2F2F1" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666; padding-left: 15px; padding-right: 15px; text-align: center;">
   Per ulteriori dettagli sui servizi consulta le <a href="http://www.cloud.it/assistenza-clienti/risorse.aspx" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Guide on-line</b></a> e per l''inoltro di segnalazioni e richieste &egrave; a tua disposizione il servizio gratuito di <a href="http://www.cloud.it/assistenza-clienti.aspx" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Assistenza Aruba</b></a>.
        <br /><br />
   Se non desideri pi&ugrave; ricevere questo tipo di comunicazioni contattaci ai recapiti indicati al link <a href="http://www.aruba.it/informativa_arubaspa.pdf" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;">http://www.aruba.it/informativa_arubaspa.pdf</a>.
        <p style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666;">&copy; Aruba S.p.A. 2015 </p><br /></td>
	</tr>
<!--end footer notes-->
    
<!--end footer aruba-->  

	 
</tbody>
</table>
<!-- end main table -->

</td>
</tr>
</tbody>
</table>
<!-- end backgroud table-->
</body>
</html>'
	WHERE [NotificationID] = @existingCloudAccountNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID

	UPDATE [dbo].[NotificationTemplate]
	SET [TemplateContent] = '<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
<title>Backup e Monitoring per il tuo server dedicato</title>
</head>
	  
<body marginwidth="0" marginheight="0" leftmargin="0" topmargin="0" style= "background: #F2F2F1; font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 10px; color: #000000; text-align: center; width: 100% !important;">
	
<!-- start backgroud table-->
<table width="100%" border="0"  style="border-collapse: collapse;" cellspacing="0" cellpadding="0" bgcolor="#F2F2F1">
<tbody>
<tr>
<td>

<!-- start main table -->
<table width="580" border="0" align="center" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
<tbody>


<!--start inner part-->

<!--start header Aruba-->
<tr>
	<td>
	<table width="580" cellspacing="0" cellpadding="0" align="center">
	<tbody>
	<tr>
		<td width="295" align="left" bgcolor="#FFFFFF" height="70" valign="middle">
		<a href="http://www.aruba.it/home.aspx" target="_blank" title="Aruba.it"><img border="0" src="http://www.aruba.it/images/dem_aruba_newlogo.gif" width="150" height="70" alt="Aruba.it" style="display:block; color: #EC6533; font-size: 24px; font-family: calibri, arial, verdana, sans-serif;" /></a>
		</td>
          
		<td width="285" height="70" align="right" valign="middle"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="285" height="70" alt="" /></td>
    </tr>
    </tbody>
    </table>
    </td>
</tr>
<!--end header Aruba-->


<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px--> 
    
   
<!--start main block text-->
	<tr>
	<td align="left" bgcolor="#FFFFFF" width="580"  style="font-family: calibri, arial, verdana, sans-serif; font-size: 18px; color: #333333; line-height: 20px; padding-left: 15px; padding-right: 15px; text-align: justify;">
	<br />

Gentile Cliente,<br />
grazie per aver scelto un server dedicato Aruba!<br />
Hai gi&agrave; pensato a come mettere al sicuro e monitorare il tuo server?<br /><br />
Con il servizio di Cloud Backup potrai <strong>schedulare backup periodici del tuo server dedicato</strong>, mentre con il servizio di Monitoring potrai controllare e monitorare tutti i servizi e le risorse del tuo server attraverso <strong>notifiche email o SMS</strong>.<br /><br />
Solo per te che hai acquistato un nostro server dedicato <strong>in omaggio un voucher dal valore di 10&euro;</strong>.<br />
Accedi a Cloud.it, registrati e prova subito i servizi di Backup e di Monitoring usando il codice voucher.<br /><br />
Attivare i due servizi &egrave; semplice:
<ul>
<li style="font-size: 18px; color: #EE6731;"><span style="font-size: 18px; color: #333333;">Vai al sito <a href="https://carrello.cloud.it/it/acquista?RechargeViewType=voucher&utm_source=comser-sd&utm_medium=dem-comser&utm_campaign=acquisto-server" target="_blank" style="font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 18px; color: #505050; text-decoration: underline;">cloud.it</a></li>
<li style="font-size: 18px; color: #EE6731;"><span style="font-size: 18px; color: #333333;">Inserisci il codice voucher “<strong>OMOER3UZLM</strong>”;</li>
<li style="font-size: 18px; color: #EE6731;"><span style="font-size: 18px; color: #333333;">Iscriviti e crea un nuovo account Cloud;</li>
<li style="font-size: 18px; color: #EE6731;"><span style="font-size: 18px; color: #333333;">Accedi al <a href="https://admin.services.cloud.it" target="_blank" style="font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 18px; color: #505050; text-decoration: underline;">Pannello di Controllo</a></li>
<li style="font-size: 18px; color: #EE6731;"><span style="font-size: 18px; color: #333333;">E attiva i servizi di Backup e Monitoring.</li>
</ul>
La sicurezza ed il monitoraggio del tuo server sono importanti per il tuo business. Attiva subito il Backup e Monitoring del tuo server dedicato.<br /><br />
	</td>
</tr>
<!--end main block text-->


<!--start regular CTA Button (Aruba)--> 
<tr>
	<td align="center" bgcolor="#FFFFFF">
	<table cellspacing="0" cellpadding="0" align="center">
		<tbody>
		<tr> 
          <td align="center" width="260" height="40" bgcolor="#EC6533" style="-webkit-border-radius: 5px; -moz-border-radius: 5px; border-radius: 5px; color: #FFFFFF; display: block; text-align: center;"><a href="https://admin.services.cloud.it" target="_blank" style="color: #FFFFFF; font-size:18px; font-weight: bold; font-family: calibri, arial, verdana, sans-serif; text-decoration: none; line-height:40px; width:100%; display:inline-block;">ATTIVA SUBITO</a></td>
   		</tr>
		</tbody>
	</table>
	</td> 
</tr>
<!--start regular CTA Button (Aruba)-->


<!--start space 15-->
    <tr>
    <td  height="15"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/>&nbsp;</td>
	</tr>
<!--end space-->   


<!--start main block text-->
	<tr>
	<td align="left" bgcolor="#FFFFFF" width="580"  style="font-family: calibri, arial, verdana, sans-serif; font-size: 14px; color: #333333; line-height: 20px; padding-left: 15px; padding-right: 15px; text-align: justify;">
	<br />
Se hai bisogno di maggiori dettagli sui servizi di Backup e Monitoring, puoi trovare molte utili informazioni all''interno delle nostre <a href="http://kb.cloud.it/home.aspx" target="_blank" style="font-family: Calibri, Arial, Helvetica, sans-serif; font-size: 14px; color: #505050; text-decoration: underline;">Guide</a>.<br /><br />
	</td>
</tr>
<!--end main block text-->


<!--start space 45-->
    <tr>
    <td  height="45"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="45" alt=""/>&nbsp;</td>
	</tr>
<!--end space-->   



<!-- end inner part-->


<!--start footer aruba-->   

<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px-->  

	<tr>
    <td>
    <!--start white footer-->
    	<table width="580" cellpadding="0" cellspacing="0" border="0" align="center" bgcolor="#FFFFFF">
    	<tbody>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
        
        <tr><!--start color separate -->
    		<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
    
    		<td bgcolor="#EC6533" width="550" height="1" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="550" height="1" alt=""/></td>
    
			<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
		</tr><!--end color separate -->
            
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>   
        
       	<tr>
			<td bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
        	<td>
            <!--start icons group-->
            
            <table cellpadding="0" cellspacing="0" border="0">
    		<tbody>
    		<tr>
            	
                <td width="10" height="17"><a href="https://www.facebook.com/aruba.it" target="_blank" title="Aruba.it su Facebook"><img border="0" src="http://www.aruba.it/images/ico_fb_new.gif" width="10" height="17" alt="" style="display:block;" /></a></td>
                
				<td width="10" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                 
				<td width="17" height="17"><a href="http://twitter.com/#!/arubait" target="_blank" title="Aruba.it su Twitter"><img border="0" src="http://www.aruba.it/images/ico_tw_new.gif" width="17" height="17" alt="" style="display:block;" /></a></td>

			    <td width="10" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                
				<td width="24" height="17"><a href="http://www.youtube.com/user/ArubaWebTV" target="_blank" title="Aruba.it su YouTube"><img border="0" src="http://www.aruba.it/images/ico_yt_new.gif" width="24" height="17" alt="" style="display:block;" /></a></td>

				<td width="452" height="17"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="445" height="1" alt=""/></td>
    
                               
    		</tr>
    		</tbody>
    		</table>
            
            <!--end icons group-->
            </td> 
        	<td bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td> 
		</tr>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
                
        </tbody>
    	</table>
    <!--end white footer-->
    </td>
    </tr>

	
<!--start separate 15px-->
	<tr>
    <td width="580" height="15" bgcolor="#f2f2f1" style="font-size: 15px; line-height: 15px;"><img border="0" src="http://www.aruba.it/images/arubatrasp_01x01.gif" width="1" height="15" alt="" /></td>
    </tr>
<!--end separate 15px-->   


<!--start footer notes-->
    <tr>
        <td bgcolor="#F2F2F1" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666; padding-left: 15px; padding-right: 15px; text-align: center;">
   Per ulteriori dettagli sui servizi consulta le <a href="http://www.cloud.it/assistenza-clienti/risorse.aspx" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Guide on-line</b></a> e per l''inoltro di segnalazioni e richieste &egrave; a tua disposizione il servizio gratuito di <a href="http://www.cloud.it/assistenza-clienti.aspx" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Assistenza Aruba</b></a>.
        <br /><br />
   Se non desideri pi&ugrave; ricevere questo tipo di comunicazioni contattaci ai recapiti indicati al link <a href="http://www.aruba.it/informativa_arubaspa.pdf" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;">http://www.aruba.it/informativa_arubaspa.pdf</a>.
        <p style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666;">&copy; Aruba S.p.A. 2015 </p><br /></td>
	</tr>
<!--end footer notes-->
    
<!--end footer aruba-->  

	 
</tbody>
</table>
<!-- end main table -->

</td>
</tr>
</tbody>
</table>
<!-- end backgroud table-->
</body>
</html>'
	WHERE [NotificationID] = @notExistingCloudAccountNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID

COMMIT
GO