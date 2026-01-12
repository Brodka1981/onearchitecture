USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	DECLARE @serviceTypeID int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	-----------------------------------------------------------------------		
	---------------------- _______________________ --------------------------
	-----------------------------------------------------------------------		
	
	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=28)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (28, N'Test Voucher')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 28 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Test Voucher', 1, 2, 28, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 28 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END


	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATION')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ACTIVATION', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END

	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATIONUPGACC')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ACTIVATIONUPGACC', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ADDRESS')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ADDRESS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CITY')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'CITY', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'DATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EMAIL')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'EMAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FAX')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'FAX', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FIRSTNAME')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'FIRSTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FISCALCODE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'FISCALCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LASTNAME')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'LASTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MAILSUBJECT')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'MAILSUBJECT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MONTHS')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'MONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDETAILS')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ORDERDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	--
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PARTIALTOT')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'PARTIALTOT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PHONE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'PHONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
  	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PROVINCE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'PROVINCE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SERVERTYPE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'SERVERTYPE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
  	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTMONTHS')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'TOTMONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VATNUMBER')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'VATNUMBER', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END
	
  	--IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ZIPCODE')
	--BEGIN
	--	INSERT INTO [dbo].[Parameters]
	--	VALUES (@insertedNotificationId, N'ZIPCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	--END	

	declare @TemplateTitle nvarchar(max)
	set @TemplateTitle = 'Test Voucher @VOUCHERCODE@'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = '<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
<title>Promozione e-Commerce Advanced</title>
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

<!-- start link service -->
<tr>
	<td align="right" valign="middle" bgcolor="#F2F2F1" style="padding-top:5px; padding-bottom:5px; text-align: right;">
	<span style="font-family: Arial, Verdana, Geneva, sans-serif; font-size:11px; color: #666666; text-align: right;">
Scopri la promozione | <a href="http://newsletters.aruba.it/v.aspx?SI=5012248&E=a.desimone%40fastcode.it&S=1&N=823&ID=2530&NL=432" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 11px; color: #666666; text-decoration: underline;">Visualizza la versione web</a>
  </span>
 </td>
</tr>
<!-- end link service -->


<!--start inner part-->

    
<!--start header Aruba-->
<tr>
	<td>
	<table width="580" cellspacing="0" cellpadding="0" align="center">
	<tbody>
	<tr>
		<td width="295" align="left" bgcolor="#FFFFFF" height="70" valign="middle">
		<a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=http%3a%2f%2fwww.aruba.it%2fhome.aspx%3futm_campaign%3dpromo-ecomm-advanced%26utm_source%3ddem-w2115tA%26utm_medium%3ddem-interne%26utm_content%3dlogo%26pk_campaign%3ddem-interne" target="_blank" title="Aruba.it"><img border="0" src="http://newsletters.aruba.it/uploadedimages/dem_aruba_newlogo.gif" width="156" height="70" alt="Aruba.it" style="display:block; color: #EC6533; font-size: 24px; font-family: calibri, arial, verdana, sans-serif;" /></td>
          
		<td width="285" height="70" align="right" valign="middle"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="285" height="70" alt="" /></td>
    </tr>
    </tbody>
    </table>
    </td>
</tr>
<!--end header Aruba-->

    
<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px-->

    
<!--start main banner -->
 <tr>
 <td width="580" style="font-size: 0;"><a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=https%3a%2f%2fhosting.aruba.it%2fe-commerce%2fsiti-avanzati%2fadvanced-shop.aspx%3futm_campaign%3dpromo-ecomm-advanced%26utm_source%3ddem-w2115tA%26utm_medium%3ddem-interne%26utm_content%3dbanner%26pk_campaign%3ddem-interne" target="_blank"><img src="http://newsletters.aruba.it/uploadedimages/W2115_DEM_eCommerce_NO-CTA.jpg" width="580" height="450" alt="L''e-Commerce che volevi, al prezzo che vorresti" style="text-align: center; display:block; color: #EC6533; font-size: 24px; font-family: calibri, arial, verdana, sans-serif;" border="0" /></a></td>
 </tr>
<!--end main banner -->
    
   
<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px--> 

			<!--start main text block (post visual banner)-->
<tr>
	<td align="left" bgcolor="#FFFFFF" width="580"  style="font-family: calibri, arial, verdana, sans-serif; font-size: 16px; color: #333333; line-height: 20px; padding-left: 15px; padding-right: 15px; text-align: justify;">
<br />
    <span style="color: #333333; font-size: 20px; font-weight: normal; text-align: left;">
Un negozio online &egrave; una vetrina aperta sul mondo
    </span>
    <hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #EBEBEB;" />
Con e-Commerce di Aruba aprire e gestire un <strong>negozio virtuale</strong> diventa facile! Questo non solo perch&egrave; il software &egrave; molto intuitivo e <strong>facile</strong> da usare, ma anche perch&egrave; avrai sempre a tua disposizione decine di semplici <strong>guide</strong> che ti aiuteranno passo passo a creare il negozio che volevi, con:

<ul style="padding-left: 30px;">

	<li style="font-size: 14px; color: #EE6731;"><span style="font-size: 16px; color: #333333;">Ottimizzazione smartphone e tablet;</span></li>
	
	<li style="font-size: 14px; color: #EE6731;"><span style="font-size: 16px; color: #333333;">Pagamenti online con Paypal e GestPay;</span></li>
	
	<li style="font-size: 14px; color: #EE6731;"><span style="font-size: 16px; color: #333333;">Integrazione con Amazon ed eBay;</span></li>
	
	<li style="font-size: 14px; color: #EE6731;"><span style="font-size: 16px; color: #333333;">Ottimizzazione motori di ricerca (SEO Cockpit).</span></li>
		
</ul>

Inoltre fino al 15 Giugno potrai approfittare del <strong>70% di sconto</strong> su e-Commerce Advanced, che sar&agrave; tuo per soli <strong>99&euro;/anno +IVA</strong> (anzich&egrave; 360&euro;/anno +IVA).
	</td>
</tr>
<!--end main text block (post visual banner)-->


<!--start space 15-->
<tr>
	<td  height="15"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="15" alt=""/>&nbsp;</td>
</tr>
<!--end space-->	


<!--start regular CTA Button (Aruba)--> 
<tr>
	<td align="center" bgcolor="#FFFFFF">
	<table cellspacing="0" cellpadding="0" align="center">
		<tbody>
		<tr> 
          <td align="center" width="260" height="40" bgcolor="#EC6533" style="-webkit-border-radius: 5px; -moz-border-radius: 5px; border-radius: 5px; color: #FFFFFF; display: block; text-align: center;"><a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=https%3a%2f%2fhosting.aruba.it%2fe-commerce%2fsiti-avanzati%2fadvanced-shop.aspx%3futm_campaign%3dpromo-ecomm-advanced%26utm_source%3ddem-w2115tA%26utm_medium%3ddem-interne%26utm_content%3dcta%26pk_campaign%3ddem-interne" target="_blank" style="color: #FFFFFF; font-size:18px; font-weight: bold; font-family: calibri, arial, verdana, sans-serif; text-decoration: none; line-height:40px; width:100%; display:inline-block;">INIZIA DA QUI</a></td>
   		</tr>
		</tbody>
	</table>
	</td> 
</tr>
<!--start regular CTA Button (Aruba)-->


<!--start space 45-->
<tr>
	<td  height="45"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="45" alt=""/>&nbsp;</td>
</tr>
<!--end space-->	
 
 
<!--inizio footer-->       

<!--start separate 5px-->
<tr>
    <td width="580" height="5" bgcolor="#F2F2F1" style="font-size: 5px; line-height: 5px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="5" alt="" />&nbsp;</td>
</tr>
<!--end separate 5px--> 
    
<tr>
    <td>
    <!--start white footer-->
    	<table width="580" cellpadding="0" cellspacing="0" border="0" align="center" bgcolor="#FFFFFF">
    	<tbody>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
        
        <tr><!--start color separate -->
    		<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
    
    		<td bgcolor="#EC6533" width="550" height="1" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="550" height="1" alt=""/></td>
    
			<td bgcolor="#FFFFFF" width="15" style="font-size: 1px; line-height: 1px;"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
		</tr><!--end color separate -->
            
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>   
        
       	<tr>
			<td bgcolor="#FFFFFF"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td>
        	<td>
            <!--start icons group-->
            
            <table cellpadding="0" cellspacing="0" border="0">
    		<tbody>
    		<tr>
            	
                <td width="10" height="17"><a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=https%3a%2f%2fwww.facebook.com%2faruba.it" target="_blank" title="Aruba.it su Facebook"><img border="0" src="http://newsletters.aruba.it/uploadedimages/ico_fb_new.gif" width="10" height="17" alt="" style="display:block;"/></a></td>
                
				<td width="10" height="17"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                 
				<td width="17" height="17"><a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=http%3a%2f%2ftwitter.com%2f%23!%2farubait" target="_blank" title="Aruba.it su Twitter"><img border="0" src="http://newsletters.aruba.it/uploadedimages/ico_tw_new.gif" width="17" height="17" alt="" style="display:block;"/></a></td>

			    <td width="10" height="17"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="10" height="1" alt=""/></td>
                
				<td width="24" height="17"><a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=http%3a%2f%2fwww.youtube.com%2fuser%2fArubaWebTV" target="_blank" title="Aruba.it su YouTube"><img border="0" src="http://newsletters.aruba.it/uploadedimages/ico_yt_new.gif" width="24" height="17" alt="" style="display:block;"/></a></td>

				<td width="452" height="17"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="445" height="1" alt=""/></td>
    
				<td align="center" valign="middle"><a href="http://newsletters.aruba.it/members.aspx?Task=FF&SI=5012248&E=a.desimone%40fastcode.it&S=1&N=823&Format=HTML&NL=432&ID=2530" target="_blank" title="Invia a un amico"><img border="0" src="http://newsletters.aruba.it/uploadedimages/ico_ema_new.gif" width="27" height="17" alt="" style="display:block;"/></a></td>
                               
    		</tr>
    		</tbody>
    		</table>
            
            <!--end icons group-->
            </td> 
        	<td bgcolor="#FFFFFF"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="15" height="1" alt=""/></td> 
		</tr>
        
        <tr>
    		<td height="15" colspan="3" bgcolor="#FFFFFF"><img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="15" alt=""/></td>
    	</tr>
                
        </tbody>
    	</table>
    <!--end white footer-->
    </td>
    </tr>
    
<tr>
    <td  height="15" bgcolor="#F2F2F1">
     <img border="0" src="http://newsletters.aruba.it/uploadedimages/arubatrasp_01x01.gif" width="1" height="15" alt="" />
    </td>
    </tr>
    
<!--start footer notes-->
    <tr>
        <td bgcolor="#F2F2F1" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666; padding-left: 15px; padding-right: 15px; text-align: center;">
   Per ulteriori dettagli sui servizi consulta le <a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=http%3a%2f%2fguide.hosting.aruba.it%2fhome.aspx" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Guide on-line</b></a> e per l''inoltro di segnalazioni e richieste &egrave; a tua disposizione il servizio gratuito di <a href="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&SI=5012248&URL=http%3a%2f%2fassistenza.aruba.it" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;"><b>Assistenza Aruba</b></a>.
        <p style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #666666;">&copy; Aruba S.p.A. 2015 | Per non ricevere pi&ugrave; queste e-mail <a href="http://newsletters.aruba.it/members.aspx?Task=OO2&SI=5012248&E=a.desimone%40fastcode.it&S=1&NL=432&ID=2530" target="_blank" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #035791; text-decoration: underline;">clicca qui</a>.</p><br /></td>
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

<IMG SRC="http://newsletters.aruba.it/t.aspx?S=1&ID=2530&NL=432&N=823&Imp=True&SI=5012248"></IMG></body>
</html>


<!--
X-MailPersonHistoryID: 2530
X-MailPersonSubscriberID: 5012248
X-MailPersonEmail: a.desimone@fastcode.it
-->'

	-- Template
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent,
		       TemplateTitle = @TemplateTitle
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
	

GO	
COMMIT
GO
