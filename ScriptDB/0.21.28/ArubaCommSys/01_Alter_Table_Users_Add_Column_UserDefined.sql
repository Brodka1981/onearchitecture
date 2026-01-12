USE [ArubaCommSys]

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND Name = N'UserDefined')
BEGIN
	ALTER TABLE [dbo].[Users] ADD
		[UserDefined] bit NOT NULL CONSTRAINT [DF_Users_UserDefined] DEFAULT 0
END


COMMIT TRAN
