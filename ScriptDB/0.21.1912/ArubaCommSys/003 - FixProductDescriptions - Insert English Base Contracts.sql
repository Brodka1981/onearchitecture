USE ArubaCommSys
GO

Declare @SDContr int
Declare @SDVESSContr int

select @SDContr = ContractID from LEGL_Contracts where ContractCode = 'SD-GENR'
select @SDVESSContr = ContractID from LEGL_Contracts where ContractCode = 'SD-VESS'

IF NOT EXISTS(select 1 from LEGL_ContractContents where ContractID = @SDContr and language = 'en' and Version = 1)
BEGIN
	insert into LEGL_ContractContents(ContractID, Version, Language, Text, DownloadUrl) 
	VALUES(@SDContr, 1, 'en', 'I declare that I have read and accept the terms and conditions set out below: <br/> <ul><li><a href="{0}" target="_blank">Conditions for the provision of Data Centre Services</a></li></ul>', 'https://serverdedicati.aruba.it/en/contratti/condizionifornitura')
END

IF NOT EXISTS(select 1 from LEGL_ContractContents where ContractID = @SDVESSContr and language = 'en' and Version = 1)
BEGIN
	insert into LEGL_ContractContents(ContractID, Version, Language, Text, DownloadUrl) 
	VALUES(@SDVESSContr, 1, 'en', 'I declare that I have specifically read and accept the clauses set out below: <br/> <ul><li><a href="{0}" target="_blank">Specific approval of certain clauses of Conditions for the provision of Data Centre Services</a></li></ul>', 'https://serverdedicati.aruba.it/en/contratti/accettazionespecifica')
END
GO