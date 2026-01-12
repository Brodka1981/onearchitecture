/****** Script for SelectTopNRows command from SSMS  ******/
USE [ArubaCommSys]

declare @MaxSMS_CGC INT = (
SELECT max([Version])
  FROM [ArubaCommSys].[dbo].[LEGL_ContractContents] cc
    inner join [dbo].[LEGL_Contracts] con on cc.[ContractID] = con.[ContractID]
	where con.[ContractCode] = 'SMS_CGC')

declare @MaxSMS_VESS INT = (
SELECT max([Version])
  FROM [ArubaCommSys].[dbo].[LEGL_ContractContents] cc
    inner join [dbo].[LEGL_Contracts] con on cc.[ContractID] = con.[ContractID]
	where con.[ContractCode] = 'SMS_VESS')


	if @MaxSMS_CGC = 1 
	BEGIN
	INSERT INTO [dbo].[LEGL_ContractContents]
			   ([ContractID]
			   ,[Version]
			   ,[Language]
			   ,[Text]
			   ,[DownloadUrl])
		SELECT
			CC.[ContractID]
			,2
			,[Language]
			,[Text]
			,[DownloadUrl]
		FROM [ArubaCommSys].[dbo].[LEGL_ContractContents] cc
		inner join [dbo].[LEGL_Contracts] con on cc.[ContractID] = con.[ContractID]
		where con.[ContractCode] = 'SMS_CGC'

	END

	if @MaxSMS_VESS = 1 
	BEGIN
	INSERT INTO [dbo].[LEGL_ContractContents]
			   ([ContractID]
			   ,[Version]
			   ,[Language]
			   ,[Text]
			   ,[DownloadUrl])
		SELECT
			CC.[ContractID]
			,2
			,[Language]
			,[Text]
			,[DownloadUrl]
		FROM [ArubaCommSys].[dbo].[LEGL_ContractContents] cc
		inner join [dbo].[LEGL_Contracts] con on cc.[ContractID] = con.[ContractID]
		where con.[ContractCode] = 'SMS_VESS'

	END

GO
