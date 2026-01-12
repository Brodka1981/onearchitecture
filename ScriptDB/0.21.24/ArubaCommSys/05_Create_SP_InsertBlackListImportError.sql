USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertBlackListImportError')
	DROP PROCEDURE [dbo].[InsertBlackListImportError]
GO

CREATE PROCEDURE [dbo].[InsertBlackListImportError]
	@OperationID INT,
	@Item NVARCHAR(255),
    @ItemTypeID INT,
	@Description NVARCHAR(1024),
    @Message NVARCHAR(MAX),
    @ImportBy NVARCHAR(64)
AS
BEGIN
	INSERT INTO [dbo].[CUST_BlackList_ImportErrors]
		([OperationID]
		,[Item]
		,[ItemTypeID]
		,[Description]
		,[Message]
		,[ImportBy]
		,[ImportOnUtc])
		VALUES
		(@OperationID
		,@Item
		,@ItemTypeID
		,@Description
		,@Message
		,@ImportBy
		,GETUTCDATE())
END
GO

COMMIT TRAN