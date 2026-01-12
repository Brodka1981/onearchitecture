USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM SYST_Sequences WHERE SequenceName = 'FiberServiceRadiusUserId')
		INSERT INTO SYST_Sequences(SequenceName, CurrentValue)
		VALUES ('FiberServiceRadiusUserId', 0)

COMMIT