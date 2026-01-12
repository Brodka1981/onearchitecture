USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceMetric')
    DROP PROCEDURE [dbo].CreateFiberServiceMetric
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceMetric]
	@ServiceId INT
AS
BEGIN
	SET NOCOUNT ON;
	
	INSERT INTO FiberServiceMetrics (ServiceId) VALUES (@ServiceId)
END
GO
