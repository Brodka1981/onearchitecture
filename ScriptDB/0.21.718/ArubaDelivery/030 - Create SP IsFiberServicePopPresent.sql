USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'IsFiberServicePopPresent')
	DROP PROCEDURE [dbo].[IsFiberServicePopPresent]
GO

CREATE PROCEDURE [dbo].[IsFiberServicePopPresent]
(
	@Pop VARCHAR(10)
)
AS
BEGIN

    SELECT 1 FROM FiberServicePops WHERE Pop = @Pop

END