USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DECLARE @ContractCode VARCHAR(32) = 'CONN_FIBRA_VESS' 
DECLARE @Text NVARCHAR(MAX) = 'Dichiaro di aver preso specifica visione e di accettare espressamente le clausole di seguito indicate:<br/> <a href="{0}" target="_blank">Approvazione specifica clausole delle Condizioni di fornitura dei servizi di Connettività</a>'
DECLARE @DownloadUrl NVARCHAR(128) = 'https://fibra.aruba.it/documents/tc-files/it/90_clausole_servizi_connettivita.aspx'
DECLARE @Version INT = 2
DECLARE @Language VARCHAR(2) = 'it'

DECLARE @ContractId INT = (SELECT ContractID FROM LEGL_Contracts WHERE ContractCode = @ContractCode)
DECLARE @ContractContentId INT = (SELECT ContractContentId FROM LEGL_ContractContents WHERE ContractID = @ContractId AND [Version] = @Version AND [Language] = @Language)


IF @ContractContentId IS NULL
BEGIN

      INSERT INTO LEGL_ContractContents(ContractID, [Version], [Language], [Text], DownloadUrl)
      VALUES (@ContractId, @Version, @Language, @Text, @DownloadUrl)

END
ELSE
BEGIN

      UPDATE LEGL_ContractContents
      SET [Text] = @Text, DownloadUrl = @DownloadUrl
      WHERE ContractContentID = @ContractContentId

END