PRINT ('/* == #01_Globals_DeclareVariables# ============================================================ */');
DECLARE @Now DATETIME = GETUTCDATE(),
		@UserName NVARCHAR(50) = {0},
		@ServiceTypeID INT,
		@NotificationTypeID INT,
		@NotificationID INT,
		@NotificationSenderID INT,
		@CurrentStatusID INT,
		@HistoryInsert BIT,
		@ResourceID INT,
		@ReleaseID INT;

DECLARE @Attachments TABLE ([Path] NVARCHAR(1000));
DECLARE @ReleaseNotifications TABLE ([ServiceTypeCode] VARCHAR(50), [NotificationTypeCode] VARCHAR(50));
