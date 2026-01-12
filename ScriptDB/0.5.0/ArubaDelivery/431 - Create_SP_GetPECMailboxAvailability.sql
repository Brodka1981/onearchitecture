SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPECMailboxAvailability')
	DROP PROCEDURE dbo.[GetPECMailboxAvailability]
GO

CREATE PROCEDURE [dbo].[GetPECMailboxAvailability]
	@MailboxName NVARCHAR(50)
AS
BEGIN
	SELECT
		CAST(CASE 
			WHEN (EXISTS(
				SELECT * 
				FROM [dbo].[PECMailboxServices] AS MB INNER JOIN [dbo].[Services] AS SE ON MB.ServiceID = SE.ServiceID
				WHERE MB.PECMailboxName = @MailboxName AND SE.ServiceStatusID = 6)) 
			THEN 1 
			ELSE 0 END AS BIT) AS IsAvailable
	FROM
		[dbo].[PECMailboxServices] AS M
		INNER JOIN [dbo].[Services] AS S ON M.ServiceID = S.ServiceID
	WHERE
		M.PECMailboxName = @MailboxName
END
GO
COMMIT