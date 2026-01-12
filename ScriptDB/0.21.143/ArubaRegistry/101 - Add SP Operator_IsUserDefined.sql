USE [ArubaRegistry]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'Operator_IsUserDefined')
    DROP PROCEDURE [dbo].[Operator_IsUserDefined]
GO

CREATE PROCEDURE [dbo].[Operator_IsUserDefined]
	@Username NVARCHAR(50)
AS
BEGIN

	SELECT UserDefined FROM Users WHERE SubjectId = 1 AND CompanyId = 1 AND Username = @Username

END
