USE ArubaCommSys

declare @language varchar(2)
declare @contractCode varchar(32)
declare @contractId int
declare @url nvarchar(1024)

--SD-GENR it
SET @language = 'it'
SET @contractCode = 'SD-GENR'
set @url = 'https://www.cloud.it/doc/jcr:ef2068f1-2d63-427a-b688-41292600ddea/lang:it/IT_Condizioni-Fornitura-Servizi-Aruba-Cloud-e-Data-Center.pdf'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

update LEGL_ContractContents 
   set DownloadUrl = @url
 where ContractID = @contractId and Language = @language and Version=1

 --SD-GENR en
SET @language = 'en'
SET @contractCode = 'SD-GENR'
set @url = 'https://www.arubacloud.com/doc/jcr:ef2068f1-2d63-427a-b688-41292600ddea/lang:en/EN_T&C_Supply-Services-Aruba-Cloud-and-Data-Center.pdf'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

update LEGL_ContractContents 
   set DownloadUrl = @url
 where ContractID = @contractId and Language = @language and Version=1


--SD-VESS it
SET @language = 'it'
SET @contractCode = 'SD-VESS'
set @url = 'https://www.cloud.it/doc/jcr:41e8e529-26eb-4ab8-9791-1072ac923923/lang:it/Accettazione-specifica-di-clausole.pdf'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

update LEGL_ContractContents 
   set DownloadUrl = @url
 where ContractID = @contractId and Language = @language and Version=1

--SD-VESS en
SET @language = 'en'
SET @contractCode = 'SD-VESS'
set @url = 'https://www.arubacloud.com/doc/jcr:41e8e529-26eb-4ab8-9791-1072ac923923/lang:en/EN_Accettazione-specifica-di-clausole.pdf'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

update LEGL_ContractContents 
   set DownloadUrl = @url
 where ContractID = @contractId and Language = @language and Version=1


--CART_RECESS_SD it
SET @language = 'it'
SET @contractCode = 'CART_RECESS_SD'
set @url = 'https://www.aruba.it/informazioni-precontrattuali/cloud.aspx'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

update LEGL_ContractContents 
   set DownloadUrl = @url
 where ContractID = @contractId and Language = @language and Version=1


--CART_RECESS_SD en
SET @language = 'en'
SET @contractCode = 'CART_RECESS_SD'
set @url = 'https://www.aruba.it/en/pre-contractual-information/cloud.aspx'

select @contractId = ContractId from [LEGL_Contracts] where ContractCode = @contractCode

if not exists (select 1 from LEGL_ContractContents where ContractID = @contractId and Language = @language and Version=1 )
begin
	
    INSERT INTO [dbo].[LEGL_ContractContents]
           ([ContractID],[Version],[Language],[Text],[DownloadUrl])
     VALUES
           (@contractId ,1
           ,@language
           ,'<a href="{0}" target="_blank">Pre-contractual disclosure regarding the Consumer''s right to withdraw</a>'
           ,@url)
end
else
begin
    update LEGL_ContractContents 
       set DownloadUrl = @url
     where ContractID = @contractId and Language = @language and Version=1
end




 
 