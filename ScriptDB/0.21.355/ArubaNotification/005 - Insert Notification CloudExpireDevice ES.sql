USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
     
    DECLARE @modifiedBy nvarchar(50)
    DECLARE @notificationTypeId int
    DECLARE @defaultSender VARCHAR(255)     
    DECLARE @LanguageCode VARCHAR(2) 
    DECLARE @NotificationName NVARCHAR(250)
    DECLARE @TemplateTitle NVARCHAR(1000)
    declare @TemplateContent nvarchar(max)
    DECLARE @insertedNotificationId int
    DECLARE @insertedParameterTypeID_string int
    DECLARE @insertedParameterTypeID_datetime int
    DECLARE @insertedParameterTypeID_int int
    DECLARE @insertedParameterTypeID_section int
    DECLARE @ParameterName NVARCHAR(50)
    DECLARE @ParameterTypeId int
    DECLARE @ParameterIsMandatory bit     
	 
    --Parameters
    SET @modifiedBy = N'system'
    SET @defaultSender = N'Aruba <comunicazioni@staff.aruba.it>'
    SET @notificationTypeId = 145
    SET @NotificationName = 'Cloud Expire Device'
    SET @LanguageCode = 'es'
    SET @TemplateTitle = 'Aviso de caducidad del método de pago registrado @DEVICE_MASKED_TOKEN@'
    SET @TemplateContent = '
<!DOCTYPE html>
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

																							<p>Estimado Cliente:<br>

																						 Te informamos que el siguiente método de pago que resulta registrado caducará en los próximos dos meses.</p>
																							<table style="background-color:#fff; width: 600px; margin: 0 auto;	text-align: left; border:0; padding: 20px; border: 1px solid #dfdfdf;">
																							  <tbody>
																							   <tr>
																							     <td>Tipo:</td>
																							     <td><strong>{DEVICE_TYPE_SECTION=1}Tarjeta de crédito {/DEVICE_TYPE_SECTION}{DEVICE_TYPE_SECTION=2}PayPal {/DEVICE_TYPE_SECTION}{DEVICE_TYPE_SECTION=3}Ingenico {/DEVICE_TYPE_SECTION}</strong></td>
																						       </tr>
																						       <tr>
																							     <td>Número:</td>
																							     <td><strong>@DEVICE_MASKED_TOKEN@</strong></td>
																						       </tr>
																						       <tr>
																							     <td>Vencimiento:</td>
																							     <td><strong>@DEVICE_EXPIRE_DATE@</strong></td>
																						       </tr>
																						      </tbody>
																						     </table>
																							<p>Te recordamos que, para efectuar recargas automáticas con métodos de pago registrados, es necesario tener al menos un método de pago registrado válido, como tarjeta de crédito o PayPal.</p>
																							<p>Para gestionar los métodos de pago registrados e introducir una nueva tarjeta de crédito o una cuenta de PayPal, accede a tu Área Clientes y dirígete a la sección Métodos de Pago (los encontrarás en el menú desplegable en la parte superior derecha, en correspondencia con tu nombre de usuario).</p>
																							<p>&nbsp;</p>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La Asistencia Clientes Cloud, a tu servicio</h3>
																									<p>Ingresando con el nombre de usuario y contraseña Aruba, podrás abrir un ticket en cualquier momento y enviar tus solicitudes técnicas directamente al departamento competente.</p>
																							</div>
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
                                                                                    <span>Copyright ©2018 Aruba S.p.A.- P.I. 01573850516 - Todos los derechos reservados </span></td>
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
 
    DECLARE @languageID int
    SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)
         
    -- (1 -> MAIL - 2 -> SMS)
    DECLARE @mailDeliveryChannelID int
    SET @mailDeliveryChannelID = 1
     
    SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
    SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')    
    SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')  
 
    -- (ARUBA)
    DECLARE @companyId int
    SET @companyId = 1
 
    -- (ARUBA)
    DECLARE @brandId int
    SET @brandId = 2
     
    -- Notification
    IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
    BEGIN
        INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
        VALUES (@NotificationName, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
        SET @insertedNotificationId = SCOPE_IDENTITY()
    END
    ELSE
    BEGIN
        SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
         
        UPDATE [dbo].[Notification]
        SET [DefaultSender] = @defaultSender
        WHERE [NotificationID] = @insertedNotificationId
    END
     
    -- Parameters
	
	--DEVICE_MASKED_TOKEN
    SET @ParameterName = 'DEVICE_MASKED_TOKEN'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	--DEVICE_TYPE
    SET @ParameterName = 'DEVICE_TYPE_SECTION'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	--DEVICE_TYPE
    SET @ParameterName = 'DEVICE_EXPIRE_DATE'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END

	--DEVICE_EXPIRE_DATE_EN
    SET @ParameterName = 'DEVICE_EXPIRE_DATE_EN'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END

	--COMPANY_SIGNATURE
    SET @ParameterName = 'COMPANY_SIGNATURE'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END

	--COMPANY_SIGNATURE
    SET @ParameterName = 'COMPANY_MAIN_WEBSITE'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
 
    ----------------------------------------------------
    -------------------- MAIL --------------------------
    ----------------------------------------------------
 
    IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID AND [ChannelID] =  @mailDeliveryChannelID)
    BEGIN
        INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
        VALUES (@insertedNotificationId, @languageID, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
    END
    ELSE
    BEGIN      
        UPDATE NotificationTemplate
           SET TemplateContent = @TemplateContent,
               TemplateTitle = @TemplateTitle,
               MailFormat = 'Html'
         WHERE [NotificationID] = @insertedNotificationId 
           AND [LanguageID] = @languageID
           AND [ChannelID] =  @mailDeliveryChannelID
    END
GO  
COMMIT
GO