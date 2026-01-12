
use [ArubaCommSys]

--  NEW LINK PRIVACY
-- ITA:
--http://hosting.aruba.it/documents/tc-files/it/8_informativaarubaspahostingcart.pdf
-- ENG:
--http://hosting.aruba.it/documents/tc-files/en/7_privacypolicyhostingcart.pdf
-- ESP:
--http://hosting.aruba.it/documents/tc-files/es/7_tratamientodelosdatospersonaleshostingcart.pdf

  declare @ContractID as integer
  declare @ContractCode as varchar(50)
  
  set @ContractCode='PRV-CONS'
  select  @ContractID = ContractID from [LEGL_Contracts] where [ContractCode]=@ContractCode
  if(@ContractID>0)
  begin
	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/it/8_informativaarubaspahostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'it'
 
 	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/en/7_privacypolicyhostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'en'

	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/es/7_tratamientodelosdatospersonaleshostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'es'
  end

  set @ContractCode='PRV-INFO'
  select  @ContractID = ContractID from [LEGL_Contracts] where [ContractCode]=@ContractCode
  if(@ContractID>0)
  begin
	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/it/8_informativaarubaspahostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'it'
 
 	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/en/7_privacypolicyhostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'en'

	update [LEGL_ContractContents]
	set [DownloadUrl]='http://hosting.aruba.it/documents/tc-files/es/7_tratamientodelosdatospersonaleshostingcart.pdf'
	where ContractID=@ContractID and [Version] = 1 and [Language] = 'es'
  end
