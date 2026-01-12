SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ReverseCreateService')
	DROP PROCEDURE dbo.[ReverseCreateService]
GO

CREATE PROCEDURE [dbo].[ReverseCreateService]
	@ServiceID int

AS
BEGIN

	DELETE FROM [dbo].[DnsServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[DomainCertificationServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[DomainServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[HostingServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[MailboxServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[MySqlDBServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[PECMailboxServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[RedirectServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[SqlServerDBServices] WHERE ServiceID = @ServiceID
	DELETE FROM [dbo].[Services] WHERE ServiceID = @ServiceID

END

GO
COMMIT