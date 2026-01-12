USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 158

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsDeconfigurationSkipped')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsDeconfigurationSkipped', 'ARU', 'Fastweb Bulk Provisioning Order Export Completed', 0)
SET @Id = @Id + 1
