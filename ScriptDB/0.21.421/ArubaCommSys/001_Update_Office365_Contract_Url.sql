USE [ArubaCommSys]
GO

UPDATE LEGL_ContractContents
   SET DownloadUrl = 'https://office365.aruba.it/documents/tc-files/it/05_MicrosoftCloudAgreement.aspx'
 WHERE ContractID = (SELECT ContractID FROM LEGL_Contracts WHERE ContractCode = 'MSO365-MSCLOUD')
GO


