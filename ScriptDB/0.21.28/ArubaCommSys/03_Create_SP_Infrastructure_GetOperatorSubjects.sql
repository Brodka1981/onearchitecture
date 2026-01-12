SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_GetOperatorSubjects')
	DROP PROCEDURE dbo.[Infrastructure_GetOperatorSubjects]
GO

CREATE PROCEDURE [dbo].[Infrastructure_GetOperatorSubjects]
AS
BEGIN 
	SELECT subjects.[SubjectId], subjects.[SubjectCode]
	FROM ArubaCommSys.[dbo].[CUST_Subjects] subjects
	WHERE SubjectTypeId = 2 /* Company */
END
GO

COMMIT
GO