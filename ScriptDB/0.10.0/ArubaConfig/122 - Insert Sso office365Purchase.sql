use ArubaConfig  

  if not exists (select 1 from SSODestinationServices where ServiceName='office365Purchase')
 insert into SSODestinationServices
  ([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
   [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
 values ('office365Purchase',1,'ARUBA',2,'Aruba','POST','https://cart.aruba.it/start/aruba/office365/it',null,null,null)  
 
if not exists (select 1 from SSODestinationParameters where ServiceName='office365Purchase' AND ParameterName='AuthenticationInfo')
 insert into SSODestinationParameters
  ([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[ParameterName],[ParameterValue]) 
 values ('office365Purchase',1,'ARUBA',2,'Aruba','AuthenticationInfo','%authenticationInfo%')