USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitUpdateListTarget')
    DROP PROCEDURE [dbo].[MigrationKitUpdateListTarget]
GO

CREATE PROCEDURE [dbo].[MigrationKitUpdateListTarget]
	@MigrationKitLineId INT,
	@TargetKit VARCHAR(100) , 
	@TargetSvlan INT,
	@TargetCvlan INT,
	@LastModifiedByUser VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LastModifiedDateOnUtc Datetime = GETUTCDATE();

	UPDATE [dbo].[MigrationKitLines] SET TargetKit = @TargetKit,
										 TargetSvlan = @TargetSvlan,
										 TargetCvlan = @TargetCvlan,
										 LastModifiedByUser = @LastModifiedByUser,
										 LastModifiedOnUtc = @LastModifiedDateOnUtc
	WHERE MigrationKitLineId = @MigrationKitLineId;
END

GO