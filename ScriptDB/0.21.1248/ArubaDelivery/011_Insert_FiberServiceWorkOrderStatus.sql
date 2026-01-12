USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 79

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'VoiceDeactivationFailed')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'VoiceDeactivationFailed')
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceWorkOrderStatuses WHERE [Name] = 'VoiceActivationFailed')
	INSERT INTO dbo.FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name]) VALUES (@Id, 'VoiceActivationFailed')
SET @Id = @Id + 1
