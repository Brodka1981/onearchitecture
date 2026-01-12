USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 88

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'VoiceActivationCancelled')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'VoiceActivationCancelled')
SET @Id = @Id + 1
