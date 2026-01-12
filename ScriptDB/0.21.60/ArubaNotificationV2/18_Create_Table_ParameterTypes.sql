SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ParameterTypes]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ParameterTypes](
		[ParameterTypeID] [INT] NOT NULL,
		[TypeName] [VARCHAR](255) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR](50) NOT NULL,
		CONSTRAINT [PK_ParameterTypes] PRIMARY KEY CLUSTERED ([ParameterTypeID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [dbo].[ParameterTypes]([ParameterTypeID], [TypeName], [CreatedOnUtc], [CreatedBy])
	VALUES
	(1, 'int', GETUTCDATE(), 'system'),
	(2, 'string', GETUTCDATE(), 'system'),
	(3, 'datetime', GETUTCDATE(), 'system')

END
GO

COMMIT
GO
