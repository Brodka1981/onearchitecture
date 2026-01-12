USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DECLARE @ContractCode VARCHAR(32) = 'CONN_FIBRA_CGC' 
DECLARE @DownloadUrl NVARCHAR(128) = 'https://fibra.aruba.it/documents/tc-files/it/162_condizioni_fornitura_servizi_connettivita_v3_1.aspx'
DECLARE @Version INT = 3
DECLARE @Language VARCHAR(2) = 'it'

DECLARE @ContractId INT = (SELECT ContractID FROM LEGL_Contracts WHERE ContractCode = @ContractCode)
DECLARE @ContractContentId INT = (SELECT ContractContentId FROM LEGL_ContractContents WHERE ContractID = @ContractId AND [Version] = @Version AND [Language] = @Language)


IF @ContractContentId IS NULL
BEGIN

      DECLARE @Text NVARCHAR(MAX) = (SELECT [Text] FROM LEGL_ContractContents WHERE ContractID = @ContractId AND [Version] = @Version - 1 AND [Language] = @Language)

      INSERT INTO LEGL_ContractContents(ContractID, [Version], [Language], [Text], DownloadUrl)
      VALUES (@ContractId, @Version, @Language, @Text, @DownloadUrl)

END
ELSE
BEGIN

      UPDATE LEGL_ContractContents
      SET DownloadUrl = @DownloadUrl
      WHERE ContractContentID = @ContractContentId

END