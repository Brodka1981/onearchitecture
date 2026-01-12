USE ArubaCommSys
GO
--Business
if exists(select * from  COMM_Products where ProductCode like 'MSO365-ESS' )
begin
 update COMM_Products  set name = 'Office 365 - Business Essentials', DisplayName = 'Office 365 - Business Essentials' where ProductCode like 'MSO365-ESS' 
end

