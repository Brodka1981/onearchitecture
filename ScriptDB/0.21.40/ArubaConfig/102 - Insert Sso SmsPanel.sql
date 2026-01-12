use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='smsPanel')
	insert into SSODestinationServices
		([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
		 [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
	values ('smsPanel',1,'ARUBA',2,'Aruba','GET','https://%host%/API/v1.0/REST/login?username=%usernameSMS%&password=%passwordSMS%',null,null,null)	 
	else
	UPDATE [dbo].SSODestinationServices
		SET [ServiceName] = 'smsPanel'
	      ,[CompanyID] = 1
	      ,[CompanyCode] = 'ARUBA'
	      ,[BrandID] = 2
	      ,[BrandCode] = 'Aruba'
	      ,[DestinationHttpMethod] = 'GET'
	      ,[DestinationUrl] = 'https://%host%/API/v1.0/REST/login?username=%usernameSMS%&password=%passwordSMS%'
	      ,[RequiredBrandCodes] = null
	      ,[RequiredSubjectTypes] = null
	      ,[RequiredRoles] = null
	where ServiceName = 'smsPanel'