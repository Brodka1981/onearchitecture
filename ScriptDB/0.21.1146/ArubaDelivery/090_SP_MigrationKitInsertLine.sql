USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitInsertLine')
    DROP PROCEDURE [dbo].[MigrationKitInsertLine]
GO

CREATE PROCEDURE [dbo].[MigrationKitInsertLine]
	@MigrationKitListId INT,	
	@FiberServiceId INT, 
	@RegionId INT,
	@ProvinceCode VARCHAR(64),
	@Pop VARCHAR(100),
	@SourceKit VARCHAR(100),
	@SourceSvlan INT,
	@SourceCvlan INT,
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @MigrationKitLineId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreationDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO MigrationKitLines ([MigrationKitListId],[FiberServiceId],[RegionId],[ProvinceCode],[Pop],[SourceKit],[SourceSvlan],[SourceCvlan],[CreatedOnUtc],[CreatedByUser])
	VALUES (@MigrationKitListId, @FiberServiceId, @RegionId, @ProvinceCode, @Pop, @SourceKit, @SourceSvlan, @SourceCvlan, @CreationDateOnUtc, @CreatedByUser)
	
	SET @MigrationKitLineId = SCOPE_IDENTITY();

	SELECT @MigrationKitLineId AS MigrationKitLineId
END

GO