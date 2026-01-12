/* UPDATE LINK CONTRATTO FORNITURA */

UPDATE LEGL_ContractContents SET DownloadUrl = 'https://www.cloud.it/documents/tc-files/1_condizionifornituraserviziarubacloud.aspx'
WHERE ContractContentId = (
	SELECT ContractContentId
	FROM [ArubaCommSys].[dbo].[LEGL_Contracts]
		INNER JOIN LEGL_ContractContents on LEGL_ContractContents.ContractID = [LEGL_Contracts].ContractID 
	WHERE ContractCode = 'SD-GENR'
		AND [Version] = 1
		AND [Language] = 'it'
)

UPDATE LEGL_ContractContents SET DownloadUrl = 'https://www.arubacloud.com/documents/tc-files/en/1_termsandconditionsprovisionarubacloud.aspx'
WHERE ContractContentId = (
	SELECT ContractContentId
	FROM [ArubaCommSys].[dbo].[LEGL_Contracts]
		INNER JOIN LEGL_ContractContents on LEGL_ContractContents.ContractID = [LEGL_Contracts].ContractID 
	WHERE ContractCode = 'SD-GENR'
		AND [Version] = 1
		AND [Language] = 'en'
)

UPDATE LEGL_ContractContents SET DownloadUrl = 'https://www.cloud.it/documents/tc-files/13_accettazione-specifica-di-clausole-server-dedic.aspx'
WHERE ContractContentId = (
	SELECT ContractContentId
	FROM [ArubaCommSys].[dbo].[LEGL_Contracts]
		INNER JOIN LEGL_ContractContents on LEGL_ContractContents.ContractID = [LEGL_Contracts].ContractID 
	WHERE ContractCode = 'SD-VESS'
		AND [Version] = 1
		AND [Language] = 'it'
)

UPDATE LEGL_ContractContents SET DownloadUrl = 'https://www.arubacloud.com/documents/tc-files/en/14_accettazionespecifica.aspx'
WHERE ContractContentId = (
	SELECT ContractContentId
	FROM [ArubaCommSys].[dbo].[LEGL_Contracts]
		INNER JOIN LEGL_ContractContents on LEGL_ContractContents.ContractID = [LEGL_Contracts].ContractID 
	WHERE ContractCode = 'SD-VESS'
		AND [Version] = 1
		AND [Language] = 'en'
)