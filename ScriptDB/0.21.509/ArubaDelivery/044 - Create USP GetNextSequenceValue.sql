USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetNextSequenceValue')
	DROP PROCEDURE [dbo].[GetNextSequenceValue]
GO

CREATE PROCEDURE [dbo].[GetNextSequenceValue]
(	
	@SequenceName VARCHAR(255),
    @NextSequenceValue INT OUTPUT
)
AS
BEGIN
    
    SET NOCOUNT ON

    BEGIN TRANSACTION

        UPDATE SYST_Sequences
        SET @NextSequenceValue = CurrentValue = CurrentValue + 1
        WHERE SequenceName = @SequenceName

    IF @@rowcount = 0
        RAISERROR('Sequence does not exist', 16, 1);

    COMMIT

END