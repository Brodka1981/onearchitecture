SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DraftStatuses]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DraftStatuses](
		[StatusID] [INT] NOT NULL,
		[Name] [VARCHAR] (100) NOT NULL,
		CONSTRAINT [PK_DraftStatuses] PRIMARY KEY CLUSTERED ([StatusID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

	INSERT INTO [DraftStatuses] VALUES 
		(1, 'Editing'),
		(2, 'ToApprove'),
		(3, 'Approving'),
		(4, 'Approved'),
		(5, 'Rejected');
END
GO

COMMIT
GO
