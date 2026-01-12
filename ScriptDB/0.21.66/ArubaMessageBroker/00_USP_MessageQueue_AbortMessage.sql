USE [ArubaMessageBroker]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_MessageQueue_AbortMessage')
	DROP PROCEDURE [dbo].[USP_MessageQueue_AbortMessage]
GO

create proc [dbo].[USP_MessageQueue_AbortMessage] (
	@MessageID int,
	@Error nvarchar(max) ) as

update MessageQueue set 
	IsProcessed = 1,
	IsSuccess = 0,
	IsToRetry = 0,
	UpdateDate = getdate(),
	HasError = 1,
	Error = @Error
where MessageID = @MessageID
and IsRunning = 0

GO


