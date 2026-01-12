use ArubaCommSys

declare @ContractCode varchar(32)
declare @Text nvarchar(max)
declare @DownloadUrl nvarchar(1024)
declare @Version int
declare @Language varchar(2)
declare @ContractId int 

--SSL_CON
set @ContractCode = 'SSL_CON'
set @Text = 'I have read and accept the:<br/> <ul><li><a href="{0}" target="_blank">Terms and conditions for SSL services</a></li></ul>'
set @DownloadUrl = 'https://shop.actalis.com/store/medias/en-CondizioniFornitura-SSL-ACTALIS-OnLine-v.2.2.pdf?context=bWFzdGVyfGRvY3VtZW50c3w4MDc3MzJ8YXBwbGljYXRpb24vcGRmfGRvY3VtZW50cy9oZGEvaGRmLzkwNjE3ODI2MTgxNDIucGRmfDEyOWVmZDY0NzZmYzQ1ZWQwMzQxNzBjMzEwYjllOThhZDUzMmFlM2I2YWQ1OTBmOGNkYTk1MDljM2RkYzZlNzE&attachment=true'
set @Version = 1
set @Language = 'en'

select @ContractId = ContractID from LEGL_Contracts where ContractCode=@ContractCode

if not exists(select 1 from LEGL_ContractContents where ContractID = @ContractId and Language = 'en' )
begin

	INSERT INTO [dbo].[LEGL_ContractContents]
           ([ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (@ContractId
           ,@Version
           ,@Language
           ,@Text
           ,@DownloadUrl)

end



--SSL_VESS
set @ContractCode = 'SSL_VESS'
set @Text = 'I have read and expressly agree to the:<br/> <ul><li><a href="{0}" target="_blank">clauses of the terms and conditions for SSL services:</a></li></ul>'
set @DownloadUrl = 'https://shop.actalis.com/store/medias/en-Actalis-approvazione-specifica-di-clausole-vessatorie-SSL-2.2.pdf?context=bWFzdGVyfGRvY3VtZW50c3w3Mjc2OXxhcHBsaWNhdGlvbi9wZGZ8ZG9jdW1lbnRzL2gyMi9oMzUvOTA3ODM5NTA3NjYzOC5wZGZ8NjBjNzQ3NWJiNGI1ZWM1NDI0M2ZkNjFhNmRhYzQ5NTEwMmMwYThiY2FmOGViMzkwNmM2NjJjNzIzOWQzZmU2ZA&attachment=true'
set @Version = 1
set @Language = 'en'

select @ContractId = ContractID from LEGL_Contracts where ContractCode=@ContractCode

if not exists(select 1 from LEGL_ContractContents where ContractID = @ContractId and Language = 'en' )
begin

	INSERT INTO [dbo].[LEGL_ContractContents]
           ([ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (@ContractId
           ,@Version
           ,@Language
           ,@Text
           ,@DownloadUrl)

end

--SSL_INFO
set @ContractCode = 'SSL_INFO'
set @Text = '<a href="{0}" target="_blank">Pre-contractual information on the Consumer''s right of withdrawal</a>'
set @DownloadUrl = 'https://www.actalis.com/pre-contract-information.aspx'
set @Version = 1
set @Language = 'en'

select @ContractId = ContractID from LEGL_Contracts where ContractCode=@ContractCode

if not exists(select 1 from LEGL_ContractContents where ContractID = @ContractId and Language = 'en' )
begin

	INSERT INTO [dbo].[LEGL_ContractContents]
           ([ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (@ContractId
           ,@Version
           ,@Language
           ,@Text
           ,@DownloadUrl)

end