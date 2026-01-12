use ArubaConfig  

if not exists (select 1 from SSODestinationServices where ServiceName='pay_order_sso_crypt')
    insert into SSODestinationServices
        ([ServiceName],[CompanyID],[CompanyCode],[BrandID],[BrandCode],[DestinationHttpMethod],
         [DestinationUrl],[RequiredBrandCodes],[RequiredSubjectTypes],[RequiredRoles]) 
    values ('pay_order_sso_crypt',1,'ARUBA',2,'Aruba','GET','https://pagamenti.aruba.it/Home/Default.aspx?enc=1&Lang=IT&Crypt=%Crypt%',null,null,null)