  Use ArubaCommSys
  GO

  DECLARE @ContractId int

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_CON'

  IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_ContractContents] where ContractID = @ContractId and Version = 1 and Language = 'it')
  BEGIN
		INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents] (ContractID, Version, Language, Text, DownloadUrl)
		VALUES
		(@ContractId, 1, 'it', 'Dichiaro di aver preso visione e di accettare le condizioni di contratto di seguito indicate:<br/> <ul><li><a href="{0}" target="_blank">Condizioni di fornitura dei servizi SSL</a></li></ul>', 'https://shop.actalis.com/store/medias/Condizioni-Fornitura-SSL-ACTALIS-OnLine-v.2.2-1-.pdf?context=bWFzdGVyfGRvY3VtZW50c3w5MTMzNjN8YXBwbGljYXRpb24vcGRmfGRvY3VtZW50cy9oM2UvaDMwLzkwNjE3ODI4MTQ3NTAucGRmfGJhYjhhNmExNjY2ZTJmOTQ4NjI2MGVhNjlhYjdmYTVjZDk3MTMxOTc1YTA1M2I4YzAwMmNhOGMyZmNiNjg1NDA&attachment=true')
  END

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_VESS'

  IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_ContractContents] where ContractID = @ContractId and Version = 1 and Language = 'it')
  BEGIN
		INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents] (ContractID, Version, Language, Text, DownloadUrl)
		VALUES
		(@ContractId, 1, 'it', 'Dichiaro di aver preso specifica visione e di accettare espressamente le clausole di seguito indicate:<br/> <ul><li><a href="{0}" target="_blank">Clausole delle Condizioni di fornitura dei servizi SSL</a></li></ul>', 'https://shop.actalis.com/store/medias/Actalis-approvazione-specifica-di-clausole-vessatorie-SSL-v.2.2.pdf?context=bWFzdGVyfGRvY3VtZW50c3w3MjMwM3xhcHBsaWNhdGlvbi9wZGZ8ZG9jdW1lbnRzL2hkMC9oNmMvOTA3ODM5NTEwOTQwNi5wZGZ8M2NiMjU2ZDM2MTIzYjFmNzJmMWZjMzE5ZmY0ZGM2YThmMDFkZjlmMzM0YTViZTMxNzI3YWUwOTBlMjVkYzlmMg&attachment=true')
  END

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_INFO'

  IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_ContractContents] where ContractID = @ContractId and Version = 1 and Language = 'it')
  BEGIN
		INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents] (ContractID, Version, Language, Text, DownloadUrl)
		VALUES
		(@ContractId, 1, 'it', '<a href="{0}" target="_blank">Informativa precontrattuale sul diritto di recesso del Consumatore</a>', 'https://www.actalis.com/it/informazioni-precontrattuali.aspx')
  END
  
  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SD-GENR'

  UPDATE [LEGL_ContractContents] set Text = 'Dichiaro di aver preso visione e di accettare le condizioni di contratto di seguito indicate: <br/> <ul><li><a href="{0}" target="_blank">Condizioni di fornitura dei Servizi di Data Center</a></li></ul>' where ContractID = @ContractId

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SD-VESS'

  UPDATE [LEGL_ContractContents] set Text = 'Dichiaro di aver preso specifica visione e di accettare espressamente le clausole di seguito indicate: <br/> <ul><li><a href="{0}" target="_blank">Approvazione specifica di alcune clausole delle Condizioni di fornitura dei servizi di Data Center</a></li></ul>' where ContractID = @ContractId

  GO