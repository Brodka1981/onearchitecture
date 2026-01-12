use ArubaNotification

declare @NotificationTypeId int = 81
declare @LanguageIsoCode varchar(8) = 'it'
declare @ChannelId int = 1
declare @TemplateTitle nvarchar(1000) = 'Password Aruba Cloud - Pannello di Gestione'
declare @TemplateContent nvarchar(max) = '<p>&nbsp;</p>
<!-- Newsletter -->
<div style="width: 100%; border: 0; background-color: #f2f2f1;">
   <!-- -->
   <div style="color: #222; font-size: 16px; text-align: center; border: 0; font-family: Segoe, Segoe UI, Verdana, sans-serif;">
      <!-- Newsletter -->
      <table border="0" width="600" cellspacing="0" cellpadding="0" align="center">
         <tbody>
            <tr>
               <td>
                  <!-- Header -->
                  <div align="center">
                     <table class="MsoNormalTable" style="width: 600px;" border="0" cellspacing="0" cellpadding="0">
                        <tbody>
                           <tr>
                              <td style="padding: 0px 0px; text-align: center;"><a class="logo-link" href="@COMPANY_MAIN_WEBSITE@"> <img src="https://www.cloud.it/images/companylogo.aspx" alt="Cloud Aruba" width="160px" /> </a></td>
                              <td style="padding: 15px 0;">&nbsp;</td>
                           </tr>
                        </tbody>
                     </table>
                  </div>
                  <!-- # Header --> <!-- Content page -->
                  <div align="center">
                     <table style="background-color: #fff; width: 600px; margin: 0 auto; text-align: left; border: 1px solid #dfdfdf; padding: 20px;">
                        <tbody>
                           <tr>
                              <td style="font-family: Segoe, Segoe UI, Verdana, sans-serif;">
                                 <!-- -->
                                 <p>Gentile Cliente, <br />abbiamo ricevuto una richiesta di reset della password associata a questo indirizzo email.</p>
                                 <p>Se hai fatto tu la richiesta ti preghiamo di eseguire la <strong><a href="@COMPANY_CHANGE_PASSWORD_WITH_RESET_CODE_URL@">procedura di reset password</a></strong><span style="color: #0000ff;">,&nbsp;</span>utilizzando il seguente codice <strong>@PASSWORD_RESETCODE@</strong>.</p>
                                 <p>Ti ricordiamo che il codice di reset password &egrave; valido per @RESETCODE_VALIDITY@ ore.</p>
                                 <!-- -->
                                 <p>Se non hai richiesto tu il reset della password ti preghiamo di contattare l&rsquo;assistenza.</p>
                                 <hr />
                                 <div style="color: #000; font-size: 14px;">
                                    <p>Puoi controllare in ogni momento lo stato dei tuoi ordini ed il credito residuo accedendo all''Area Clienti</p>
                                    <table border="0" width="100%" cellspacing="0" cellpadding="0">
                                       <tbody>
                                          <tr>
                                             <td>
                                                <table border="0" cellspacing="0" cellpadding="0" align="center">
                                                   <tbody>
                                                      <tr>
                                                         <td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313"><a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@CUSTOMER_AREA_LINK@" target="_blank" rel="noopener">AREA CLIENTI</a></td>
                                                      </tr>
                                                   </tbody>
                                                </table>
                                             </td>
                                          </tr>
                                       </tbody>
                                    </table>
                                 </div>
                                 <!-- signature -->
                                 <div style="color: #666; font-size: 13px; font-style: italic;">@COMPANY_SIGNATURE@</div>
                                 <!-- # signature -->
                              </td>
                           </tr>
                        </tbody>
                     </table>
                  </div>
                  <!-- # Content --> <!-- Footer -->
                  <div align="center">
                     <table class="MsoNormalTable" style="width: 450.0pt;" border="0" width="600" cellspacing="0" cellpadding="0">
                        <tbody>
                           <tr>
                              <td style="padding: 0; height: 22.5px;">
                                 <p>&nbsp;</p>
                              </td>
                           </tr>
                           <tr>
                              <td style="padding: 15px 0; text-align: center; font-size: 12px; font-family: Segoe, Segoe UI, Verdana, sans-serif;"><br />Copyright &copy;2020 Aruba S.p.A.- P.I. 01573850516 - All rights reserved -</td>
                           </tr>
                           <tr>
                              <td style="padding: 0; height: 22.5px;">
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
</div>'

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


--Parameters
declare @ParameterName nvarchar(50)

--Insert
set @ParameterName = 'PASSWORD_RESETCODE'
if not exists (select 1 from Parameters where NotificationID = @NotificationID and ParameterName = @ParameterName)
begin
	INSERT INTO [dbo].[Parameters]
			   ([NotificationID],[ParameterName],[ParameterTypeID],[IsMandatory],[CreatedOnUtc],[CreatedBy])
		 VALUES
			   (@NotificationID,@ParameterName,1,1,GETUTCDATE(),'system')
end 

set @ParameterName = 'COMPANY_CHANGE_PASSWORD_WITH_RESET_CODE_URL'
if not exists (select 1 from Parameters where NotificationID = @NotificationID and ParameterName = @ParameterName)
begin
	INSERT INTO [dbo].[Parameters]
			   ([NotificationID],[ParameterName],[ParameterTypeID],[IsMandatory],[CreatedOnUtc],[CreatedBy])
		 VALUES
			   (@NotificationID,@ParameterName,1,0,GETUTCDATE(),'system')
end 

set @ParameterName = 'RESETCODE_VALIDITY'
if not exists (select 1 from Parameters where NotificationID = @NotificationID and ParameterName = @ParameterName)
begin
	INSERT INTO [dbo].[Parameters]
			   ([NotificationID],[ParameterName],[ParameterTypeID],[IsMandatory],[CreatedOnUtc],[CreatedBy])
		 VALUES
			   (@NotificationID,@ParameterName,1,1,GETUTCDATE(),'system')
end 

--Delete
delete NotificationEventParameters where NotificationId=@NotificationId and ParameterName = 'CLOUDPASSWORD'
delete Parameters where NotificationId=@NotificationId and ParameterName = 'CLOUDPASSWORD'

delete NotificationEventParameters where NotificationId=@NotificationId and ParameterName = 'COMPANY_TECH_PANEL_URL'
delete Parameters where NotificationId=@NotificationId and ParameterName = 'COMPANY_TECH_PANEL_URL'

--Update Fix
Update Parameters
   set IsMandatory = 0
 where NotificationID = @NotificationID 
   and ParameterName = 'COMPANY_CHANGE_PASSWORD_WITH_RESET_CODE_URL'