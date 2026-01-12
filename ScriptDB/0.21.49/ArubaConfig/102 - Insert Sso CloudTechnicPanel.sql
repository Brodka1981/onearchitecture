use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='cloudTechnicPanelOtpActive')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('cloudTechnicPanelOtpActive',1,'ARUBA',2,'Aruba','GET','',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'cloudTechnicPanelOtpActive'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'GET'
      ,[DestinationUrl] = ''
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'cloudTechnicPanelOtpActive'
      
  if not exists (select 1 from SSODestinationServices where ServiceName='cloudTechnicPanelOtpInactive')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('cloudTechnicPanelOtpInactive',1,'ARUBA',2,'Aruba','POST','',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
	SET [ServiceName] = 'cloudTechnicPanelOtpInactive'
      ,[CompanyID] = 1
      ,[CompanyCode] = 'ARUBA'
      ,[BrandID] = 2
      ,[BrandCode] = 'Aruba'
      ,[DestinationHttpMethod] = 'POST'
      ,[DestinationUrl] = ''
      ,[RequiredBrandCodes] = null
      ,[RequiredSubjectTypes] = null
      ,[RequiredRoles] = null
	where ServiceName = 'cloudTechnicPanelOtpInactive'
	