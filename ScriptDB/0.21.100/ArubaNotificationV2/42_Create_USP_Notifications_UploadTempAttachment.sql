SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UploadTempAttachment')
	DROP PROCEDURE [dbo].[USP_Notifications_UploadTempAttachment]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UploadTempAttachment]
	@FileID UNIQUEIDENTIFIER,
	@FilePath NVARCHAR(1000),
	@FileName NVARCHAR(1000),
	@FileSize INT,
	@UserName NVARCHAR(50)
AS
BEGIN
	
	INSERT INTO [TemporaryAttachments]
           ([FileID]
           ,[NotificationEventID]
           ,[FilePath]
           ,[FileName]
           ,[FileSize]
           ,[CreatedOnUtc]
           ,[CreatedBy])
     VALUES
           (@FileID
           ,NULL
           ,@FilePath
           ,@FileName
           ,@FileSize
           ,GETUTCDATE()
           ,@UserName)

END
GO

COMMIT TRAN
GO
