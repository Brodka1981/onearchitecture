SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPeriodTypes')
    DROP PROCEDURE dbo.[GetPeriodTypes]
GO

CREATE procedure [dbo].[GetPeriodTypes]
As
Begin

	Select COMM_PeriodTypes.* from dbo.COMM_PeriodTypes
	order by  COMM_PeriodTypes.PeriodTypeID

END




GO
COMMIT
GO
