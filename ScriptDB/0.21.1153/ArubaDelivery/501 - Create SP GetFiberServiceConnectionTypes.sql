USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceConnectionTypes')
	DROP PROCEDURE [dbo].[GetFiberServiceConnectionTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceConnectionTypes]
AS
BEGIN

	SELECT
		FiberServiceConnectionTypeId,
		Code,
		[Name],
		FiberServiceProviderId,
		FiberServiceTechnologyId
	FROM FiberServiceConnectionTypes

END