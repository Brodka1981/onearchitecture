USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

DECLARE @ContractCode VARCHAR(32) = 'CONN_CART_RECESS' 
DECLARE @Text NVARCHAR(MAX) = 'Dichiaro di aver preso visione dell''informativa contrattuale di diritto di recesso del consumatore di seguito indicata:<br/> <a href="{0}" target="_blank">Informativa precontrattuale sul diritto di recesso del Consumatore</a>'
DECLARE @DownloadUrl NVARCHAR(128) = 'https://fibra.aruba.it/documents/tc-files/it/05_informativa_diritto_recesso_fibra.aspx'
DECLARE @Version INT = 1
DECLARE @Language VARCHAR(2) = 'it'

DECLARE @CompanyId INT = (SELECT SubjectId FROM CUST_Subjects WHERE SubjectCode = 'ARUBA')
DECLARE @ContractId INT = (SELECT ContractID FROM LEGL_Contracts WHERE ContractCode = @ContractCode)
DECLARE @ContractContentId INT = (SELECT ContractContentId FROM LEGL_ContractContents WHERE ContractID = @ContractId AND [Version] = @Version AND [Language] = @Language)

IF @ContractId IS NULL
BEGIN

      INSERT INTO LEGL_Contracts(ContractCode, CompanyID, [Disabled])
      VALUES (@ContractCode, @CompanyId, 0)

	SET @ContractId = SCOPE_IDENTITY()

END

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